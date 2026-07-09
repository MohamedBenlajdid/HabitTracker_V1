using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class MoodService
    {
        private readonly MoodRepository _repo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string CREATE_PERMISSION = "MOOD_CREATE";
        public const string UPDATE_PERMISSION = "MOOD_UPDATE";
        public const string DELETE_PERMISSION = "MOOD_DELETE";
        public const string VIEW_PERMISSION   = "MOOD_VIEW";

        public MoodService(CurrentUser currentUser)
        {
            _repo = new MoodRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(Mood mood, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(mood.Name))
                result.Add("Mood name is required.");

            if (!string.IsNullOrWhiteSpace(mood.Name))
            {
                int? excludedId = isUpdate ? mood.MoodID : (int?)null;
                if (_repo.IsNameExist(mood.Name, excludedId))
                    result.Add("A mood with this name already exists.");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(Mood mood)
        {
            if (!_currentUser.HasPermission(CREATE_PERMISSION))
                return Result<int>.Failure("Access denied.");

            var validation = Validate(mood, false);
            if (!validation.IsSuccess)
                return Result<int>.Failure(string.Join(" ", validation.Errors));

            int newId = _repo.Create(mood);
            if (newId <= 0)
                return Result<int>.Failure("Insert failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "Moods",
                RecordID = newId,
                NewValues = $"Name={mood.Name}, Emoji={mood.Emoji}, Color={mood.Color}",
                MachineName = Environment.MachineName
            });

            return Result<int>.Success(newId);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<bool> Update(Mood mood)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = Validate(mood, true);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            bool updated = _repo.Update(mood);
            if (!updated)
                return Result<bool>.Failure("Update failed (maybe the record does not exist).");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "UPDATE",
                TableName = "Moods",
                RecordID = mood.MoodID,
                NewValues = $"Name={mood.Name}, Emoji={mood.Emoji}, Color={mood.Color}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int moodId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var existing = _repo.GetByID(moodId);
            if (existing == null)
                return Result<bool>.Failure("Mood not found.");

            bool deleted = _repo.Delete(moodId);
            if (!deleted)
                return Result<bool>.Failure("Delete failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "Moods",
                RecordID = moodId,
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<Mood> GetByID(int moodId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<Mood>.Failure("Access denied.");

            var mood = _repo.GetByID(moodId);
            if (mood == null)
                return Result<Mood>.Failure("Mood not found.");

            return Result<Mood>.Success(mood);
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<Mood>> GetAll()
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<Mood>>.Failure("Access denied.");

            var moods = _repo.GetAll();
            return Result<List<Mood>>.Success(moods);
        }

        // =========================
        // GET BY NAME
        // =========================
        public Result<Mood> GetByName(string name)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<Mood>.Failure("Access denied.");

            var mood = _repo.GetByName(name);
            if (mood == null)
                return Result<Mood>.Failure("Mood not found.");

            return Result<Mood>.Success(mood);
        }
    }
}