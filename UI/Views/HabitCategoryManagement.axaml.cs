using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace HabitTracker.UI.Views
{
    public partial class HabitCategoryManagement : Window
    {
        public HabitCategoryManagement()
        {
            InitializeComponent();
        }

        

        private async void OpenCU_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                var cuWindow = new HabitCategoryCU();   // create mode
                await cuWindow.ShowDialog(this);
            }
            catch (Exception ex)
            {
                // temporary error output
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void OpenView_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                var vWindow = new HabitCategoryV();   // create mode
                 vWindow.ShowDialog(this);
            }
            catch (Exception ex)
            {
                // temporary error output
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        // 1. Make the method async
private void OpenFind_Click(object sender, RoutedEventArgs e)
{
    var finder = new HabitCategoryF();

    // Use += to attach the event handler
    finder.OnCategorySelected += (selectedId) =>
    {
        if (selectedId.HasValue)
        {
            Console.WriteLine($"Selected category ID = {selectedId.Value}");
            // your logic here
        }
        else
        {
            Console.WriteLine("Selection cancelled.");
        }
    };

    finder.ShowDialog(this);   // opens modal, the event fires before closing
}


    }

}