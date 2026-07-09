using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;

namespace HabitTracker.UI.Views
{
    public partial class HabitF : Window
    {
        private readonly HabitService _habitService;
        private readonly HabitCategoryService _catService;
        private List<Habit> _allHabits = new();
        private Dictionary<int, string> _categoryNames = new();

        public event Action<int?>? OnHabitSelected;

         /// <summary>Carries the last selected habit ID (null if cancelled).</summary>
        public int? SelectedHabitId { get; private set; }

        // ========================
        // CONSTRUCTOR
        // ========================
        public HabitF()
        {
            InitializeComponent();
            _habitService = new HabitService(AuthenticationService.CurrentUser);
            _catService = new HabitCategoryService(AuthenticationService.CurrentUser);

            if (!AuthenticationService.CurrentUser.HasPermission(HabitService.VIEW_PERMISSION))
            {
                ShowError("Access denied – cannot view habits.");
                txtSearch.IsEnabled = false;
                lstHabits.IsEnabled = false;
                return;
            }

            Loaded += async (s, e) => await LoadDataAsync();
            txtSearch.TextChanged += OnSearchTextChanged;
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            try
            {
                // Load all habits for the current user (adjust if needed)
                var habitsResult = await System.Threading.Tasks.Task.Run(() =>
                    _habitService.GetByUserID(AuthenticationService.CurrentUser.UserId));
                if (habitsResult.IsSuccess)
                    _allHabits = habitsResult.Value ?? new List<Habit>();
                else
                {
                    ShowError(habitsResult.ErrorMessage);
                    return;
                }

                // Load all categories to map IDs → names
                var catResult = await System.Threading.Tasks.Task.Run(() => _catService.GetAll());
                if (catResult.IsSuccess && catResult.Value != null)
                {
                    _categoryNames = catResult.Value.ToDictionary(c => c.CategoryID, c => c.Name);
                }

                FillList(_allHabits);
            }
            catch (Exception ex)
            {
                ShowError($"Failed to load data: {ex.Message}");
            }
        }

        private void FillList(List<Habit> habits)
        {
            lstHabits.Items.Clear();
            foreach (var h in habits)
            {
                // Build a display row
                var row = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8, Margin = new Avalonia.Thickness(4) };

                string catName = "—";
                if (h.CategoryID.HasValue && _categoryNames.TryGetValue(h.CategoryID.Value, out var name))
                    catName = name;

                var nameBlock = new TextBlock
                {
                    Text = $"{h.Name}",
                    FontWeight = FontWeight.SemiBold,
                    Width = 160,
                    TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis
                };
                var catBlock = new TextBlock { Text = $"Cat: {catName}", Width = 120 };
                var freqBlock = new TextBlock { Text = $"{h.TargetPerWeek}/week", Width = 80 };

                row.Children.Add(nameBlock);
                row.Children.Add(catBlock);
                row.Children.Add(freqBlock);

                var item = new ListBoxItem
                {
                    Content = row,
                    Tag = h.HabitID   // store ID
                };
                lstHabits.Items.Add(item);
            }
        }

        private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
        {
            string filter = txtSearch.Text?.Trim() ?? "";
            var filtered = string.IsNullOrEmpty(filter)
                ? _allHabits
                : _allHabits.Where(h => h.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
            FillList(filtered);
        }

        private void Select_Click(object? sender, RoutedEventArgs e)
{
    if (lstHabits.SelectedItem is ListBoxItem selected && selected.Tag is int id)
    {
        SelectedHabitId = id;                     // store the ID
        OnHabitSelected?.Invoke(id);              // fire the event (if anyone listens)
        Close(true);                              // close the dialog with OK result
    }
    else
    {
        ShowError("Please select a habit first.");
    }
}

private void Cancel_Click(object? sender, RoutedEventArgs e)
{
    SelectedHabitId = null;                       // no selection
    OnHabitSelected?.Invoke(null);                // notify that it was cancelled
    Close(false);                                 // close the dialog with Cancel result
}

        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.IsVisible = true;
        }
    }
}