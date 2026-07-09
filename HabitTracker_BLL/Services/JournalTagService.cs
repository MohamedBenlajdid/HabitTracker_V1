using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class JournalTagService
    {
        private readonly JournalTagRepository _repo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string LINK_PERMISSION   = "JOURNALTAG_LINK";
        public const string UNLINK_PERMISSION = "JOURNALTAG_UNLINK";
        public const string VIEW_PERMISSION   = "JOURNALTAG_VIEW";

        public JournalTagService(CurrentUser currentUser)
        {
            _repo = new JournalTagRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // ADD TAG TO ENTRY
        // =========================
        public Result<bool> AddTag(int journalEntryId, int tagId)
        {
            if (!_currentUser.HasPermission(LINK_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            if (_repo.Exists(journalEntryId, tagId))
                return Result<bool>.Failure("Tag is already linked to this entry.");

            bool added = _repo.Add(journalEntryId, tagId);
            if (!added)
                return Result<bool>.Failure("Failed to add tag.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "JournalTags",
                RecordID = null,
                NewValues = $"JournalEntryID={journalEntryId}, TagID={tagId}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // REMOVE TAG FROM ENTRY
        // =========================
        public Result<bool> RemoveTag(int journalEntryId, int tagId)
        {
            if (!_currentUser.HasPermission(UNLINK_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            if (!_repo.Exists(journalEntryId, tagId))
                return Result<bool>.Failure("Link does not exist.");

            bool removed = _repo.Remove(journalEntryId, tagId);
            if (!removed)
                return Result<bool>.Failure("Failed to remove tag.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "JournalTags",
                RecordID = null,
                OldValues = $"JournalEntryID={journalEntryId}, TagID={tagId}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET TAGS FOR ENTRY
        // =========================
        public Result<List<Tag>> GetTagsForEntry(int journalEntryId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<Tag>>.Failure("Access denied.");

            var tags = _repo.GetTagsForEntry(journalEntryId);
            return Result<List<Tag>>.Success(tags);
        }

        // =========================
        // GET ENTRIES FOR TAG
        // =========================
        public Result<List<JournalEntry>> GetEntriesForTag(int tagId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<JournalEntry>>.Failure("Access denied.");

            var entries = _repo.GetEntriesForTag(tagId);
            return Result<List<JournalEntry>>.Success(entries);
        }
    }
}