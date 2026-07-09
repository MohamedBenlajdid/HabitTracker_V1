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
    /// Event arguments carrying the selected TagID.
    /// </summary>
    public class TagSelectedEventArgs : EventArgs
    {
        public int TagId { get; }
        public TagSelectedEventArgs(int tagId) => TagId = tagId;
    }

    public partial class TagF : Window
    {
        // -----------------------------------------------
        // PRIVATE FIELDS
        // -----------------------------------------------
        private readonly TagService _tagService;
        private List<Tag> _allTags;          // full list from DB
        private List<Tag> _filteredTags;     // currently displayed

        // -----------------------------------------------
        // PUBLIC EVENT
        // -----------------------------------------------
        /// <summary>
        /// Fires when the user selects a tag and clicks "Select".
        /// </summary>
        public event EventHandler<TagSelectedEventArgs> TagSelected;

        // -----------------------------------------------
        // CONSTRUCTOR
        // -----------------------------------------------
        public TagF()
        {
            InitializeComponent();
            _tagService = new TagService(AuthenticationService.CurrentUser);

            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // Filter field is fixed to "Name" (disabled combo)
            cmbFilterField.SelectedIndex = 0;
            RefreshTags();
        }

        // -----------------------------------------------
        // BUTTON HANDLERS
        // -----------------------------------------------
        private void BtnFind_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtFilterValue.Text = string.Empty;
            RefreshTags();
        }

        private void BtnSelect_Click(object sender, RoutedEventArgs e)
        {
            if (lstTags.SelectedIndex >= 0 && _filteredTags != null &&
                lstTags.SelectedIndex < _filteredTags.Count)
            {
                var selectedTag = _filteredTags[lstTags.SelectedIndex];
                TagSelected?.Invoke(this, new TagSelectedEventArgs(selectedTag.TagID));
                Close();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // -----------------------------------------------
        // LISTBOX SELECTION
        // -----------------------------------------------
        private void LstTags_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnSelect.IsEnabled = lstTags.SelectedIndex >= 0;
        }

        // -----------------------------------------------
        // LOAD & FILTER
        // -----------------------------------------------
        private void RefreshTags()
        {
            var result = _tagService.GetAll();
            if (!result.IsSuccess)
            {
                _allTags = new List<Tag>();
                _filteredTags = new List<Tag>();
                PopulateListBox(_filteredTags);
                return;
            }

            _allTags = result.Value;   // TagService uses .Value
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_allTags == null || _allTags.Count == 0)
            {
                _filteredTags = new List<Tag>();
                PopulateListBox(_filteredTags);
                return;
            }

            string filterText = txtFilterValue.Text?.Trim();
            if (string.IsNullOrEmpty(filterText))
            {
                _filteredTags = new List<Tag>(_allTags);
            }
            else
            {
                // Only filtering by Name
                _filteredTags = _allTags
                    .Where(t => t.Name?.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            PopulateListBox(_filteredTags);
        }

        private void PopulateListBox(List<Tag> tags)
        {
            lstTags.Items.Clear();
            if (tags == null) return;

            foreach (var tag in tags)
            {
                lstTags.Items.Add(tag.Name);
            }

            btnSelect.IsEnabled = false;
        }
    }
}