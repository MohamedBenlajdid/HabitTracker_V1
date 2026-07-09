using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class UserRoleService
    {
        private readonly UserRoleRepository _repo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string ASSIGN_PERMISSION   = "USERROLE_ASSIGN";
        public const string REVOKE_PERMISSION   = "USERROLE_REVOKE";
        public const string VIEW_PERMISSION     = "USERROLE_VIEW";

        public UserRoleService(CurrentUser currentUser)
        {
            _repo = new UserRoleRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(int userId, int roleId)
        {
            var result = new ValidationResult();

            if (userId <= 0)
                result.Add("User is required.");

            if (roleId <= 0)
                result.Add("Role is required.");

            return result;
        }

        // =========================
        // ASSIGN ROLE TO USER
        // =========================
        public Result<bool> AssignRole(int userId, int roleId)
        {
            if (!_currentUser.HasPermission(ASSIGN_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = Validate(userId, roleId);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            if (_repo.LinkExists(userId, roleId))
                return Result<bool>.Failure("User already has this role.");

            bool added = _repo.AddRoleToUser(userId, roleId);
            if (!added)
                return Result<bool>.Failure("Failed to assign role.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "UserRoles",
                RecordID = null,
                NewValues = $"UserID={userId}, RoleID={roleId}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // REVOKE ROLE FROM USER
        // =========================
        public Result<bool> RevokeRole(int userId, int roleId)
        {
            if (!_currentUser.HasPermission(REVOKE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = Validate(userId, roleId);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            if (!_repo.LinkExists(userId, roleId))
                return Result<bool>.Failure("User does not have this role.");

            bool removed = _repo.RemoveRoleFromUser(userId, roleId);
            if (!removed)
                return Result<bool>.Failure("Failed to revoke role.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "UserRoles",
                RecordID = null,
                OldValues = $"UserID={userId}, RoleID={roleId}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET ROLES FOR USER
        // =========================
        public Result<List<Role>> GetRolesForUser(int userId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<Role>>.Failure("Access denied.");

            var roles = _repo.GetRolesForUser(userId);
            return Result<List<Role>>.Success(roles);
        }

        // =========================
        // GET USERS IN ROLE
        // =========================
        public Result<List<User>> GetUsersInRole(int roleId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<User>>.Failure("Access denied.");

            var users = _repo.GetUsersInRole(roleId);
            return Result<List<User>>.Success(users);
        }
    }
}