using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class RolePermissionRepository : BaseRepository
    {
        // Add a permission to a role
        public bool AddPermissionToRole(int roleId, int permissionId)
        {
            int rows = ExecuteStoredProcedure("sp_RolePermissions_Create",
                new SqlParameter("@RoleID", roleId),
                new SqlParameter("@PermissionID", permissionId));
            return rows > 0;
        }

        // Remove a permission from a role
        public bool RemovePermissionFromRole(int roleId, int permissionId)
        {
            int rows = ExecuteStoredProcedure("sp_RolePermissions_Delete",
                new SqlParameter("@RoleID", roleId),
                new SqlParameter("@PermissionID", permissionId));
            return rows > 0;
        }

        // Get all permissions for a role
        public List<Permission> GetPermissionsForRole(int roleId)
        {
            return ExecuteStoredProcedure("sp_RolePermissions_GetByRoleID",
                reader => new Permission
                {
                    PermissionID = Convert.ToInt32(reader["PermissionID"]),
                    Name         = reader["Name"].ToString(),
                    Description  = reader["Description"] == DBNull.Value ? null : reader["Description"].ToString(),
                    CreatedAt    = Convert.ToDateTime(reader["CreatedAt"])
                },
                new SqlParameter("@RoleID", roleId));
        }

        // Get all roles that have a specific permission
        public List<Role> GetRolesWithPermission(int permissionId)
        {
            return ExecuteStoredProcedure("sp_RolePermissions_GetByPermissionID",
                reader => new Role
                {
                    RoleID      = Convert.ToInt32(reader["RoleID"]),
                    Name        = reader["Name"].ToString(),
                    Description = reader["Description"] == DBNull.Value ? null : reader["Description"].ToString(),
                    CreatedAt   = Convert.ToDateTime(reader["CreatedAt"])
                },
                new SqlParameter("@PermissionID", permissionId));
        }

        // Check if a permission is already assigned to a role
        public bool LinkExists(int roleId, int permissionId)
        {
            var result = ExecuteStoredProcedure<dynamic>("sp_RolePermissions_IsLinkExist",
                r => new { IsExist = Convert.ToBoolean(r["IsExist"]) },
                new SqlParameter("@RoleID", roleId),
                new SqlParameter("@PermissionID", permissionId));
            return result.Count > 0 && result[0].IsExist;
        }
    }
}