using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class HabitLogService
    {
        private readonly HabitLogRepository _repo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string CREATE_PERMISSION = "HABITLOG_CREATE";
        public const string UPDATE_PERMISSION = "HABITLOG_UPDATE";
        public const string DELETE_PERMISSION = "HABITLOG_DELETE";
        public const string VIEW_PERMISSION   = "HABITLOG_VIEW";

        public HabitLogService(CurrentUser currentUser)
        {
            _repo = new HabitLogRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(HabitLog log, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (log.HabitID <= 0)
                result.Add("Habit is required.");

            if (log.LogDate == default(DateTime))
                result.Add("Log date is required.");

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(HabitLog log)
        {
            if (!_currentUser.HasPermission(CREATE_PERMISSION))
                return Result<int>.Failure("Access denied.");

            var validation = Validate(log, false);
            if (!validation.IsSuccess)
                return Result<int>.Failure(string.Join(" ", validation.Errors));

            // auto-set CompletedAt if not provided but completed
            if (log.Completed && log.CompletedAt == null)
                log.CompletedAt = DateTime.Now;

            int newId = _repo.Create(log);
            if (newId <= 0)
                return Result<int>.Failure("Insert failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "HabitLogs",
                RecordID = newId,
                NewValues = $"HabitID={log.HabitID}, Date={log.LogDate:yyyy-MM-dd}, Completed={log.Completed}",
                MachineName = Environment.MachineName
            });

            return Result<int>.Success(newId);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<bool> Update(HabitLog log)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = Validate(log, true);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            bool updated = _repo.Update(log);
            if (!updated)
                return Result<bool>.Failure("Update failed (maybe the record does not exist).");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "UPDATE",
                TableName = "HabitLogs",
                RecordID = log.HabitLogID,
                NewValues = $"Completed={log.Completed}, Notes={log.Notes}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int habitLogId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var existing = _repo.GetByID(habitLogId);
            if (existing == null)
                return Result<bool>.Failure("Habit log not found.");

            bool deleted = _repo.Delete(habitLogId);
            if (!deleted)
                return Result<bool>.Failure("Delete failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "HabitLogs",
                RecordID = habitLogId,
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<HabitLog> GetByID(int habitLogId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<HabitLog>.Failure("Access denied.");

            var log = _repo.GetByID(habitLogId);
            if (log == null)
                return Result<HabitLog>.Failure("Habit log not found.");

            return Result<HabitLog>.Success(log);
        }

        // =========================
        // GET BY HABIT
        // =========================
        public Result<List<HabitLog>> GetByHabit(int habitId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<HabitLog>>.Failure("Access denied.");

            var logs = _repo.GetByHabitID(habitId);
            return Result<List<HabitLog>>.Success(logs);
        }

        // =========================
        // GET BY DATE RANGE
        // =========================
        public Result<List<HabitLog>> GetByDateRange(int habitId, DateTime from, DateTime to)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<HabitLog>>.Failure("Access denied.");

            var logs = _repo.GetByDateRange(habitId, from, to);
            return Result<List<HabitLog>>.Success(logs);
        }

        // =========================
// GET BY USER AND DATE
// =========================
public Result<List<HabitLog>> GetByUserAndDate(int userId, DateTime logDate)
{
    if (!_currentUser.HasPermission(VIEW_PERMISSION))
        return Result<List<HabitLog>>.Failure("Access denied.");

    var logs = _repo.GetByUserAndDate(userId, logDate);
    return Result<List<HabitLog>>.Success(logs);
}

        // =========================
        // CHECK EXISTENCE (optional)
        // =========================
        public Result<bool> Exists(int habitLogId)
        {
            var log = _repo.GetByID(habitLogId);
            return Result<bool>.Success(log != null);
        }
    }
}