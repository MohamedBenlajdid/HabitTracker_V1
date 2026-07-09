using Avalonia.Controls;
using HabitTracker.BLL.Authentication;
using HabitTracker.DAL;        // adjust if repositories are elsewhere
using HabitTracker.Models;     // for CurrentUser

namespace HabitTracker.UI
{
    public partial class LoginWindow : Window
    {
        private readonly AuthenticationService _authService;

        public LoginWindow()
        {
            InitializeComponent();

            

            _authService = new AuthenticationService();

        }

        private void btnLogin_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
{
    lblError.IsVisible = false;

    try
    {
        string email = txtEmail.Text?.Trim() ?? "";
        string password = txtPassword.Text ?? "";

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ShowError("Email and password are required.");
            return;
        }

        var result = _authService.Login(email, password);

        if (result.IsSuccess)
        {
            // Open main window
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
        else
        {
            ShowError(result.ErrorMessage);
        }
    }
    catch (Exception ex)
    {
        // Any unexpected error (database, network, etc.) will be caught here
        ShowError($"An unexpected error occurred: {ex.Message}");
        // Optional: log the full exception for debugging
        // System.Diagnostics.Debug.WriteLine(ex.ToString());
    }
}

        private void btnRegister_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var createAccountWindow = new CreateAccountWindow();
            createAccountWindow.Show();
            this.Close();
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.IsVisible = true;
        }
    }
}