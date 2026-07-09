using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using HabitTracker.BLL.Authentication;   // for AuthenticationService
using HabitTracker.UI.Views;
using HabitTracker.UI.Windows;           // for JournalingSessionManagement
using System;

namespace HabitTracker.UI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadUserInfo();
        }

        private void LoadUserInfo()
        {
            // Display current user email from the authentication service
            var currentUser = AuthenticationService.CurrentUser;
            txtUserEmail.Text = $"👤 {currentUser.Email}";
            lblWelcome.Text = $"Welcome, {currentUser.Email}!";

            // Show current date/time (could be updated with a timer if needed)
            UpdateDateTime();
        }

        private void UpdateDateTime()
        {
            txtDateTime.Text = $"📅 {DateTime.Now:dddd, MMMM dd, yyyy   🕒  HH:mm:ss}";
            // For a live clock, you could use a DispatcherTimer – but static is fine.
        }

        // ──────────────── Logout ────────────────
        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        // ──────────────── HABITS ────────────────
        private void btnManageHabits_Click(object sender, RoutedEventArgs e)
        {
            var habitsWindow = new HabitManagement();
            habitsWindow.Show();
        }

        private void btnManageCategories_Click(object sender, RoutedEventArgs e)
        {
            var categoriesWindow = new HabitCategoryManagement();
            categoriesWindow.Show();
        }

        // ──────────────── JOURNALING ────────────────
        private void btnJournalingHub_Click(object sender, RoutedEventArgs e)
        {
            var journalHub = new JournalingSessionManagement();
            journalHub.ShowDialog(this);   // or Show() – depending on desired modality
        }

        // ──────────────── TASKS (coming soon) ────────────────
        private void btnManageTasks_Click(object sender, RoutedEventArgs e)
        {
            ShowNotImplementedMessage();
        }

        // ──────────────── SYSTEM SETTINGS (coming soon) ────────────────
        private void btnSystemSettings_Click(object sender, RoutedEventArgs e)
        {
            ShowNotImplementedMessage();
        }

        // ──────────────── ROLES & PERMISSIONS (coming soon) ────────────────
        private void btnRolesPermissions_Click(object sender, RoutedEventArgs e)
        {
            ShowNotImplementedMessage();
        }

        // ──────────────── Helper ────────────────
        private void ShowNotImplementedMessage()
        {
            var msgBox = new Window
            {
                Title = "Coming Soon",
                Width = 300,
                SizeToContent = SizeToContent.Height,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Margin = new Avalonia.Thickness(20),
                    Children =
                    {
                        new TextBlock
                        {
                            Text = "🚧 This section will be implemented soon.",
                            TextWrapping = TextWrapping.Wrap,
                            Margin = new Avalonia.Thickness(0,0,0,10)
                        },
                        new Button
                        {
                            Content = "OK",
                            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
                        }
                    }
                }
            };
            ((Button)((StackPanel)msgBox.Content).Children[1]).Click += (s, args) => msgBox.Close();
            msgBox.ShowDialog(this);
        }
    }
}