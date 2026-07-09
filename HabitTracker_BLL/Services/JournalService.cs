using System;
using System.Collections.Generic;
using System.Linq;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class JournalService
    {
        private readonly JournalEntryRepository _entryRepo;
        private readonly TagRepository _tagRepo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string CREATE_PERMISSION = "JOURNAL_CREATE";
        public const string UPDATE_PERMISSION = "JOURNAL_UPDATE";
        public const string DELETE_PERMISSION = "JOURNAL_DELETE";
        public const string VIEW_PERMISSION   = "JOURNAL_VIEW";

        public JournalService(CurrentUser currentUser)
        {
            _entryRepo = new JournalEntryRepository();
            _tagRepo = new TagRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult ValidateEntry(JournalEntry entry, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(entry.Title))
                result.Add("Title is required.");

            if (entry.UserID <= 0)
                result.Add("User is required.");

            if (entry.EntryDate == default(DateTime))
                result.Add("Entry date is required.");

            if (!string.IsNullOrWhiteSpace(entry.Title) && entry.UserID > 0)
            {
                int? excludedId = isUpdate ? entry.JournalEntryID : (int?)null;
                if (_entryRepo.IsTitleExist(entry.UserID, entry.Title, excludedId))
                    result.Add("A journal entry with this title already exists for the user.");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(JournalEntry entry)
        {
            if (!_currentUser.HasPermission(CREATE_PERMISSION))
                return Result<int>.Failure("Access denied.");

            var validation = ValidateEntry(entry, false);
            if (!validation.IsSuccess)
                return Result<int>.Failure(string.Join(" ", validation.Errors));

            int newId = _entryRepo.Create(entry);
            if (newId <= 0)
                return Result<int>.Failure("Insert failed.");

            // Audit
            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "JournalEntries",
                RecordID = newId,
                NewValues = $"Title={entry.Title}",
                MachineName = Environment.MachineName
            });

            return Result<int>.Success(newId);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<bool> Update(JournalEntry entry)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = ValidateEntry(entry, true);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            bool updated = _entryRepo.Update(entry);
            if (!updated)
                return Result<bool>.Failure("Update failed (maybe the record does not exist).");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "UPDATE",
                TableName = "JournalEntries",
                RecordID = entry.JournalEntryID,
                NewValues = $"Title={entry.Title}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int entryId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var existing = _entryRepo.GetByID(entryId);
            if (existing == null)
                return Result<bool>.Failure("Journal entry not found.");

            bool deleted = _entryRepo.Delete(entryId);
            if (!deleted)
                return Result<bool>.Failure("Delete failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "JournalEntries",
                RecordID = entryId,
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<JournalEntry> GetByID(int entryId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<JournalEntry>.Failure("Access denied.");

            var entry = _entryRepo.GetByID(entryId);
            if (entry == null)
                return Result<JournalEntry>.Failure("Journal entry not found.");

            return Result<JournalEntry>.Success(entry);
        }

        // =========================
        // GET BY USER
        // =========================
        public Result<List<JournalEntry>> GetByUserID(int userId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<JournalEntry>>.Failure("Access denied.");

            var entries = _entryRepo.GetByUserID(userId);
            return Result<List<JournalEntry>>.Success(entries);
        }

        // =========================
        // TAG MANAGEMENT
        // =========================
        public Result<bool> AddTag(int entryId, int tagId)
        {
            // Could add separate permission if needed
            bool added = _entryRepo.AddTag(entryId, tagId); // using the method in JournalEntryRepository
            return added ? Result<bool>.Success(true) : Result<bool>.Failure("Failed to add tag.");
        }

        public Result<bool> RemoveTag(int entryId, int tagId)
        {
            bool removed = _entryRepo.RemoveTag(entryId, tagId);
            return removed ? Result<bool>.Success(true) : Result<bool>.Failure("Failed to remove tag.");
        }

        public Result<List<Tag>> GetTagsForEntry(int entryId)
        {
            var tags = _entryRepo.GetTagsForEntry(entryId);
            return Result<List<Tag>>.Success(tags);
        }

        public Result<List<JournalEntry>> GetEntriesByTag(int tagId)
        {
            var entries = _entryRepo.GetEntriesByTag(tagId);
            return Result<List<JournalEntry>>.Success(entries);
        }

        // =========================
        // TAGS CRUD (light)
        // =========================
        public Result<int> CreateTag(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result<int>.Failure("Tag name is required.");

            if (_tagRepo.IsNameExist(name))
                return Result<int>.Failure("Tag already exists.");

            var tag = new Tag { Name = name };
            int newId = _tagRepo.Create(tag);
            return Result<int>.Success(newId);
        }

        public Result<List<Tag>> GetAllTags()
        {
            return Result<List<Tag>>.Success(_tagRepo.GetAll());
        }
    }
}