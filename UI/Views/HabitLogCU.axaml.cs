using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Interactivity;
using Avalonia.Controls;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;

namespace HabitTracker.UI.Views
{
    public partial class HabitLogCU : Window
    {
        private readonly CurrentUser _currentUser;
        private readonly HabitService _habitService;
        private readonly HabitLogService _habitLogService;
        private readonly int _userId;
        private readonly DateTime _logDate;

        public ObservableCollection<HabitLogRow> HabitRows { get; } = new();

        public HabitLogCU()
        {
            InitializeComponent();
            // In a real app, these would be injected or set before opening
            _currentUser = AuthenticationService.CurrentUser;  // assume global access
            _habitService = new HabitService(_currentUser);
            _habitLogService = new HabitLogService(_currentUser);
            _userId = _currentUser.UserId;
            _logDate = DateTime.Now.Date;

            txtUsername.Text = _currentUser.Email;
            txtDate.Text = _logDate.ToString("yyyy-MM-dd");

            Loaded += OnLoaded;
        }

        private void OnLoaded(object? sender, EventArgs e)
        {
            LoadHabitsAndLogs();
        }

        private void LoadHabitsAndLogs()
        {
            lblError.IsVisible = false;
            try
            {
                // 1. Get all habits for this user
                var habitsResult = _habitService.GetByUserID(_userId);
                if (!habitsResult.IsSuccess || habitsResult.Value == null)
                {
                    ShowError("Could not load habits.");
                    return;
                }
                var habits = habitsResult.Value;

                // 2. Get today's logs for this user
                var logsResult = _habitLogService.GetByUserAndDate(_userId, _logDate);
                if (!logsResult.IsSuccess)
                {
                    ShowError("Could not load today's logs.");
                    return;
                }
                var logs = logsResult.Value ?? new List<HabitLog>();

                // 3. Build a dictionary of existing logs keyed by HabitID
                var logDict = logs.ToDictionary(l => l.HabitID, l => l);

                // 4. Create rows – one per habit, with log data if present
                var rows = new List<HabitLogRow>();
                foreach (var habit in habits)
                {
                    logDict.TryGetValue(habit.HabitID, out var log);
                    rows.Add(new HabitLogRow
                    {
                        HabitID = habit.HabitID,
                        HabitName = habit.Name,
                        IsCompleted = log?.Completed ?? false,
                        Notes = log?.Notes ?? string.Empty,
                        ExistingLogId = log?.HabitLogID ?? 0
                    });
                }

                HabitRows.Clear();
                foreach (var row in rows) HabitRows.Add(row);
                itemsControl.ItemsSource = HabitRows;
            }
            catch (Exception ex)
            {
                ShowError($"Error: {ex.Message}");
            }
        }

        private async void Save_Click(object? sender, RoutedEventArgs e)
        {
            lblError.IsVisible = false;
            try
            {
                foreach (var row in HabitRows)
                {
                    bool hasData = row.IsCompleted || !string.IsNullOrWhiteSpace(row.Notes);

                    if (row.ExistingLogId > 0)
                    {
                        // Update existing log
                        var log = new HabitLog
                        {
                            HabitLogID = row.ExistingLogId,
                            HabitID = row.HabitID,
                            LogDate = _logDate,
                            Completed = row.IsCompleted,
                            Notes = row.Notes,
                            // CompletedAt will be handled inside service
                        };
                        var updateResult = _habitLogService.Update(log);
                        if (!updateResult.IsSuccess)
                            throw new Exception($"Failed to update log for habit '{row.HabitName}': {updateResult.ErrorMessage}");
                    }
                    else if (hasData)
                    {
                        // Insert new log
                        var log = new HabitLog
                        {
                            HabitID = row.HabitID,
                            LogDate = _logDate,
                            Completed = row.IsCompleted,
                            Notes = row.Notes,
                        };
                        var insertResult = _habitLogService.Insert(log);
                        if (!insertResult.IsSuccess)
                            throw new Exception($"Failed to insert log for habit '{row.HabitName}': {insertResult.ErrorMessage}");
                    }
                    // If no data and no existing log, skip (no action)
                }

                Close(true); // signal success
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void Cancel_Click(object? sender, RoutedEventArgs e)
        {
            Close(false);
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.IsVisible = true;
        }
    }

    // Simple view model for each row
    public class HabitLogRow : INotifyPropertyChanged
    {
        public int HabitID { get; set; }
        public string HabitName { get; set; } = string.Empty;

        private bool _isCompleted;
        public bool IsCompleted
        {
            get => _isCompleted;
            set { _isCompleted = value; OnPropertyChanged(); }
        }

        private string _notes = string.Empty;
        public string Notes
        {
            get => _notes;
            set { _notes = value; OnPropertyChanged(); }
        }

        public int ExistingLogId { get; set; } // 0 if new

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}