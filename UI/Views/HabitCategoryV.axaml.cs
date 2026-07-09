using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;

namespace HabitTracker.UI.Views
{
    public partial class HabitCategoryV : Window
    {
        // ========================
        // FIELDS
        // ========================
        private readonly HabitCategoryService _service;

        // ========================
        // CONSTRUCTORS
        // ========================
        public HabitCategoryV()
        {
            InitializeComponent();
            _service = new HabitCategoryService(AuthenticationService.CurrentUser);

            // Permission check
            if (!AuthenticationService.CurrentUser.HasPermission(HabitCategoryService.VIEW_PERMISSION))
            {
                ShowError("Access denied – you cannot view categories.");
                // Optionally disable the Find button
            }
        }

        /// <summary>
        /// Opens the viewer directly with a known ID.
        /// </summary>
        public HabitCategoryV(int categoryId) : this()
        {
            LoadCategory(categoryId);
        }

        // ========================
        // FIND BUTTON → opens HabitCategoryF
        // ========================
        private void Find_Click(object? sender, RoutedEventArgs e)
        {
            var finder = new HabitCategoryF();

            // Subscribe to the event – fires when user selects a category or cancels
            finder.OnCategorySelected += (selectedId) =>
            {
                if (selectedId.HasValue)
                {
                    // Load the chosen category
                    LoadCategory(selectedId.Value);
                }
                else
                {
                    ShowError("No category selected.");
                }
            };

            // Open as modal – the event will run before the dialog actually closes
            finder.ShowDialog(this);
        }

        // ========================
        // LOAD CATEGORY DATA
        // ========================
        private async void LoadCategory(int id)
        {
            try
            {
                // Run the DB call off the UI thread (keeps UI responsive)
                var result = await Task.Run(() => _service.GetByID(id));

                if (result.IsSuccess && result.Value != null)
                {
                    var cat = result.Value;
                    DisplayCategory(cat);
                }
                else
                {
                    ClearDisplay();
                    ShowError(result.ErrorMessage ?? "Category not found.");
                }
            }
            catch (Exception ex)
            {
                ClearDisplay();
                ShowError($"Failed to load category: {ex.Message}");
            }
        }

        // ========================
        // UPDATE UI WITH CATEGORY
        // ========================
        private void DisplayCategory(HabitCategory cat)
        {
            txtId.Text = cat.CategoryID.ToString();
            txtName.Text = cat.Name;
            txtIcon.Text = string.IsNullOrWhiteSpace(cat.Icon) ? "-" : cat.Icon;
            txtColor.Text = string.IsNullOrWhiteSpace(cat.Color) ? "-" : cat.Color;

            // Color preview (same helper as in CU)
            UpdateColorPreview(cat.Color);

            // Clear any previous error
            lblError.IsVisible = false;
        }

        private void ClearDisplay()
        {
            txtId.Text = "-";
            txtName.Text = "-";
            txtIcon.Text = "-";
            txtColor.Text = "-";
            colorPreview.Background = null;
        }

        // ========================
        // CLOSE BUTTON
        // ========================
        private void Close_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        // ========================
        // HELPERS
        // ========================
        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.IsVisible = true;
        }

        private void UpdateColorPreview(string color)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(color))
                    colorPreview.Background = Avalonia.Media.Brush.Parse(color);
                else
                    colorPreview.Background = null;
            }
            catch
            {
                colorPreview.Background = null;
            }
        }
    }
}