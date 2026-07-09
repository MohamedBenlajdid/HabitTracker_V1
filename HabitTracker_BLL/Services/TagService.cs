using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class TagService
    {
        private readonly TagRepository _repo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string CREATE_PERMISSION = "TAG_CREATE";
        public const string UPDATE_PERMISSION = "TAG_UPDATE";
        public const string DELETE_PERMISSION = "TAG_DELETE";
        public const string VIEW_PERMISSION   = "TAG_VIEW";

        public TagService(CurrentUser currentUser)
        {
            _repo = new TagRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(Tag tag, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(tag.Name))
                result.Add("Tag name is required.");

            if (!string.IsNullOrWhiteSpace(tag.Name))
            {
                int? excludedId = isUpdate ? tag.TagID : (int?)null;
                if (_repo.IsNameExist(tag.Name, excludedId))
                    result.Add("A tag with this name already exists.");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(Tag tag)
        {
            if (!_currentUser.HasPermission(CREATE_PERMISSION))
                return Result<int>.Failure("Access denied.");

            var validation = Validate(tag, false);
            if (!validation.IsSuccess)
                return Result<int>.Failure(string.Join(" ", validation.Errors));

            int newId = _repo.Create(tag);
            if (newId <= 0)
                return Result<int>.Failure("Insert failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "Tags",
                RecordID = newId,
                NewValues = $"Name={tag.Name}",
                MachineName = Environment.MachineName
            });

            return Result<int>.Success(newId);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<bool> Update(Tag tag)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = Validate(tag, true);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            bool updated = _repo.Update(tag);
            if (!updated)
                return Result<bool>.Failure("Update failed (maybe the record does not exist).");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "UPDATE",
                TableName = "Tags",
                RecordID = tag.TagID,
                NewValues = $"Name={tag.Name}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int tagId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var existing = _repo.GetByID(tagId);
            if (existing == null)
                return Result<bool>.Failure("Tag not found.");

            bool deleted = _repo.Delete(tagId);
            if (!deleted)
                return Result<bool>.Failure("Delete failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "Tags",
                RecordID = tagId,
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<Tag> GetByID(int tagId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<Tag>.Failure("Access denied.");

            var tag = _repo.GetByID(tagId);
            if (tag == null)
                return Result<Tag>.Failure("Tag not found.");

            return Result<Tag>.Success(tag);
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<Tag>> GetAll()
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<Tag>>.Failure("Access denied.");

            var tags = _repo.GetAll();
            return Result<List<Tag>>.Success(tags);
        }

        // =========================
        // GET BY NAME
        // =========================
        public Result<Tag> GetByName(string name)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<Tag>.Failure("Access denied.");

            var tag = _repo.GetByName(name);
            if (tag == null)
                return Result<Tag>.Failure("Tag not found.");

            return Result<Tag>.Success(tag);
        }

        // =========================
        // CHECK NAME EXISTS
        // =========================
        public Result<bool> IsNameExist(string name, int? excludeId = null)
        {
            return Result<bool>.Success(_repo.IsNameExist(name, excludeId));
        }
    }
}