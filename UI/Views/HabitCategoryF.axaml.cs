using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;

namespace HabitTracker.UI.Views
{
    public partial class HabitCategoryF : Window
    {
        // ========================
        // FIELDS
        // ========================
        private readonly HabitCategoryService _service;
        private List<HabitCategory> _allCategories = new();

        /// <summary>
        /// After the window closes with "Select", this contains the chosen category ID.
        /// Null if nothing was selected or the dialog was cancelled.
        /// </summary>
        /// 
        /// <summary>Fired when the user selects a category and the window is about to close.</summary>
public event Action<int?>? OnCategorySelected;

        public int? SelectedCategoryId { get; private set; }

        // ========================
        // CONSTRUCTOR
        // ========================
        public HabitCategoryF()
        {
            InitializeComponent();
            _service = new HabitCategoryService(AuthenticationService.CurrentUser);

            // Check view permission
            if (!AuthenticationService.CurrentUser.HasPermission(HabitCategoryService.VIEW_PERMISSION))
            {
                ShowError("Access denied – you do not have permission to view categories.");
                txtSearch.IsEnabled = false;
                lstCategories.IsEnabled = false;
            }

            // Load data when the window is fully open
            this.Loaded += OnLoaded;

            // Filter the list as the user types
            txtSearch.TextChanged += OnSearchTextChanged;
        }

        // ========================
        // LOAD ALL CATEGORIES
        // ========================
        private async void OnLoaded(object? sender, RoutedEventArgs e)
        {
            try
            {
                var result = await Task.Run(() => _service.GetAll());
                if (result.IsSuccess)
                {
                    _allCategories = result.Value ?? new List<HabitCategory>();
                    FillList(_allCategories);
                }
                else
                {
                    ShowError(result.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Failed to load categories: {ex.Message}");
            }
        }

        // ========================
        // BUILD THE LIST VISUALLY
        // ========================
        private void FillList(List<HabitCategory> categories)
        {
            lstCategories.Items.Clear();

            foreach (var cat in categories)
            {
                // Create the main row container
                var row = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("Auto,Auto,*"),
                    Margin = new Thickness(4),
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                };

                // 1) Color preview (small circle)
                var colorBorder = new Border
                {
                    Width = 22,
                    Height = 22,
                    CornerRadius = new CornerRadius(11),
                    Margin = new Thickness(0, 0, 10, 0),
                    Background = TryParseBrush(cat.Color)
                };
                row.Children.Add(colorBorder);
                Grid.SetColumn(colorBorder, 0);

                // 2) Icon (text)
                var iconBlock = new TextBlock
                {
                    Text = cat.Icon ?? "",
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 10, 0),
                    FontSize = 14
                };
                row.Children.Add(iconBlock);
                Grid.SetColumn(iconBlock, 1);

                // 3) Category name
                var nameBlock = new TextBlock
                {
                    Text = cat.Name,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
                    FontWeight = Avalonia.Media.FontWeight.SemiBold,
                    FontSize = 14
                };
                row.Children.Add(nameBlock);
                Grid.SetColumn(nameBlock, 2);

                // Wrap the row in a ListBoxItem and store the ID in Tag
                var item = new ListBoxItem
                {
                    Content = row,
                    Tag = cat.CategoryID   // <-- this is where we remember the ID
                };

                lstCategories.Items.Add(item);
            }
        }

        // ========================
        // SEARCH FILTERING
        // ========================
        private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
        {
            string filter = txtSearch.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(filter))
            {
                // Show everything
                FillList(_allCategories);
            }
            else
            {
                // Keep only those whose name contains the filter (case-insensitive)
                var filtered = _allCategories
                    .Where(c => c.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                FillList(filtered);
            }
        }

        // ========================
        // BUTTON HANDLERS
        // ========================
        private void Select_Click(object? sender, RoutedEventArgs e)
{
    if (lstCategories.SelectedItem is ListBoxItem selectedItem && selectedItem.Tag is int id)
    {
        // Fire the event with the chosen ID
        OnCategorySelected?.Invoke(id);
        SelectedCategoryId = id;   // keep it too, if needed
        Close(true);
    }
    else
    {
        ShowError("Please select a category first.");
    }
}

private void Cancel_Click(object? sender, RoutedEventArgs e)
{
    // Fire the event with null = no selection
    OnCategorySelected?.Invoke(null);
    SelectedCategoryId = null;
    Close(false);
}

        // ========================
        // HELPERS (same style as HabitCategoryCU)
        // ========================
        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.IsVisible = true;
        }

        /// <summary>
        /// Tries to parse a hex colour string into a brush.
        /// If it fails, returns a transparent brush.
        /// </summary>
        private Avalonia.Media.IBrush TryParseBrush(string hex)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(hex))
                    return Avalonia.Media.Brush.Parse(hex);
            }
            catch { }
            return Avalonia.Media.Brushes.Transparent;
        }
    }
}