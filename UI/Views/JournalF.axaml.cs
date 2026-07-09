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
    /// Event arguments carrying the selected JournalEntryID.
    /// </summary>
    public class JournalSelectedEventArgs : EventArgs
    {
        public int JournalEntryId { get; }
        public JournalSelectedEventArgs(int journalEntryId) => JournalEntryId = journalEntryId;
    }

    public partial class JournalF : Window
    {
        // -----------------------------------------------
        // PRIVATE FIELDS
        // -----------------------------------------------
        private readonly JournalService _journalService;
        private readonly MoodService _moodService;

        private List<JournalEntry> _allEntries;       // full list from DB
        private List<JournalEntry> _filteredEntries;  // currently displayed

        private Dictionary<int, string> _moodEmojiCache; // MoodID -> Emoji for quick display

        // -----------------------------------------------
        // PUBLIC EVENT
        // -----------------------------------------------
        public event EventHandler<JournalSelectedEventArgs> JournalSelected;

        // -----------------------------------------------
        // CONSTRUCTOR
        // -----------------------------------------------
        public JournalF()
        {
            InitializeComponent();

            _journalService = new JournalService(AuthenticationService.CurrentUser);
            _moodService = new MoodService(AuthenticationService.CurrentUser);

            // Load moods for fast emoji lookup
            LoadMoodCache();

            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            cmbFilterField.SelectedIndex = 0;   // default "Title"
            RefreshEntries();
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
            RefreshEntries();
        }

        private void BtnSelect_Click(object sender, RoutedEventArgs e)
{
    try
    {
        Console.WriteLine("BtnSelect_Click triggered.");

        Console.WriteLine($"SelectedIndex: {lstEntries.SelectedIndex}");

        if (_filteredEntries == null)
        {
            Console.WriteLine("_filteredEntries is NULL.");
            return;
        }

        Console.WriteLine($"FilteredEntries Count: {_filteredEntries.Count}");

        if (lstEntries.SelectedIndex >= 0 &&
            lstEntries.SelectedIndex < _filteredEntries.Count)
        {
            var selectedEntry = _filteredEntries[lstEntries.SelectedIndex];

            Console.WriteLine($"Selected JournalEntryID: {selectedEntry.JournalEntryID}");

            JournalSelected?.Invoke(
                this,
                new JournalSelectedEventArgs(selectedEntry.JournalEntryID));

            Console.WriteLine("JournalSelected event invoked successfully.");

            Close();

            Console.WriteLine("Window closed.");
        }
        else
        {
            Console.WriteLine("No valid item selected.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("=== ERROR in BtnSelect_Click ===");
        Console.WriteLine($"Message: {ex.Message}");
        Console.WriteLine($"StackTrace:\n{ex.StackTrace}");

        if (ex.InnerException != null)
        {
            Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
            Console.WriteLine(ex.InnerException.StackTrace);
        }
    }
}

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // -----------------------------------------------
        // LISTBOX SELECTION
        // -----------------------------------------------
        private void LstEntries_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnSelect.IsEnabled = lstEntries.SelectedIndex >= 0;
        }

        // -----------------------------------------------
        // LOAD & FILTER LOGIC
        // -----------------------------------------------
        private void RefreshEntries()
        {
            // Get all entries for current user
            var result = _journalService.GetByUserID(AuthenticationService.CurrentUser.UserId);
            if (!result.IsSuccess)
            {
                _allEntries = new List<JournalEntry>();
                _filteredEntries = new List<JournalEntry>();
                PopulateListBox(_filteredEntries);
                return;
            }

            _allEntries = result.Value
                               .OrderByDescending(e => e.EntryDate)
                               .ToList();

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_allEntries == null || _allEntries.Count == 0)
            {
                _filteredEntries = new List<JournalEntry>();
                PopulateListBox(_filteredEntries);
                return;
            }

            string filterText = txtFilterValue.Text?.Trim();
            if (string.IsNullOrEmpty(filterText))
            {
                _filteredEntries = new List<JournalEntry>(_allEntries);
            }
            else
            {
                string field = (cmbFilterField.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Title";

                _filteredEntries = _allEntries.Where(entry =>
                {
                    switch (field)
                    {
                        case "Title":
                            return entry.Title?.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0;
                        case "Content":
                            return entry.Content?.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0;
                        case "Date (yyyy-MM-dd)":
                            // Try to match date string as a substring
                            return entry.EntryDate.ToString("yyyy-MM-dd").Contains(filterText);
                        case "Mood":
                            // Get mood name/emoji and compare
                            if (entry.MoodID.HasValue && _moodEmojiCache.ContainsKey(entry.MoodID.Value))
                            {
                                string moodText = _moodEmojiCache[entry.MoodID.Value];
                                return moodText.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0;
                            }
                            return false;
                        default:
                            return false;
                    }
                }).ToList();
            }

            PopulateListBox(_filteredEntries);
        }

        private void PopulateListBox(List<JournalEntry> entries)
        {
            lstEntries.Items.Clear();

            if (entries == null) return;

            foreach (var entry in entries)
            {
                string emoji = entry.MoodID.HasValue && _moodEmojiCache.ContainsKey(entry.MoodID.Value)
                              ? _moodEmojiCache[entry.MoodID.Value]
                              : "";

                string display = $"{entry.EntryDate:yyyy-MM-dd}  {emoji}  {entry.Title}";
                lstEntries.Items.Add(display);
            }

            btnSelect.IsEnabled = false;
        }

        // -----------------------------------------------
        // HELPER: Load all moods once for quick emoji lookup
        // -----------------------------------------------
        private void LoadMoodCache()
        {
            _moodEmojiCache = new Dictionary<int, string>();
            var moodsResult = _moodService.GetAll();
            if (moodsResult.IsSuccess)
            {
                foreach (var mood in moodsResult.Value)
                {
                    _moodEmojiCache[mood.MoodID] = mood.Emoji;
                }
            }
        }
    }
}