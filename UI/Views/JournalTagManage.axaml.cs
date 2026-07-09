using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HabitTracker.UI.Windows
{
    /// <summary>
    /// Event arguments for a successful tag save.
    /// </summary>
    public class TagsSavedEventArgs : EventArgs
    {
        public int JournalEntryID { get; }
        public TagsSavedEventArgs(int journalEntryId) => JournalEntryID = journalEntryId;
    }

    public partial class JournalTagManage : Window
    {
        // -----------------------------------------------
        // PRIVATE FIELDS
        // -----------------------------------------------
        private readonly int _journalEntryId;
        private readonly JournalTagService _journalTagService;
        private readonly TagService _tagService;
        private readonly JournalService _journalService;

        private List<Tag> _initialTags;        // tags originally in DB
        private List<Tag> _addedTags;          // tags added locally (not yet saved)
        private List<Tag> _removedTags;        // tags removed locally (not yet saved)

        // -----------------------------------------------
        // PUBLIC EVENT
        // -----------------------------------------------
        public event EventHandler<TagsSavedEventArgs> Saved;

        // -----------------------------------------------
        // CONSTRUCTOR
        // -----------------------------------------------
        public JournalTagManage(int journalEntryId)
        {
            InitializeComponent();

            _journalEntryId = journalEntryId;
            _journalTagService = new JournalTagService(AuthenticationService.CurrentUser);
            _tagService = new TagService(AuthenticationService.CurrentUser);
            _journalService = new JournalService(AuthenticationService.CurrentUser);

            _addedTags = new List<Tag>();
            _removedTags = new List<Tag>();

            Loaded += OnLoaded;
        }

        // -----------------------------------------------
        // LOADED
        // -----------------------------------------------
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            LoadEntryInfo();
            LoadCurrentTags();
        }

        private void LoadEntryInfo()
        {
            var result = _journalService.GetByID(_journalEntryId);
            if (result.IsSuccess)
            {
                var entry = result.Value;   // JournalService uses .Data
                txtEntryInfo.Text = $"Entry: {entry.Title}";
            }
            else
            {
                txtEntryInfo.Text = "[Entry not found]";
            }
        }

        private void LoadCurrentTags()
        {
            var result = _journalTagService.GetTagsForEntry(_journalEntryId);
            if (!result.IsSuccess)
            {
                ShowError(result.ErrorMessage);
                _initialTags = new List<Tag>();
            }
            else
            {
                _initialTags = result.Value;   // JournalTagService uses .Value
            }

            // Reset pending changes
            _addedTags.Clear();
            _removedTags.Clear();

            RefreshListBox();
        }

        // -----------------------------------------------
        // ADD TAG BUTTON
        // -----------------------------------------------
        private void BtnAddTag_Click(object sender, RoutedEventArgs e)
        {
            var finder = new TagF();
            finder.TagSelected += (s, args) =>
            {
                AddTagLocally(args.TagId);
            };
            finder.ShowDialog(this);
        }

        private void AddTagLocally(int tagId)
        {
            // Check if already in the working set
            var workingSet = GetWorkingTagSet();
            if (workingSet.Any(t => t.TagID == tagId))
            {
                ShowError("This tag is already added.");
                return;
            }

            // Fetch the full Tag object
            var tagResult = _tagService.GetByID(tagId);
            if (!tagResult.IsSuccess)
            {
                ShowError(tagResult.ErrorMessage);
                return;
            }

            var tag = tagResult.Value;   // TagService uses .Value

            // If it was in the removed list, just take it back
            if (_removedTags.Any(t => t.TagID == tagId))
            {
                _removedTags.RemoveAll(t => t.TagID == tagId);
            }
            else if (!_initialTags.Any(t => t.TagID == tagId))
            {
                // It's a brand new addition
                _addedTags.Add(tag);
            }
            else
            {
                // It's already in the initial set and not removed – nothing to do
            }

            RefreshListBox();
            txtError.Text = string.Empty;
        }

        // -----------------------------------------------
        // REMOVE TAG BUTTON
        // -----------------------------------------------
        private void BtnRemoveTag_Click(object sender, RoutedEventArgs e)
        {
            var selectedTag = lstTags.SelectedItem as Tag;
            if (selectedTag == null)
            {
                ShowError("Please select a tag to remove.");
                return;
            }

            int tagId = selectedTag.TagID;

            // If it was a newly added tag, just remove it from additions
            if (_addedTags.Any(t => t.TagID == tagId))
            {
                _addedTags.RemoveAll(t => t.TagID == tagId);
            }
            else if (_initialTags.Any(t => t.TagID == tagId) && !_removedTags.Any(t => t.TagID == tagId))
            {
                // It's an original tag – mark it for removal
                _removedTags.Add(selectedTag);
            }

            RefreshListBox();
            txtError.Text = string.Empty;
        }

        // -----------------------------------------------
        // SAVE BUTTON
        // -----------------------------------------------
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            bool hasErrors = false;
            txtError.Text = string.Empty;

            // Process additions
            foreach (var tag in _addedTags)
            {
                var result = _journalTagService.AddTag(_journalEntryId, tag.TagID);
                if (!result.IsSuccess)
                {
                    ShowError($"Failed to add tag '{tag.Name}': {result.ErrorMessage}");
                    hasErrors = true;
                }
            }

            // Process removals
            foreach (var tag in _removedTags)
            {
                var result = _journalTagService.RemoveTag(_journalEntryId, tag.TagID);
                if (!result.IsSuccess)
                {
                    ShowError($"Failed to remove tag '{tag.Name}': {result.ErrorMessage}");
                    hasErrors = true;
                }
            }

            if (!hasErrors)
            {
                // Successful: reload from DB to reset state
                LoadCurrentTags();
                Saved?.Invoke(this, new TagsSavedEventArgs(_journalEntryId));
            }
        }

        // -----------------------------------------------
        // CANCEL BUTTON
        // -----------------------------------------------
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // -----------------------------------------------
        // LISTBOX HELPERS
        // -----------------------------------------------
        private void LstTags_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnRemoveTag.IsEnabled = lstTags.SelectedIndex >= 0;
        }

        private void RefreshListBox()
        {
            var workingSet = GetWorkingTagSet().OrderBy(t => t.Name).ToList();
            lstTags.Items.Clear();
            foreach (var tag in workingSet)
            {
                lstTags.Items.Add(tag);   // Tag object; ToString() should be Name
            }
            btnRemoveTag.IsEnabled = false;
        }

        private List<Tag> GetWorkingTagSet()
        {
            // Start with initial tags
            var set = new List<Tag>(_initialTags);
            // Remove those marked for removal
            set.RemoveAll(t => _removedTags.Any(r => r.TagID == t.TagID));
            // Add newly added tags
            foreach (var add in _addedTags)
            {
                if (!set.Any(t => t.TagID == add.TagID))
                    set.Add(add);
            }
            return set;
        }

        // -----------------------------------------------
        // ERROR HELPER
        // -----------------------------------------------
        private void ShowError(string message)
        {
            txtError.Text = message;
        }
    }
}