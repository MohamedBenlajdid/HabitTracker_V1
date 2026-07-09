using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;

namespace HabitTracker.UI.Views
{
    public partial class HabitCategoryCU : Window
    {
        private readonly HabitCategoryService _service;
        private readonly bool _isUpdate;
        private readonly int? _categoryId;

        // ========================
        // CONSTRUCTORS
        // ========================

        // 1) Create mode (no CategoryID)
        public HabitCategoryCU()
        {
            InitializeComponent();
            _isUpdate = false;
            Title = "New Habit Category";
            _service = new HabitCategoryService(AuthenticationService.CurrentUser);

             Console.WriteLine($"txtName      : {txtName != null}");
    Console.WriteLine($"txtIcon      : {txtIcon != null}");
    Console.WriteLine($"txtColor     : {txtColor != null}");
    Console.WriteLine($"colorPreview : {colorPreview != null}");
    Console.WriteLine($"lblError     : {lblError != null}");

        }

        // 2) Update mode (load existing data)
        public HabitCategoryCU(int categoryId) : this()
        {
            _isUpdate = true;
            _categoryId = categoryId;
            Title = "Edit Habit Category";
            LoadExistingCategory(categoryId);
        }


        // ========================
        // LOAD EXISTING CATEGORY
        // ========================
        private async void LoadExistingCategory(int id)
        {
            try
            {
                var result = await Task.Run(() => _service.GetByID(id));
                if (result.IsSuccess)
                {
                    var loaded = result.Value;
                    txtName.Text = loaded.Name;
                    txtIcon.Text = loaded.Icon;
                    txtColor.Text = loaded.Color;
                    UpdateColorPreview(loaded.Color);
                }
                else
                {
                    ShowError(result.ErrorMessage);
                    Close(false);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Failed to load category: {ex.Message}");
            }
        }

        // ========================
        // SAVE
        // ========================
        public async void Save_Click(object? sender, RoutedEventArgs e)
{
    Console.WriteLine("========== Save_Click Started ==========");

    try
    {
        Console.WriteLine("[1] Entered Save_Click.");

Console.WriteLine($"txtName == null : {txtName == null}");

Console.WriteLine("About to read txtName.Text...");

string? name = txtName.Text;

Console.WriteLine($"txtName.Text = '{name}'");

Console.WriteLine("About to validate...");

if (string.IsNullOrWhiteSpace(name))
{
    Console.WriteLine("Name is empty.");
    ShowError("Category name is required.");
    return;
}

Console.WriteLine("Category name is valid.");

        var color = txtColor.Text?.Trim() ?? "";
        Console.WriteLine($"[4] Color entered: '{color}'");

        if (!IsValidHexColor(color))
        {
            Console.WriteLine("[5] Invalid color format.");
            ShowError("Invalid color format. Use #RRGGBB or #AARRGGBB.");
            return;
        }

        Console.WriteLine("[6] Color format is valid.");

        var category = new HabitCategory
        {
            Name = txtName.Text!,
            Icon = txtIcon.Text ?? "",
            Color = color
        };

        Console.WriteLine("[7] HabitCategory object created.");
        Console.WriteLine($"     Name : {category.Name}");
        Console.WriteLine($"     Icon : {category.Icon}");
        Console.WriteLine($"     Color: {category.Color}");

        if (!_isUpdate)
        {
            Console.WriteLine("[8] INSERT MODE.");

            Console.WriteLine("[9] Calling HabitCategoryService.Insert()...");

            var result = await Task.Run(() => _service.Insert(category));

            Console.WriteLine("[10] Insert() returned.");
            Console.WriteLine($"      IsSuccess   : {result.IsSuccess}");
            Console.WriteLine($"      ErrorMessage: {result.ErrorMessage}");

            if (result.IsSuccess)
            {
                Console.WriteLine("[11] Insert successful. Closing window.");
                Close(true);
            }
            else
            {
                Console.WriteLine("[12] Insert failed.");
                ShowError(result.ErrorMessage);
            }
        }
        else
        {
            Console.WriteLine("[8] UPDATE MODE.");

            category.CategoryID = _categoryId!.Value;

            Console.WriteLine($"[9] Updating CategoryID = {category.CategoryID}");

            Console.WriteLine("[10] Calling HabitCategoryService.Update()...");

            var result = await Task.Run(() => _service.Update(category));

            Console.WriteLine("[11] Update() returned.");
            Console.WriteLine($"      IsSuccess   : {result.IsSuccess}");
            Console.WriteLine($"      ErrorMessage: {result.ErrorMessage}");

            if (result.IsSuccess)
            {
                Console.WriteLine("[12] Update successful. Closing window.");
                Close(true);
            }
            else
            {
                Console.WriteLine("[13] Update failed.");
                ShowError(result.ErrorMessage);
            }
        }

        Console.WriteLine("========== Save_Click Finished Successfully ==========");
    }
    catch (Exception ex)
    {
        Console.WriteLine("========== EXCEPTION ==========");
        Console.WriteLine($"Message      : {ex.Message}");
        Console.WriteLine($"Source       : {ex.Source}");
        Console.WriteLine($"TargetSite   : {ex.TargetSite}");
        Console.WriteLine($"StackTrace   :");
        Console.WriteLine(ex.StackTrace);
        Console.WriteLine("================================");

        ShowError($"Unexpected error:\n\n{ex}");
    }
}

        // ========================
        // CANCEL
        // ========================
        public void Cancel_Click(object? sender, RoutedEventArgs e)
        {
            Close(false);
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
                colorPreview.Background = Avalonia.Media.Brush.Parse(color);
            }
            catch
            {
                colorPreview.Background = null;
            }
        }

        private bool IsValidHexColor(string color)
        {
            if (string.IsNullOrWhiteSpace(color))
                return false;

            string hex = color.StartsWith('#') ? color.Substring(1) : color;
            if (hex.Length != 6 && hex.Length != 8)
                return false;

            foreach (char c in hex)
                if (!Uri.IsHexDigit(c))
                    return false;

            return true;
        }
    }
}