using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;
using System;

namespace HabitTracker.UI.Windows
{


    public partial class MoodV : Window
    {
        // -----------------------------------------------
        // PRIVATE FIELDS
        // -----------------------------------------------
        private readonly MoodService _moodService;
        private Mood _currentMood;

        // -----------------------------------------------
        // PUBLIC PROPERTY
        // -----------------------------------------------
        /// <summary>
        /// The MoodID currently displayed, or null if no mood is loaded.
        /// </summary>
        public int? CurrentMoodID => _currentMood?.MoodID;

        // -----------------------------------------------
        // PUBLIC EVENT
        // -----------------------------------------------
        /// <summary>
        /// Fires when the user clicks "Select", carrying the loaded MoodID.
        /// </summary>
        public event EventHandler<MoodSelectedEventArgs> MoodSelected;

        // -----------------------------------------------
        // CONSTRUCTOR
        // -----------------------------------------------
        /// <param name="moodId">Optional. If provided, the mood is loaded and displayed immediately.</param>
        public MoodV(int? moodId = null)
        {
            InitializeComponent();

            // Instantiate service using the current authenticated user
            _moodService = new MoodService(AuthenticationService.CurrentUser);

            // If an ID was given, load it right away
            if (moodId.HasValue)
                LoadMood(moodId.Value);
        }

        // -----------------------------------------------
        // PUBLIC METHOD – allows external code to change the displayed mood
        // -----------------------------------------------
        public void LoadMood(int moodId)
        {
            var result = _moodService.GetByID(moodId);
            if (!result.IsSuccess)
            {
                // Show error in the UI (optional)
                return;
            }

            _currentMood = result.Value;
            DisplayCurrentMood();
        }

        // -----------------------------------------------
        // BUTTON HANDLERS
        // -----------------------------------------------
        private void BtnFind_Click(object sender, RoutedEventArgs e)
        {
            var finder = new MoodF();
            finder.MoodSelected += (s, args) =>
            {
                // When a mood is selected in MoodF, load it here
                LoadMood(args.MoodId);
            };
            finder.ShowDialog(this);  // modal
        }

        private void BtnSelect_Click(object sender, RoutedEventArgs e)
        {
            if (_currentMood == null) return;

            // Fire the event and close the window
            MoodSelected?.Invoke(this, new MoodSelectedEventArgs(_currentMood.MoodID));
            Close();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // -----------------------------------------------
        // PRIVATE HELPERS
        // -----------------------------------------------
        private void DisplayCurrentMood()
        {
            if (_currentMood == null)
            {
                ClearDisplay();
                return;
            }

            txtMoodId.Text = _currentMood.MoodID.ToString();
            txtName.Text = _currentMood.Name;
            txtEmoji.Text = _currentMood.Emoji;
            txtColor.Text = _currentMood.Color;

            // If you have a CreatedAt property, uncomment the next lines:
            // txtCreatedAt.Text = _currentMood.CreatedAt.ToString("yyyy-MM-dd HH:mm");
            // txtCreatedAt.IsVisible = true;
            // (You also need to make the label visible in XAML.)

            btnSelect.IsEnabled = true;
        }

        private void ClearDisplay()
        {
            txtMoodId.Text = string.Empty;
            txtName.Text = string.Empty;
            txtEmoji.Text = string.Empty;
            txtColor.Text = string.Empty;
            btnSelect.IsEnabled = false;
            _currentMood = null;
        }
    }
}