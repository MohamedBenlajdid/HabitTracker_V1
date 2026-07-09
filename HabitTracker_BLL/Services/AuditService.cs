using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class AuditLogService
    {
        private readonly AuditLogRepository _repo;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string VIEW_PERMISSION = "AUDITLOG_VIEW";

        public AuditLogService(CurrentUser currentUser)
        {
            _repo = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<AuditLog> GetByID(long auditLogId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<AuditLog>.Failure("Access denied.");

            var log = _repo.GetByID(auditLogId);
            if (log == null)
                return Result<AuditLog>.Failure("Audit log not found.");

            return Result<AuditLog>.Success(log);
        }

        // =========================
        // GET BY USER
        // =========================
        public Result<List<AuditLog>> GetByUser(int userId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<AuditLog>>.Failure("Access denied.");

            var logs = _repo.GetByUserID(userId);
            return Result<List<AuditLog>>.Success(logs);
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<AuditLog>> GetAll()
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<AuditLog>>.Failure("Access denied.");

            var logs = _repo.GetAll();
            return Result<List<AuditLog>>.Success(logs);
        }
    }
}