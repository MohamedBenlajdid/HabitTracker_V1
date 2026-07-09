using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class PermissionService
    {
        private readonly PermissionRepository _repo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string CREATE_PERMISSION = "PERMISSION_CREATE";
        public const string UPDATE_PERMISSION = "PERMISSION_UPDATE";
        public const string DELETE_PERMISSION = "PERMISSION_DELETE";
        public const string VIEW_PERMISSION   = "PERMISSION_VIEW";

        public PermissionService(CurrentUser currentUser)
        {
            _repo = new PermissionRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(Permission permission, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(permission.Name))
                result.Add("Permission name is required.");

            if (!string.IsNullOrWhiteSpace(permission.Name))
            {
                int? excludedId = isUpdate ? permission.PermissionID : (int?)null;
                if (_repo.IsNameExist(permission.Name, excludedId))
                    result.Add("A permission with this name already exists.");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(Permission permission)
        {
            if (!_currentUser.HasPermission(CREATE_PERMISSION))
                return Result<int>.Failure("Access denied.");

            var validation = Validate(permission, false);
            if (!validation.IsSuccess)
                return Result<int>.Failure(string.Join(" ", validation.Errors));

            int newId = _repo.Create(permission);
            if (newId <= 0)
                return Result<int>.Failure("Insert failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "Permissions",
                RecordID = newId,
                NewValues = $"Name={permission.Name}, Description={permission.Description}",
                MachineName = Environment.MachineName
            });

            return Result<int>.Success(newId);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<bool> Update(Permission permission)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = Validate(permission, true);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            bool updated = _repo.Update(permission);
            if (!updated)
                return Result<bool>.Failure("Update failed (maybe the record does not exist).");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "UPDATE",
                TableName = "Permissions",
                RecordID = permission.PermissionID,
                NewValues = $"Name={permission.Name}, Description={permission.Description}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int permissionId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var existing = _repo.GetByID(permissionId);
            if (existing == null)
                return Result<bool>.Failure("Permission not found.");

            bool deleted = _repo.Delete(permissionId);
            if (!deleted)
                return Result<bool>.Failure("Delete failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "Permissions",
                RecordID = permissionId,
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<Permission> GetByID(int permissionId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<Permission>.Failure("Access denied.");

            var permission = _repo.GetByID(permissionId);
            if (permission == null)
                return Result<Permission>.Failure("Permission not found.");

            return Result<Permission>.Success(permission);
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<Permission>> GetAll()
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<Permission>>.Failure("Access denied.");

            var permissions = _repo.GetAll();
            return Result<List<Permission>>.Success(permissions);
        }

        // =========================
        // GET BY NAME
        // =========================
        public Result<Permission> GetByName(string name)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<Permission>.Failure("Access denied.");

            var permission = _repo.GetByName(name);
            if (permission == null)
                return Result<Permission>.Failure("Permission not found.");

            return Result<Permission>.Success(permission);
        }
    }
}