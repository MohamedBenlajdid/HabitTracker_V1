using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class ErrorLogService
    {
        private readonly ErrorLogRepository _repo;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string VIEW_PERMISSION = "ERRORLOG_VIEW";
        public const string DELETE_PERMISSION = "ERRORLOG_DELETE";

        public ErrorLogService(CurrentUser currentUser)
        {
            _repo = new ErrorLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // INSERT (typically called automatically by error handlers)
        // =========================
        public Result<long> Insert(ErrorLog log)
        {
            // No special permission needed for writing errors – usually open internally
            long newId = _repo.Create(log);
            if (newId <= 0)
                return Result<long>.Failure("Failed to log error.");
            return Result<long>.Success(newId);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<ErrorLog> GetByID(long errorLogId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<ErrorLog>.Failure("Access denied.");

            var log = _repo.GetByID(errorLogId);
            if (log == null)
                return Result<ErrorLog>.Failure("Error log not found.");

            return Result<ErrorLog>.Success(log);
        }

        // =========================
        // GET BY USER
        // =========================
        public Result<List<ErrorLog>> GetByUser(int userId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<ErrorLog>>.Failure("Access denied.");

            var logs = _repo.GetByUserID(userId);
            return Result<List<ErrorLog>>.Success(logs);
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<ErrorLog>> GetAll()
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<ErrorLog>>.Failure("Access denied.");

            var logs = _repo.GetAll();
            return Result<List<ErrorLog>>.Success(logs);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(long errorLogId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            bool deleted = _repo.Delete(errorLogId);
            if (!deleted)
                return Result<bool>.Failure("Delete failed (maybe the record does not exist).");

            return Result<bool>.Success(true);
        }
    }
}