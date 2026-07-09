using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class RolePermissionService
    {
        private readonly RolePermissionRepository _repo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string ASSIGN_PERMISSION   = "ROLEPERMISSION_ASSIGN";
        public const string REVOKE_PERMISSION   = "ROLEPERMISSION_REVOKE";
        public const string VIEW_PERMISSION     = "ROLEPERMISSION_VIEW";

        public RolePermissionService(CurrentUser currentUser)
        {
            _repo = new RolePermissionRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(int roleId, int permissionId)
        {
            var result = new ValidationResult();

            if (roleId <= 0)
                result.Add("Role is required.");

            if (permissionId <= 0)
                result.Add("Permission is required.");

            return result;
        }

        // =========================
        // ASSIGN PERMISSION TO ROLE
        // =========================
        public Result<bool> AssignPermission(int roleId, int permissionId)
        {
            if (!_currentUser.HasPermission(ASSIGN_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = Validate(roleId, permissionId);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            if (_repo.LinkExists(roleId, permissionId))
                return Result<bool>.Failure("Role already has this permission.");

            bool added = _repo.AddPermissionToRole(roleId, permissionId);
            if (!added)
                return Result<bool>.Failure("Failed to assign permission.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "RolePermissions",
                RecordID = null,
                NewValues = $"RoleID={roleId}, PermissionID={permissionId}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // REVOKE PERMISSION FROM ROLE
        // =========================
        public Result<bool> RevokePermission(int roleId, int permissionId)
        {
            if (!_currentUser.HasPermission(REVOKE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = Validate(roleId, permissionId);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            if (!_repo.LinkExists(roleId, permissionId))
                return Result<bool>.Failure("Role does not have this permission.");

            bool removed = _repo.RemovePermissionFromRole(roleId, permissionId);
            if (!removed)
                return Result<bool>.Failure("Failed to revoke permission.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "RolePermissions",
                RecordID = null,
                OldValues = $"RoleID={roleId}, PermissionID={permissionId}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET PERMISSIONS FOR ROLE
        // =========================
        public Result<List<Permission>> GetPermissionsForRole(int roleId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<Permission>>.Failure("Access denied.");

            var permissions = _repo.GetPermissionsForRole(roleId);
            return Result<List<Permission>>.Success(permissions);
        }

        // =========================
        // GET ROLES WITH PERMISSION
        // =========================
        public Result<List<Role>> GetRolesWithPermission(int permissionId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<Role>>.Failure("Access denied.");

            var roles = _repo.GetRolesWithPermission(permissionId);
            return Result<List<Role>>.Success(roles);
        }
    }
}