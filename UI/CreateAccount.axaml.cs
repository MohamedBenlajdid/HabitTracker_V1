using System;
using Avalonia.Controls;
using Avalonia.Interactivity;          // needed for RoutedEventArgs
using HabitTracker.BLL.Services;
using HabitTracker.Models;
using HabitTracker.BLL.Authentication;

namespace HabitTracker.UI
{
    public partial class CreateAccountWindow : Window
    {
        private readonly UserService _userService;

        public CreateAccountWindow()
        {
            InitializeComponent();

            var currentUser = new CurrentUser();
            _userService = new UserService(currentUser);
        }

        private void btnCreateAccount_Click(object? sender, RoutedEventArgs e)
        {
            lblError.IsVisible = false;

            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    ShowError("All fields are required.");
                    return;
                }

                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    ShowError("Passwords do not match.");
                    return;
                }

                // Create user
                var newUser = new User
                {
                    FirstName = txtFirstName.Text!,
                    LastName = txtLastName.Text!,
                    Email = txtEmail.Text!,
                    PasswordHash = txtPassword.Text!,   // hashed inside UserService.Insert
                    IsActive = true
                };

                var result = _userService.Insert(newUser);

                if (result.IsSuccess)
                {
                    var loginWindow = new LoginWindow();
                    loginWindow.Show();
                    this.Close();
                }
                else
                {
                    ShowError(result.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                ShowError($"An unexpected error occurred: {ex.Message}");
            }
        }

        private void btnLogin_Click(object? sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.IsVisible = true;
        }
    }
}