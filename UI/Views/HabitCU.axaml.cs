using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;

namespace HabitTracker.UI.Views
{
    public partial class HabitCU : Window
    {
        private readonly HabitService _service;
        private readonly HabitCategoryService _catService;
        private readonly bool _isUpdate;
        private readonly int? _habitId;
        private int? _selectedCategoryId;

        // ========================
        // CONSTRUCTORS
        // ========================
        public HabitCU()
        {
            InitializeComponent();
            _isUpdate = false;
            Title = "New Habit";
            _service = new HabitService(AuthenticationService.CurrentUser);
            _catService = new HabitCategoryService(AuthenticationService.CurrentUser);
        }

        public HabitCU(int habitId) : this()
        {
            _isUpdate = true;
            _habitId = habitId;
            Title = "Edit Habit";
            LoadExistingHabit(habitId);
        }

        private async void LoadExistingHabit(int id)
        {
            try
            {
                var result = await Task.Run(() => _service.GetByID(id));
                if (result.IsSuccess && result.Value != null)
                {
                    
                    var h = result.Value;
                    txtName.Text = h.Name;
                    txtTargetPerWeek.Text = h.TargetPerWeek?.ToString() ?? "";
                    txtTargetPerDay.Text = h.TargetPerDay?.ToString() ?? "";
                    txtReminderTime.Text = h.ReminderTime?.ToString(@"hh\:mm") ?? "";
                    txtDescription.Text = h.Description;
                    chkArchived.IsChecked = h.IsArchived;

                    if (h.CategoryID.HasValue)
                    {
                        _selectedCategoryId = h.CategoryID;
                        LoadCategoryName(h.CategoryID.Value);
                    }
                }
                else
                {
                    ShowError(result.ErrorMessage ?? "Habit not found.");
                    Close(false);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Failed to load habit: {ex.Message}");
            }
        }

        // ========================
        // CATEGORY PICKER
        // ========================
        private void PickCategory_Click(object? sender, RoutedEventArgs e)
        {
            var finder = new HabitCategoryF();
            finder.OnCategorySelected += (catId) =>
            {
                if (catId.HasValue)
                {
                    _selectedCategoryId = catId;
                    LoadCategoryName(catId.Value);
                }
                else
                {
                    _selectedCategoryId = null;
                    lblCategoryName.Text = "No category";
                }
            };
            finder.ShowDialog(this);
        }

        private async void LoadCategoryName(int catId)
        {
            try
            {
                var result = await Task.Run(() => _catService.GetByID(catId));
                if (result.IsSuccess && result.Value != null)
                    lblCategoryName.Text = result.Value.Name;
                else
                    lblCategoryName.Text = "Unknown category";
            }
            catch
            {
                lblCategoryName.Text = "Unknown category";
            }
        }

        // ========================
        // SAVE
        // ========================
        private async void Save_Click(object? sender, RoutedEventArgs e)
        {
            // --- Client‑side validation ---
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                ShowError("Name is required.");
                return;
            }
            if (!int.TryParse(txtTargetPerWeek.Text, out int tpw) || tpw < 0)
            {
                ShowError("Target per week must be a positive number.");
                return;
            }
            int? tpd = null;
            if (!string.IsNullOrWhiteSpace(txtTargetPerDay.Text))
            {
                if (!int.TryParse(txtTargetPerDay.Text, out int parsed) || parsed < 0)
                {
                    ShowError("Target per day must be a positive number.");
                    return;
                }
                tpd = parsed;
            }
            TimeSpan? reminder = null;
            if (!string.IsNullOrWhiteSpace(txtReminderTime.Text))
            {
                if (!TimeSpan.TryParse(txtReminderTime.Text, out TimeSpan ts))
                {
                    ShowError("Reminder time must be in HH:mm format.");
                    return;
                }
                reminder = ts;
            }

            var habit = new Habit
            {
                Name = txtName.Text.Trim(),
                TargetPerWeek = tpw,
                TargetPerDay = tpd,
                ReminderTime = reminder,
                Description = txtDescription.Text?.Trim() ?? "",
                IsArchived = chkArchived.IsChecked == true,
                CategoryID = _selectedCategoryId,
                UserID = AuthenticationService.CurrentUser.UserId
            };

            try
            {
                if (!_isUpdate)
                {
                    var result = await Task.Run(() => _service.Insert(habit));
                    if (result.IsSuccess)
                        Close(true);
                    else
                        ShowError(result.ErrorMessage);
                }
                else
                {
                    habit.HabitID = _habitId!.Value;
                    var result = await Task.Run(() => _service.Update(habit));
                    if (result.IsSuccess)
                        Close(true);
                    else
                        ShowError(result.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Unexpected error: {ex.Message}");
            }
        }

        private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.IsVisible = true;
        }
    }
}