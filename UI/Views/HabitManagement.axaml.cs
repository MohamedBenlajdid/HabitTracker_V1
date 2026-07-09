using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;

namespace HabitTracker.UI.Views
{
    public partial class HabitManagement : Window
    {
        private readonly HabitService _habitService;
        private readonly HabitCategoryService _catService;
        private List<Habit> _allHabits = new();
        private Dictionary<int, string> _categoryNames = new();

        public HabitManagement()
        {
            InitializeComponent();
            _habitService = new HabitService(AuthenticationService.CurrentUser);
            _catService = new HabitCategoryService(AuthenticationService.CurrentUser);

            if (!AuthenticationService.CurrentUser.HasPermission(HabitService.VIEW_PERMISSION))
            {
                ShowError("Access denied – cannot view habits.");
                return;
            }

            Loaded += OnLoaded;
            txtSearch.TextChanged += (s, e) => RefreshList();

            lstHabits.DoubleTapped += (s, e) =>
            {
                if (lstHabits.SelectedItem is ListBoxItem item && item.Tag is int id)
                    OpenEdit(id);
            };
        }

        private async void OnLoaded(object? sender, RoutedEventArgs e)
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                lblStatus.Text = "Loading habits...";
                lblError.IsVisible = false;

                var habitsResult = await Task.Run(() =>
                    _habitService.GetByUserID(AuthenticationService.CurrentUser.UserId));

                if (habitsResult.IsSuccess)
                    _allHabits = habitsResult.Value ?? new List<Habit>();
                else
                {
                    _allHabits.Clear();
                    ShowError(habitsResult.ErrorMessage);
                    return;
                }

                var catResult = await Task.Run(() => _catService.GetAll());
                if (catResult.IsSuccess && catResult.Value != null)
                    _categoryNames = catResult.Value.ToDictionary(c => c.CategoryID, c => c.Name);

                RefreshList();
                lblStatus.Text = $"{_allHabits.Count} habit(s) loaded.";
            }
            catch (Exception ex)
            {
                ShowError($"Failed to load data: {ex.Message}");
                lblStatus.Text = "Error loading habits.";
            }
        }

        private void RefreshList()
        {
            lstHabits.Items.Clear();
            string filter = txtSearch.Text?.Trim() ?? "";

            var filtered = string.IsNullOrEmpty(filter)
                ? _allHabits
                : _allHabits.Where(h => h.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var h in filtered)
            {
                string catName = "—";
                if (h.CategoryID.HasValue && _categoryNames.TryGetValue(h.CategoryID.Value, out var cname))
                    catName = cname;

                string targetInfo = $"{h.TargetPerWeek}/w";
                if (h.TargetPerDay.HasValue) targetInfo += $"  ·  {h.TargetPerDay}/d";

                var row = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("200,Auto,*,Auto"),
                    Margin = new Thickness(4, 2)
                };

                var nameBlock = new TextBlock
                {
                    Text = h.Name,
                    FontWeight = FontWeight.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis
                };
                row.Children.Add(nameBlock);
                Grid.SetColumn(nameBlock, 0);

                var catBlock = new TextBlock
                {
                    Text = $"Cat: {catName}",
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(8, 0, 0, 0),
                    Width = 140
                };
                row.Children.Add(catBlock);
                Grid.SetColumn(catBlock, 1);

                var freqBlock = new TextBlock
                {
                    Text = targetInfo,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(8, 0, 0, 0)
                };
                row.Children.Add(freqBlock);
                Grid.SetColumn(freqBlock, 2);

                if (h.IsArchived)
                {
                    var archBlock = new TextBlock
                    {
                        Text = "Archived",
                        Foreground = Brushes.Gray,
                        FontStyle = FontStyle.Italic,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(8, 0, 0, 0)
                    };
                    row.Children.Add(archBlock);
                    Grid.SetColumn(archBlock, 3);
                }

                var item = new ListBoxItem
                {
                    Content = row,
                    Tag = h.HabitID
                };
                lstHabits.Items.Add(item);
            }
        }

        // ========================
        // EXISTING BUTTON HANDLERS
        // ========================
        private async void New_Click(object? sender, RoutedEventArgs e)
        {
            var cu = new HabitCU();
            bool? saved = await cu.ShowDialog<bool>(this);
            if (saved == true)
                await LoadDataAsync();
        }

        private void View_Click(object? sender, RoutedEventArgs e)
        {
            int? id = GetSelectedHabitId();
            if (!id.HasValue)
            {
                ShowError("Please select a habit first.");
                return;
            }
            var viewer = new HabitV(id.Value);
            viewer.ShowDialog(this);
        }

        private async void Find_Click(object? sender, RoutedEventArgs e)
        {
            var finder = new HabitF();
            bool? ok = await finder.ShowDialog<bool>(this);
            if (ok == true && finder.SelectedHabitId.HasValue)
            {
                var viewer = new HabitV(finder.SelectedHabitId.Value);
                viewer.ShowDialog(this);
            }
        }

        private async void Delete_Click(object? sender, RoutedEventArgs e)
        {
            int? id = GetSelectedHabitId();
            if (!id.HasValue)
            {
                ShowError("Please select a habit first.");
                return;
            }

            if (!await ConfirmAsync("Are you sure you want to delete this habit?", this))
                return;

            try
            {
                var result = await Task.Run(() => _habitService.Delete(id.Value));
                if (result.IsSuccess)
                {
                    lblStatus.Text = "Habit deleted.";
                    await LoadDataAsync();
                }
                else
                    ShowError(result.ErrorMessage);
            }
            catch (Exception ex)
            {
                ShowError($"Delete failed: {ex.Message}");
            }
        }

        private async void OpenEdit(int habitId)
        {
            var cu = new HabitCU(habitId);
            bool? saved = await cu.ShowDialog<bool>(this);
            if (saved == true)
                await LoadDataAsync();
        }

        // ========================
        // NEW HabitLog BUTTONS
        // ========================
        private void OpenDailyLog_Click(object? sender, RoutedEventArgs e)
        {
            var dailyLogWindow = new HabitLogCU();
            dailyLogWindow.ShowDialog(this);
        }

        private void OpenFilterLogs_Click(object? sender, RoutedEventArgs e)
        {
            var filterWindow = new HabitLogF();
            filterWindow.ShowDialog(this);
        }

        private void OpenViewLogs_Click(object? sender, RoutedEventArgs e)
        {
            var viewWindow = new HabitLogV();
            viewWindow.ShowDialog(this);
        }

        // ========================
        // HELPERS (unchanged)
        // ========================
        private int? GetSelectedHabitId()
        {
            if (lstHabits.SelectedItem is ListBoxItem item && item.Tag is int id)
                return id;
            return null;
        }

        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.IsVisible = true;
        }

        private static async Task<bool> ConfirmAsync(string message, Window owner)
        {
            bool result = false;
            var tcs = new TaskCompletionSource<bool>();

            var dlg = new Window
            {
                Title = "Confirm",
                Width = 300,
                Height = 120,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                CanResize = false,
                Content = new StackPanel
                {
                    Margin = new Thickness(15),
                    Children =
                    {
                        new TextBlock
                        {
                            Text = message,
                            TextWrapping = TextWrapping.Wrap,
                            Margin = new Thickness(0, 0, 0, 10)
                        },
                        new StackPanel
                        {
                            Orientation = Orientation.Horizontal,
                            HorizontalAlignment = HorizontalAlignment.Right,
                            Spacing = 10,
                            Children =
                            {
                                new Button { Content = "Yes", Width = 70 },
                                new Button { Content = "No",  Width = 70 }
                            }
                        }
                    }
                }
            };

            if (dlg.Content is StackPanel rootPanel)
            {
                var buttonsPanel = rootPanel.Children[1] as StackPanel;
                if (buttonsPanel != null)
                {
                    var yesBtn = buttonsPanel.Children[0] as Button;
                    var noBtn  = buttonsPanel.Children[1] as Button;

                    yesBtn!.Click += (_, _) => { result = true; dlg.Close(); };
                    noBtn!.Click += (_, _) => { result = false; dlg.Close(); };
                }
            }

            dlg.Closed += (_, _) => tcs.TrySetResult(result);

            await dlg.ShowDialog<bool>(owner);
            return result;
        }
    }
}