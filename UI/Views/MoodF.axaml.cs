using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HabitTracker.UI.Windows
{
    /// <summary>
    /// Event arguments that carry the selected MoodID.
    /// </summary>
    public class MoodSelectedEventArgs : EventArgs
    {
        public int MoodId { get; }
        public MoodSelectedEventArgs(int moodId) => MoodId = moodId;
    }

    public partial class MoodF : Window
    {
        // -----------------------------------------------
        // PRIVATE FIELDS
        // -----------------------------------------------
        private readonly MoodService _moodService;
        private List<Mood> _allMoods;         // full list from database
        private List<Mood> _filteredMoods;    // currently displayed list

        // -----------------------------------------------
        // PUBLIC EVENT
        // -----------------------------------------------
        /// <summary>
        /// Fires when the user selects a mood and clicks "Select".
        /// </summary>
        public event EventHandler<MoodSelectedEventArgs> MoodSelected;

        // -----------------------------------------------
        // CONSTRUCTOR
        // -----------------------------------------------
        public MoodF()
        {
            InitializeComponent();

            // Instantiate the service using the current logged‑in user
            _moodService = new MoodService(AuthenticationService.CurrentUser);

            // Load the full mood list on opening
            Loaded += OnLoaded;
        }

        // -----------------------------------------------
        // WINDOW LOADED
        // -----------------------------------------------
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // Default filter field: "Name"
            cmbFilterField.SelectedIndex = 0;
            RefreshMoods();
        }

        // -----------------------------------------------
        // BUTTON HANDLERS
        // -----------------------------------------------
        private void BtnFind_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            // Clear filter text and reload all moods
            txtFilterValue.Text = string.Empty;
            RefreshMoods();
        }

        private void BtnSelect_Click(object sender, RoutedEventArgs e)
        {
            if (lstMoods.SelectedIndex >= 0 && _filteredMoods != null &&
                lstMoods.SelectedIndex < _filteredMoods.Count)
            {
                var selectedMood = _filteredMoods[lstMoods.SelectedIndex];
                // Fire the event with the selected MoodID
                MoodSelected?.Invoke(this, new MoodSelectedEventArgs(selectedMood.MoodID));
                Close();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // -----------------------------------------------
        // LISTBOX SELECTION CHANGED
        // -----------------------------------------------
        private void LstMoods_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnSelect.IsEnabled = lstMoods.SelectedIndex >= 0;
        }

        // -----------------------------------------------
        // FILTERING & REFRESHING
        // -----------------------------------------------
        private void RefreshMoods()
        {
            // Fetch all moods from the service
            var result = _moodService.GetAll();
            if (!result.IsSuccess)
            {
                // Handle error gracefully — show empty list
                _allMoods = new List<Mood>();
                PopulateListBox(new List<Mood>());
                return;
            }

            _allMoods = result.Value;
            ApplyFilter();   // re‑applies the current filter text automatically
        }

        private void ApplyFilter()
        {
            if (_allMoods == null || _allMoods.Count == 0)
            {
                _filteredMoods = new List<Mood>();
                PopulateListBox(_filteredMoods);
                return;
            }

            string filterText = txtFilterValue.Text?.Trim();
            if (string.IsNullOrEmpty(filterText))
            {
                // No filter → show all
                _filteredMoods = new List<Mood>(_allMoods);
            }
            else
            {
                // Determine which field to filter on
                string field = (cmbFilterField.SelectedItem as ComboBoxItem)?.Content?.ToString();
                if (string.IsNullOrEmpty(field)) field = "Name";

                _filteredMoods = _allMoods.Where(m =>
                {
                    if (field == "Name")   return m.Name?.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0;
                    if (field == "Emoji")  return m.Emoji?.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0;
                    if (field == "Color")  return m.Color?.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0;
                    return false;
                }).ToList();
            }

            PopulateListBox(_filteredMoods);
        }

        private void PopulateListBox(List<Mood> moods)
        {
            lstMoods.Items.Clear();
            if (moods == null) return;

            foreach (var mood in moods)
            {
                // Simple formatted string – can be customised later
                string display = $"{mood.Name}    {mood.Emoji}    {mood.Color}";
                lstMoods.Items.Add(display);
            }

            // Disable select button when list is cleared
            btnSelect.IsEnabled = false;
        }
    }
}