using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Services;
using HabitTracker.Models;
using HabitTracker.BLL.Authentication;
using System;

namespace HabitTracker.UI.Windows
{
    // Simple event args to carry the saved MoodID
    public class MoodSavedEventArgs : EventArgs
    {
        public int MoodId { get; }
        public MoodSavedEventArgs(int moodId) => MoodId = moodId;
    }

    public partial class MoodCUWindow : Window
    {
        // -----------------------------------------------
        // PRIVATE FIELDS
        // -----------------------------------------------
        private readonly MoodService _moodService;
        private readonly int? _existingMoodId;   // null = create mode, otherwise update

        // -----------------------------------------------
        // PUBLIC EVENTS
        // -----------------------------------------------
        /// <summary>Fires after a successful Insert or Update, with the new/updated MoodID.</summary>
        public event EventHandler<MoodSavedEventArgs> MoodSaved;

        /// <summary>Fires when the user clicks Cancel.</summary>
        public event EventHandler CancelClicked;

        // -----------------------------------------------
        // CONSTRUCTOR
        // -----------------------------------------------
        /// <param name="moodService">The MoodService (already configured with CurrentUser).</param>
        /// <param name="moodId">Pass an existing ID to edit; pass null to create a new mood.</param>
        public MoodCUWindow(int? moodId)
        {
            InitializeComponent();
            _moodService = new MoodService(AuthenticationService.CurrentUser);
            _existingMoodId = moodId;

            // Load data if updating
            if (_existingMoodId.HasValue)
                LoadMood(_existingMoodId.Value);
        }

        // -----------------------------------------------
        // BUTTON HANDLERS
        // -----------------------------------------------
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Clear previous error
            txtError.Text = string.Empty;

            // Build the Mood object from the named controls
            var mood = new Mood
            {
                Name = txtName.Text?.Trim(),
                Emoji = txtEmoji.Text?.Trim(),
                Color = txtColor.Text?.Trim()
            };

            if (_existingMoodId.HasValue)
            {
                // ---- UPDATE ----
                mood.MoodID = _existingMoodId.Value;
                var result = _moodService.Update(mood);
                if (result.IsSuccess)
                    MoodSaved?.Invoke(this, new MoodSavedEventArgs(mood.MoodID));
                else
                    ShowError(result.ErrorMessage);
            }
            else
            {
                // ---- INSERT ----
                var result = _moodService.Insert(mood);
                if (result.IsSuccess)
                    MoodSaved?.Invoke(this, new MoodSavedEventArgs(result.Value));  // result.Data = new ID
                else
                    ShowError(result.ErrorMessage);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            CancelClicked?.Invoke(this, EventArgs.Empty);
        }

        // -----------------------------------------------
        // PRIVATE HELPERS
        // -----------------------------------------------
        private void LoadMood(int moodId)
        {
            var result = _moodService.GetByID(moodId);
            if (!result.IsSuccess)
            {
                ShowError(result.ErrorMessage);
                return;
            }

            var mood = result.Value;
            txtName.Text = mood.Name;
            txtEmoji.Text = mood.Emoji;
            txtColor.Text = mood.Color;
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
        }
    }
}