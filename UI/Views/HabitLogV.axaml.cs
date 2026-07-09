using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;

namespace HabitTracker.UI.Views
{
    public partial class HabitLogV : Window
    {
        private readonly HabitLogService _habitLogService;
        private readonly HabitService _habitService;
        private readonly CurrentUser _currentUser;

        private int? _initialLogId;

        // Constructor 1: pass HabitLogID to load directly
        public HabitLogV(int habitLogId) : this()
        {
            _initialLogId = habitLogId;
        }

        // Constructor 2: no ID – show Find button
        public HabitLogV()
        {
            InitializeComponent();
            _currentUser = AuthenticationService.CurrentUser; // adjust to your DI/global
            _habitLogService = new HabitLogService(_currentUser);
            _habitService = new HabitService(_currentUser);

            Loaded += OnLoaded;
        }

        private void OnLoaded(object? sender, EventArgs e)
        {
            if (_initialLogId.HasValue && _initialLogId.Value > 0)
            {
                pnlFind.IsVisible = false;
                LoadLogById(_initialLogId.Value);
            }
            else
            {
                pnlFind.IsVisible = true;
                pnlDetails.IsVisible = false;
            }
        }

        private async void FindLog_Click(object? sender, RoutedEventArgs e)
        {
            lblError.IsVisible = false;
            var findWindow = new HabitLogF();
            bool? result = await findWindow.ShowDialog<bool>(this);

            if (result == true && findWindow.SelectedHabitLogID.HasValue)
            {
                LoadLogById(findWindow.SelectedHabitLogID.Value);
            }
        }

        private void LoadLogById(int habitLogId)
        {
            lblError.IsVisible = false;
            try
            {
                var logResult = _habitLogService.GetByID(habitLogId);
                if (!logResult.IsSuccess || logResult.Value == null)
                {
                    ShowError("Log not found or access denied.");
                    pnlDetails.IsVisible = false;
                    return;
                }

                HabitLog log = logResult.Value;

                // Fetch habit name for a nicer display
                string habitName = log.HabitName;
               

                // Fill fields
                txtHabitLogID.Text = log.HabitLogID.ToString();
                txtHabitName.Text = habitName;
                txtLogDate.Text = log.LogDate.ToString("yyyy-MM-dd");
                chkCompleted.IsChecked = log.Completed;
                txtCompletedAt.Text = log.CompletedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? "—";
                txtNotes.Text = string.IsNullOrWhiteSpace(log.Notes) ? "—" : log.Notes;
                txtCreatedAt.Text = log.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");

                pnlFind.IsVisible = false;
                pnlDetails.IsVisible = true;
            }
            catch (Exception ex)
            {
                ShowError($"Error: {ex.Message}");
            }
        }

        private void Close_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.IsVisible = true;
        }
    }
}