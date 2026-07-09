using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class UserRoleRepository : BaseRepository
    {
        // Assign a role to a user
        public bool AddRoleToUser(int userId, int roleId)
        {
            int rows = ExecuteStoredProcedure("sp_UserRoles_Create",
                new SqlParameter("@UserID", userId),
                new SqlParameter("@RoleID", roleId));
            return rows > 0;
        }

        // Remove a role from a user
        public bool RemoveRoleFromUser(int userId, int roleId)
        {
            int rows = ExecuteStoredProcedure("sp_UserRoles_Delete",
                new SqlParameter("@UserID", userId),
                new SqlParameter("@RoleID", roleId));
            return rows > 0;
        }

        // Get all roles for a specific user
        public List<Role> GetRolesForUser(int userId)
        {
            return ExecuteStoredProcedure("sp_UserRoles_GetByUserID",
                reader => new Role
                {
                    RoleID      = Convert.ToInt32(reader["RoleID"]),
                    Name        = reader["Name"].ToString(),
                    Description = reader["Description"] == DBNull.Value ? null : reader["Description"].ToString(),
                    CreatedAt   = Convert.ToDateTime(reader["CreatedAt"])
                },
                new SqlParameter("@UserID", userId));
        }

        // Get all users who have a specific role
        public List<User> GetUsersInRole(int roleId)
        {
            return ExecuteStoredProcedure("sp_UserRoles_GetByRoleID",
                reader => new User
                {
                    UserID    = Convert.ToInt32(reader["UserID"]),
                    FirstName = reader["FirstName"].ToString(),
                    LastName  = reader["LastName"].ToString(),
                    Email     = reader["Email"].ToString(),
                    IsActive  = Convert.ToBoolean(reader["IsActive"])
                },
                new SqlParameter("@RoleID", roleId));
        }

        // Check if a link already exists
        public bool LinkExists(int userId, int roleId)
        {
            var result = ExecuteStoredProcedure<dynamic>("sp_UserRoles_IsLinkExist",
                r => new { IsExist = Convert.ToBoolean(r["IsExist"]) },
                new SqlParameter("@UserID", userId),
                new SqlParameter("@RoleID", roleId));
            return result.Count > 0 && result[0].IsExist;
        }
    }
}