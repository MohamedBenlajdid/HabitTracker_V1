using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;
using System;

namespace HabitTracker.UI.Windows
{
    public class JournalSavedEventArgs : EventArgs
    {
        public int JournalEntryID { get; }
        public JournalSavedEventArgs(int journalEntryId) => JournalEntryID = journalEntryId;
    }

    public partial class JournalCUWindow : Window
    {
        private readonly JournalService _journalService;
        private readonly MoodService _moodService;
        private  int? _existingEntryId;
        private int? _selectedMoodId;

        public event EventHandler<JournalSavedEventArgs> JournalSaved;
        public event EventHandler CancelClicked;

        public JournalCUWindow(int? journalEntryId)
        {
            InitializeComponent();

            _journalService = new JournalService(AuthenticationService.CurrentUser);
            _existingEntryId = journalEntryId;
            _moodService = new MoodService(AuthenticationService.CurrentUser);

            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dpEntryDate.SelectedDate = DateTime.Today;

            // Show the Manage Tags button only for existing entries (update mode)
            btnManageTags.IsVisible = _existingEntryId.HasValue;

            if (_existingEntryId.HasValue)
                LoadExistingEntry(_existingEntryId.Value);
        }

        private void LoadExistingEntry(int entryId)
        {
            var result = _journalService.GetByID(entryId);
            if (!result.IsSuccess)
            {
                ShowError(result.ErrorMessage);
                return;
            }

            var entry = result.Value;

            txtTitle.Text = entry.Title;
            dpEntryDate.SelectedDate = entry.EntryDate;
            txtContent.Text = entry.Content;

            _selectedMoodId = entry.MoodID;
            DisplaySelectedMood(entry.MoodID);
        }

        private void BtnSelectMood_Click(object sender, RoutedEventArgs e)
        {
            var moodFinder = new MoodF();
            moodFinder.MoodSelected += (s, args) =>
            {
                _selectedMoodId = args.MoodId;
                DisplaySelectedMood(args.MoodId);
            };
            moodFinder.ShowDialog(this);
        }

        private void DisplaySelectedMood(int? moodId)
        {
            if (!moodId.HasValue)
            {
                txtMoodDisplay.Text = string.Empty;
                return;
            }

            var moodResult = _moodService.GetByID(moodId.Value);
            if (moodResult.IsSuccess)
            {
                var mood = moodResult.Value;
                txtMoodDisplay.Text = $"{mood.Emoji}  {mood.Name}";
            }
            else
            {
                txtMoodDisplay.Text = "[unknown mood]";
            }
        }

        private void BtnManageTags_Click(object sender, RoutedEventArgs e)
        {
            if (_existingEntryId.HasValue)
            {
                var tagManager = new JournalTagManage(_existingEntryId.Value);
                tagManager.Saved += (s, args) =>
                {
                    // Optional: you could react to tag changes here
                };
                tagManager.ShowDialog(this);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
{
    txtError.Text = string.Empty;
    txtError.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Red); // reset error color

    var entry = new JournalEntry
    {
        Title = txtTitle.Text?.Trim(),
        Content = txtContent.Text?.Trim(),
        EntryDate = dpEntryDate.SelectedDate?.DateTime ?? DateTime.Today,
        MoodID = _selectedMoodId,
        UserID = AuthenticationService.CurrentUser.UserId
    };

    if (_existingEntryId.HasValue)
    {
        // UPDATE existing entry
        entry.JournalEntryID = _existingEntryId.Value;
        var result = _journalService.Update(entry);
        if (result.IsSuccess)
        {
            JournalSaved?.Invoke(this, new JournalSavedEventArgs(entry.JournalEntryID));
            ShowSuccess("Journal entry updated successfully.");
            btnManageTags.IsVisible = true;   // already visible, but ensure
        }
        else
        {
            ShowError(result.ErrorMessage);
        }
    }
    else
    {
        // INSERT new entry
        var result = _journalService.Insert(entry);
        if (result.IsSuccess)
        {
            int newId = result.Value;           // the new ID from the service
            _existingEntryId = newId;           // now we are in "update mode"
            JournalSaved?.Invoke(this, new JournalSavedEventArgs(newId));
            ShowSuccess("Journal entry created successfully.");
            btnManageTags.IsVisible = true;     // show Manage Tags button
        }
        else
        {
            ShowError(result.ErrorMessage);
        }
    }
}

// New helper method for success messages
private void ShowSuccess(string message)
{
    txtError.Text = message;
    txtError.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Green);
}

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            CancelClicked?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
        }
    }
}