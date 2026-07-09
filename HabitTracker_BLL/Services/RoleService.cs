using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class RoleService
    {
        private readonly RoleRepository _repo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string CREATE_PERMISSION = "ROLE_CREATE";
        public const string UPDATE_PERMISSION = "ROLE_UPDATE";
        public const string DELETE_PERMISSION = "ROLE_DELETE";
        public const string VIEW_PERMISSION   = "ROLE_VIEW";

        public RoleService(CurrentUser currentUser)
        {
            _repo = new RoleRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(Role role, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(role.Name))
                result.Add("Role name is required.");

            if (!string.IsNullOrWhiteSpace(role.Name))
            {
                int? excludedId = isUpdate ? role.RoleID : (int?)null;
                if (_repo.IsNameExist(role.Name, excludedId))
                    result.Add("A role with this name already exists.");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(Role role)
        {
            if (!_currentUser.HasPermission(CREATE_PERMISSION))
                return Result<int>.Failure("Access denied.");

            var validation = Validate(role, false);
            if (!validation.IsSuccess)
                return Result<int>.Failure(string.Join(" ", validation.Errors));

            int newId = _repo.Create(role);
            if (newId <= 0)
                return Result<int>.Failure("Insert failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "Roles",
                RecordID = newId,
                NewValues = $"Name={role.Name}, Description={role.Description}",
                MachineName = Environment.MachineName
            });

            return Result<int>.Success(newId);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<bool> Update(Role role)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = Validate(role, true);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            bool updated = _repo.Update(role);
            if (!updated)
                return Result<bool>.Failure("Update failed (maybe the record does not exist).");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "UPDATE",
                TableName = "Roles",
                RecordID = role.RoleID,
                NewValues = $"Name={role.Name}, Description={role.Description}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int roleId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var existing = _repo.GetByID(roleId);
            if (existing == null)
                return Result<bool>.Failure("Role not found.");

            bool deleted = _repo.Delete(roleId);
            if (!deleted)
                return Result<bool>.Failure("Delete failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "Roles",
                RecordID = roleId,
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<Role> GetByID(int roleId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<Role>.Failure("Access denied.");

            var role = _repo.GetByID(roleId);
            if (role == null)
                return Result<Role>.Failure("Role not found.");

            return Result<Role>.Success(role);
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<Role>> GetAll()
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<Role>>.Failure("Access denied.");

            var roles = _repo.GetAll();
            return Result<List<Role>>.Success(roles);
        }

        // =========================
        // GET BY NAME
        // =========================
        public Result<Role> GetByName(string name)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<Role>.Failure("Access denied.");

            var role = _repo.GetByName(name);
            if (role == null)
                return Result<Role>.Failure("Role not found.");

            return Result<Role>.Success(role);
        }
    }
}