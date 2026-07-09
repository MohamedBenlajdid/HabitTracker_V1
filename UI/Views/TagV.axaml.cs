using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;
using System;

namespace HabitTracker.UI.Windows
{
    /// <summary>
    /// Event arguments carrying the selected TagID.
    /// </summary>


    public partial class TagV : Window
    {
        // -----------------------------------------------
        // PRIVATE FIELDS
        // -----------------------------------------------
        private readonly TagService _tagService;
        private Tag _currentTag;

        // -----------------------------------------------
        // PUBLIC PROPERTY
        // -----------------------------------------------
        public int? CurrentTagID => _currentTag?.TagID;

        // -----------------------------------------------
        // PUBLIC EVENT
        // -----------------------------------------------
        /// <summary>
        /// Fires when the user clicks "Select", carrying the loaded TagID.
        /// </summary>
        public event EventHandler<TagSelectedEventArgs> TagSelected;

        // -----------------------------------------------
        // CONSTRUCTOR
        // -----------------------------------------------
        /// <param name="tagId">Optional. If provided, the tag is loaded immediately.</param>
        public TagV(int? tagId = null)
        {
            InitializeComponent();
            _tagService = new TagService(AuthenticationService.CurrentUser);

            if (tagId.HasValue)
                LoadTag(tagId.Value);
        }

        // -----------------------------------------------
        // PUBLIC METHOD – allows external code to change the displayed tag
        // -----------------------------------------------
        public void LoadTag(int tagId)
        {
            var result = _tagService.GetByID(tagId);
            if (!result.IsSuccess)
            {
                ClearDisplay();
                return;
            }

            _currentTag = result.Value;   // TagService returns .Value
            DisplayCurrentTag();
        }

        // -----------------------------------------------
        // BUTTON HANDLERS
        // -----------------------------------------------
        private void BtnFind_Click(object sender, RoutedEventArgs e)
        {
            var finder = new TagF();
            finder.TagSelected += (s, args) =>
            {
                LoadTag(args.TagId);
            };
            finder.ShowDialog(this);
        }

        private void BtnSelect_Click(object sender, RoutedEventArgs e)
        {
            if (_currentTag == null) return;

            TagSelected?.Invoke(this, new TagSelectedEventArgs(_currentTag.TagID));
            Close();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // -----------------------------------------------
        // DISPLAY HELPERS
        // -----------------------------------------------
        private void DisplayCurrentTag()
        {
            if (_currentTag == null)
            {
                ClearDisplay();
                return;
            }

            txtTagId.Text = _currentTag.TagID.ToString();
            txtName.Text = _currentTag.Name;
            txtCreatedAt.Text = _currentTag.CreatedAt.ToString("yyyy-MM-dd HH:mm");

            btnSelect.IsEnabled = true;
        }

        private void ClearDisplay()
        {
            txtTagId.Text = string.Empty;
            txtName.Text = string.Empty;
            txtCreatedAt.Text = string.Empty;

            btnSelect.IsEnabled = false;
            _currentTag = null;
        }
    }
}