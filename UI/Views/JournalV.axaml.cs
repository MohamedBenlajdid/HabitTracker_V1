using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;
using System;

namespace HabitTracker.UI.Windows
{
    /// <summary>
    /// Event arguments carrying the selected JournalEntryID.
    /// </summary>


    public partial class JournalV : Window
    {
        // -----------------------------------------------
        // PRIVATE FIELDS
        // -----------------------------------------------
        private readonly JournalService _journalService;
        private readonly MoodService _moodService;
        private JournalEntry _currentEntry;

        // -----------------------------------------------
        // PUBLIC PROPERTY
        // -----------------------------------------------
        public int? CurrentJournalEntryID => _currentEntry?.JournalEntryID;

        // -----------------------------------------------
        // PUBLIC EVENT
        // -----------------------------------------------
        /// <summary>
        /// Fires when the user clicks "Select", carrying the loaded JournalEntryID.
        /// </summary>
        public event EventHandler<JournalSelectedEventArgs> JournalSelected;

        // -----------------------------------------------
        // CONSTRUCTOR
        // -----------------------------------------------
        /// <param name="journalEntryId">Optional. If provided, the entry is loaded immediately.</param>
        public JournalV(int? journalEntryId = null)
        {
            InitializeComponent();

            _journalService = new JournalService(AuthenticationService.CurrentUser);
            _moodService = new MoodService(AuthenticationService.CurrentUser);

            if (journalEntryId.HasValue)
                LoadEntry(journalEntryId.Value);
        }

        // -----------------------------------------------
        // PUBLIC METHOD – allows external code to change the displayed entry
        // -----------------------------------------------
        public void LoadEntry(int entryId)
        {
            var result = _journalService.GetByID(entryId);
            if (!result.IsSuccess)
            {
                ClearDisplay();
                return;
            }

            _currentEntry = result.Value;
            DisplayCurrentEntry();
        }

        // -----------------------------------------------
        // BUTTON HANDLERS
        // -----------------------------------------------
        private void BtnFind_Click(object sender, RoutedEventArgs e)
        {
            var finder = new JournalF();
            finder.JournalSelected += (s, args) =>
            {
                LoadEntry(args.JournalEntryId);
            };
            finder.ShowDialog(this);
        }

        private void BtnSelect_Click(object sender, RoutedEventArgs e)
        {
            if (_currentEntry == null) return;

            JournalSelected?.Invoke(this, new JournalSelectedEventArgs(_currentEntry.JournalEntryID));
            Close();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // -----------------------------------------------
        // DISPLAY HELPERS
        // -----------------------------------------------
        private void DisplayCurrentEntry()
        {
            if (_currentEntry == null)
            {
                ClearDisplay();
                return;
            }

            txtEntryId.Text = _currentEntry.JournalEntryID.ToString();
            txtUserId.Text = _currentEntry.UserID.ToString();
            txtEntryDate.Text = _currentEntry.EntryDate.ToString("yyyy-MM-dd");
            txtTitle.Text = _currentEntry.Title;
            txtContent.Text = _currentEntry.Content;

            // Mood display (with emoji if available)
            if (_currentEntry.MoodID.HasValue)
            {
                var moodResult = _moodService.GetByID(_currentEntry.MoodID.Value);
                if (moodResult.IsSuccess)
                    txtMood.Text = $"{moodResult.Value.Emoji}  {moodResult.Value.Name}";
                else
                    txtMood.Text = $"ID: {_currentEntry.MoodID} (not found)";
            }
            else
            {
                txtMood.Text = "—";
            }

            txtCreatedAt.Text = _currentEntry.CreatedAt.ToString("yyyy-MM-dd HH:mm");
            txtUpdatedAt.Text = _currentEntry.UpdatedAt?.ToString("yyyy-MM-dd HH:mm");

            btnSelect.IsEnabled = true;
        }

        private void ClearDisplay()
        {
            txtEntryId.Text = string.Empty;
            txtUserId.Text = string.Empty;
            txtEntryDate.Text = string.Empty;
            txtMood.Text = string.Empty;
            txtTitle.Text = string.Empty;
            txtContent.Text = string.Empty;
            txtCreatedAt.Text = string.Empty;
            txtUpdatedAt.Text = string.Empty;

            btnSelect.IsEnabled = false;
            _currentEntry = null;
        }
    }
}