using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;

namespace HabitTracker.UI.Views
{
    public partial class HabitLogF : Window
    {
        private readonly HabitLogService _habitLogService;
        private readonly CurrentUser _currentUser;

        // Public property to retrieve selected Log ID after the window closes
        public int? SelectedHabitLogID { get; private set; }

        public ObservableCollection<LogRow> LogRows { get; } = new();

        public HabitLogF()
        {
            InitializeComponent();
            _currentUser = AuthenticationService.CurrentUser; // adjust to your DI/global
            _habitLogService = new HabitLogService(_currentUser);

            dpLogDate.SelectedDate = DateTime.Now;
            LoadLogs();
        }

        private void Load_Click(object? sender, RoutedEventArgs e) => LoadLogs();

        private void LoadLogs()
        {
            lblError.IsVisible = false;
            try
            {
                DateTime? selected = dpLogDate.SelectedDate?.DateTime;  // <--- fixed conversion
                if (selected == null)
                {
                    ShowError("Please select a date.");
                    return;
                }
                DateTime logDate = selected.Value;

                // Use the service method to get logs for the current user and date
                var result = _habitLogService.GetByUserAndDate(_currentUser.UserId, logDate);
                if (!result.IsSuccess)
                {
                    ShowError(result.ErrorMessage ?? "Could not load logs.");
                    return;
                }

                var logs = result.Value ?? new List<HabitLog>();

                // Build rows, assuming HabitLog has a HabitName property (may need a join in service/DAL)
                // If not, you'll need to fetch habit names – I'll assume you add a HabitName field to HabitLog
                // or fetch habits separately. For simplicity, we'll include a placeholder if missing.
                LogRows.Clear();
                foreach (var log in logs)
                {
                    LogRows.Add(new LogRow
                    {
                        HabitLogID = log.HabitLogID,
                        HabitName =  log.HabitName,  // adjust as needed
                        Completed = log.Completed,
                        Notes = log.Notes ?? string.Empty
                    });
                }

                itemsControl.ItemsSource = LogRows;
            }
            catch (Exception ex)
            {
                ShowError($"Error: {ex.Message}");
            }
        }

        private void Select_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int logId)
            {
                SelectedHabitLogID = logId;
                Close(true); // Indicate success
            }
        }

        private void Cancel_Click(object? sender, RoutedEventArgs e)
        {
            SelectedHabitLogID = null;
            Close(false);
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.IsVisible = true;
        }
    }

    // Simple view model for display
    public class LogRow
    {
        public int HabitLogID { get; set; }
        public string HabitName { get; set; } = string.Empty;
        public bool Completed { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}