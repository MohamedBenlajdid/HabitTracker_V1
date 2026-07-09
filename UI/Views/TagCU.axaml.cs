using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Services;
using HabitTracker.Models;
using System;

namespace HabitTracker.UI.Windows
{
    /// <summary>
    /// Event args carrying the saved TagID.
    /// </summary>
    public class TagSavedEventArgs : EventArgs
    {
        public int TagId { get; }
        public TagSavedEventArgs(int tagId) => TagId = tagId;
    }

    public partial class TagCU : Window
    {
        // -----------------------------------------------
        // PRIVATE FIELDS
        // -----------------------------------------------
        private readonly TagService _tagService;
        private readonly int? _existingTagId;   // null = create, otherwise update

        // -----------------------------------------------
        // PUBLIC EVENTS
        // -----------------------------------------------
        /// <summary>Fires after a successful Insert or Update, carrying the TagID.</summary>
        public event EventHandler<TagSavedEventArgs> TagSaved;

        /// <summary>Fires when the user clicks Cancel.</summary>
        public event EventHandler CancelClicked;

        // -----------------------------------------------
        // CONSTRUCTOR
        // -----------------------------------------------
        /// <param name="tagId">Pass an existing ID to edit; null to create a new tag.</param>
        public TagCU(int? tagId = null)
        {
            InitializeComponent();
            _tagService = new TagService(AuthenticationService.CurrentUser);
            _existingTagId = tagId;

            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (_existingTagId.HasValue)
                LoadExistingTag(_existingTagId.Value);
        }

        // -----------------------------------------------
        // LOAD EXISTING TAG (UPDATE MODE)
        // -----------------------------------------------
        private void LoadExistingTag(int tagId)
        {
            var result = _tagService.GetByID(tagId);
            if (result.IsSuccess)
            {
                var tag = result.Value;   // TagService returns .Value
                txtName.Text = tag.Name;
            }
            else
            {
                ShowError(result.ErrorMessage);
            }
        }

        // -----------------------------------------------
        // SAVE BUTTON
        // -----------------------------------------------
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            txtError.Text = string.Empty;

            var tag = new Tag
            {
                Name = txtName.Text?.Trim()
            };

            if (_existingTagId.HasValue)
            {
                // UPDATE
                tag.TagID = _existingTagId.Value;
                var result = _tagService.Update(tag);
                if (result.IsSuccess)
                    TagSaved?.Invoke(this, new TagSavedEventArgs(tag.TagID));
                else
                    ShowError(result.ErrorMessage);
            }
            else
            {
                // INSERT
                var result = _tagService.Insert(tag);
                if (result.IsSuccess)
                    TagSaved?.Invoke(this, new TagSavedEventArgs(result.Value)); // result.Value = new ID
                else
                    ShowError(result.ErrorMessage);
            }
        }

        // -----------------------------------------------
        // CANCEL BUTTON
        // -----------------------------------------------
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            CancelClicked?.Invoke(this, EventArgs.Empty);
            Close();
        }

        // -----------------------------------------------
        // ERROR HELPER
        // -----------------------------------------------
        private void ShowError(string message)
        {
            txtError.Text = message;
        }
    }
}