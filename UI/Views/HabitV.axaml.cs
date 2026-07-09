using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;

namespace HabitTracker.UI.Views
{
    public partial class HabitV : Window
    {
        private readonly HabitService _habitService;
        private readonly HabitCategoryService _catService;

        public HabitV()
        {
            InitializeComponent();
            _habitService = new HabitService(AuthenticationService.CurrentUser);
            _catService = new HabitCategoryService(AuthenticationService.CurrentUser);

            if (!AuthenticationService.CurrentUser.HasPermission(HabitService.VIEW_PERMISSION))
                ShowError("Access denied – cannot view habits.");
        }

        public HabitV(int habitId) : this()
        {
            LoadHabit(habitId);
        }

        private void Find_Click(object? sender, RoutedEventArgs e)
        {
            var finder = new HabitF();
            finder.OnHabitSelected += (id) =>
            {
                if (id.HasValue)
                    LoadHabit(id.Value);
                else
                    ShowError("No habit selected.");
            };
            finder.ShowDialog(this);
        }

        private async void LoadHabit(int id)
        {
            try
            {
                var result = await Task.Run(() => _habitService.GetByID(id));
                if (result.IsSuccess && result.Value != null)
                {
                    var h = result.Value;
                    txtId.Text = h.HabitID.ToString();
                    txtName.Text = h.Name;
                    txtTargetPerWeek.Text = h.TargetPerWeek?.ToString() ?? "—";
                    txtTargetPerDay.Text = h.TargetPerDay?.ToString() ?? "—";
                    txtReminder.Text = h.ReminderTime.HasValue ? h.ReminderTime.Value.ToString(@"hh\:mm") : "—";
                    txtDescription.Text = string.IsNullOrWhiteSpace(h.Description) ? "—" : h.Description;

                    // Load category name
                    if (h.CategoryID.HasValue)
                    {
                        var catResult = await Task.Run(() => _catService.GetByID(h.CategoryID.Value));
                        txtCategory.Text = catResult.IsSuccess && catResult.Value != null
                            ? catResult.Value.Name
                            : "Unknown";
                    }
                    else
                    {
                        txtCategory.Text = "—";
                    }

                    lblError.IsVisible = false;
                }
                else
                {
                    ClearFields();
                    ShowError(result.ErrorMessage ?? "Habit not found.");
                }
            }
            catch (Exception ex)
            {
                ClearFields();
                ShowError($"Failed to load habit: {ex.Message}");
            }
        }

        private void ClearFields()
        {
            txtId.Text = txtName.Text = txtCategory.Text = txtTargetPerWeek.Text =
            txtTargetPerDay.Text = txtReminder.Text = txtDescription.Text = "—";
        }

        private void Close_Click(object? sender, RoutedEventArgs e) => Close();
        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.IsVisible = true;
        }
    }
}