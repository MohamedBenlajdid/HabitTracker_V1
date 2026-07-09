using HabitTracker.Models;               // User, Permission models
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class UserRepository : BaseRepository
    {
        // Reusable mapper (with RoleIDs)
        private static User MapUser(SqlDataReader reader)
        {
            return new User
            {
                UserID       = Convert.ToInt32(reader["UserID"]),
                FirstName    = reader["FirstName"].ToString(),
                LastName     = reader["LastName"].ToString(),
                Email        = reader["Email"].ToString(),
                //PasswordHash = reader["PasswordHash"].ToString(),
                IsActive     = Convert.ToBoolean(reader["IsActive"]),
                LastLogin    = reader["LastLogin"] == DBNull.Value ? null : Convert.ToDateTime(reader["LastLogin"]),
                //CreatedAt    = Convert.ToDateTime(reader["CreatedAt"]),
                //UpdatedAt    = reader["UpdatedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["UpdatedAt"]),
                RoleIDs      = reader["RoleIDs"] == DBNull.Value ? null : reader["RoleIDs"].ToString()
            };
        }

        // Get by ID
        public User GetByID(int userId)
        {
            var list = ExecuteStoredProcedure("sp_Users_GetByID",
                MapUser,
                new SqlParameter("@UserID", userId));
            return list.Count > 0 ? list[0] : null;
        }

        // Get by email
        public User GetByEmail(string email)
        {
            var list = ExecuteStoredProcedure("sp_Users_GetByEmail",
                MapUser,
                new SqlParameter("@Email", email));
            return list.Count > 0 ? list[0] : null;
        }

        // Create a new user – now with optional default role assignment
        public int Create(User user, int defaultRoleID = 1)
{
    var outParam = new SqlParameter("@NewUserID", SqlDbType.Int)
    {
        Direction = ParameterDirection.Output
    };

    try
    {
        ExecuteStoredProcedure("sp_Users_Create",
            new SqlParameter("@FirstName", user.FirstName),
            new SqlParameter("@LastName", user.LastName),
            new SqlParameter("@Email", user.Email),
            new SqlParameter("@PasswordHash", user.PasswordHash),
            new SqlParameter("@IsActive", user.IsActive),
            new SqlParameter("@LastLogin", (object?)user.LastLogin ?? DBNull.Value),
            new SqlParameter("@DefaultRoleID", defaultRoleID),
            outParam
        );

        return (int)outParam.Value;
    }
    catch (SqlException ex)
    {
        // Here you have the error number and the error message from SQL Server
        int errorNumber = ex.Number;
        string errorMessage = ex.Message;

        // You can log it, or throw a custom exception with a clean message
        throw new Exception($"SQL Error {errorNumber}: {errorMessage}", ex);
    }
}

        // Update existing user (no role changes here)
        public bool Update(User user)
        {
            int rows = ExecuteStoredProcedure("sp_Users_Update",
                new SqlParameter("@UserID", user.UserID),
                new SqlParameter("@FirstName", user.FirstName),
                new SqlParameter("@LastName", user.LastName),
                new SqlParameter("@Email", user.Email),
                new SqlParameter("@PasswordHash", user.PasswordHash),
                new SqlParameter("@IsActive", user.IsActive)
            );
            return rows > 0;
        }

        // Delete a user
        public bool Delete(int userId)
        {
            int rows = ExecuteStoredProcedure("sp_Users_Delete",
                new SqlParameter("@UserID", userId));
            return rows > 0;
        }

        // Get effective permissions for a user (from second result set)
        public List<Permission> GetEffectivePermissions(int userId)
        {
            var permissions = new List<Permission>();
            using var conn = GetConnection();
            using var cmd = new SqlCommand("sp_Users_GetRolesAndPermissions", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userId);

            using var reader = cmd.ExecuteReader();

            // Skip first result set (roles)
            reader.NextResult();

            // Read second result set (permissions)
            while (reader.Read())
            {
                permissions.Add(new Permission
                {
                    PermissionID = Convert.ToInt32(reader["PermissionID"]),
                    Name         = reader["PermissionName"].ToString(),
                    Description  = reader["PermissionDescription"] == DBNull.Value ? null : reader["PermissionDescription"].ToString()
                });
            }
            return permissions;
        }

        // Add this method to your UserRepository class

         // Add this method to your UserRepository class

public List<User> GetAll()
{
    return ExecuteStoredProcedure("sp_Users_GetAll", MapUser);
}

public List<User> GetAllPagination(int pageNumber = 1)
{
    return ExecuteStoredProcedure("sp_Users_GetAllPagination",
        MapUser,
        new SqlParameter("@PageNumber", pageNumber));
}

        public bool IsEmailExist(string email, int? exceptUserID = null)
        {
            var result = ExecuteStoredProcedure<dynamic>(
                "sp_Users_IsEmailExist",
                reader => new { IsExist = Convert.ToBoolean(reader["IsExist"]) },
                new SqlParameter("@Email", email),
                new SqlParameter("@ExceptedUserID", (object)exceptUserID ?? DBNull.Value)
            );
            return result.Count > 0 && result[0].IsExist;
        }

        // Authenticate (login) – now also fills RoleIDs
        public User Authenticate(string email, string passwordHash)
        {
            var list = ExecuteStoredProcedure("sp_Users_Authenticate",
                MapUser,
                new SqlParameter("@Email", email),
                new SqlParameter("@PasswordHash", passwordHash));
            return list.Count > 0 ? list[0] : null;
        }
    }
}