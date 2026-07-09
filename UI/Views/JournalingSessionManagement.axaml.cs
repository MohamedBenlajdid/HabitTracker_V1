using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using System;

namespace HabitTracker.UI.Windows
{
    public partial class JournalingSessionManagement : Window
    {
        public JournalingSessionManagement()
        {
            InitializeComponent();
            LoadUserInfo();
        }

        private void LoadUserInfo()
        {
            // Display current user email
            var currentUser = AuthenticationService.CurrentUser;
            txtUserEmail.Text = $"👤 {currentUser.Email}";

            // Display current date/time (static; you could add a timer if desired)
            txtDateTime.Text = $"📅 {DateTime.Now:dddd, MMMM dd, yyyy   🕒  HH:mm:ss}";
        }

        // ==============================
        // MOOD OPERATIONS
        // ==============================
        private void BtnMoodCreate_Click(object sender, RoutedEventArgs e)
        {
            var window = new MoodCUWindow(null);  // create mode
            window.MoodSaved += (s, args) => { /* optional: refresh something */ };
            window.ShowDialog(this);
        }

        private void BtnMoodFind_Click(object sender, RoutedEventArgs e)
        {
            var window = new MoodF();
            window.MoodSelected += (s, args) =>
            {
                // optional: open viewer with found ID
                var viewWindow = new MoodV(args.MoodId);
                viewWindow.ShowDialog(this);
            };
            window.ShowDialog(this);
        }

        private void BtnMoodView_Click(object sender, RoutedEventArgs e)
        {
            var window = new MoodV();   // no initial ID, user can use Find button
            window.ShowDialog(this);
        }

        // ==============================
        // JOURNAL OPERATIONS
        // ==============================
        private void BtnJournalCreate_Click(object sender, RoutedEventArgs e)
        {
            var window = new JournalCUWindow(null);
            window.JournalSaved += (s, args) => { /* optional */ };
            window.ShowDialog(this);
        }

        private void BtnJournalFind_Click(object sender, RoutedEventArgs e)
        {
            var window = new JournalF();
            window.JournalSelected += (s, args) =>
            {
                var viewWindow = new JournalV(args.JournalEntryId);
                viewWindow.ShowDialog(this);
            };
            window.ShowDialog(this);
        }

        private void BtnJournalView_Click(object sender, RoutedEventArgs e)
        {
            var window = new JournalV();
            window.ShowDialog(this);
        }

        // ==============================
        // TAG OPERATIONS
        // ==============================
        private void BtnTagCreate_Click(object sender, RoutedEventArgs e)
        {
            var window = new TagCU(null);
            window.TagSaved += (s, args) => { /* optional */ };
            window.ShowDialog(this);
        }

        private void BtnTagFind_Click(object sender, RoutedEventArgs e)
        {
            var window = new TagF();
            window.TagSelected += (s, args) =>
            {
                var viewWindow = new TagV(args.TagId);
                viewWindow.ShowDialog(this);
            };
            window.ShowDialog(this);
        }

        private void BtnTagView_Click(object sender, RoutedEventArgs e)
        {
            var window = new TagV();
            window.ShowDialog(this);
        }
    }
}