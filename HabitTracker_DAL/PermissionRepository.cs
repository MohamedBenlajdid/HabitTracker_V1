using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class PermissionRepository : BaseRepository
    {
        private static Permission Map(SqlDataReader reader) => new Permission
        {
            PermissionID = Convert.ToInt32(reader["PermissionID"]),
            Name         = reader["Name"].ToString(),
            Description  = reader["Description"] == DBNull.Value ? null : reader["Description"].ToString(),
            CreatedAt    = Convert.ToDateTime(reader["CreatedAt"])
        };

        public int Create(Permission permission)
        {
            var outParam = new SqlParameter("@NewPermissionID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            ExecuteStoredProcedure("sp_Permissions_Create",
                new SqlParameter("@Name", permission.Name),
                new SqlParameter("@Description", (object)permission.Description ?? DBNull.Value),
                outParam);

            return (int)outParam.Value;
        }

        public bool Update(Permission permission)
        {
            int rows = ExecuteStoredProcedure("sp_Permissions_Update",
                new SqlParameter("@PermissionID", permission.PermissionID),
                new SqlParameter("@Name", permission.Name),
                new SqlParameter("@Description", (object)permission.Description ?? DBNull.Value));
            return rows > 0;
        }

        public bool Delete(int permissionId)
        {
            int rows = ExecuteStoredProcedure("sp_Permissions_Delete",
                new SqlParameter("@PermissionID", permissionId));
            return rows > 0;
        }

        public Permission GetByID(int permissionId)
        {
            var list = ExecuteStoredProcedure("sp_Permissions_GetByID",
                Map,
                new SqlParameter("@PermissionID", permissionId));
            return list.Count > 0 ? list[0] : null;
        }

        public Permission GetByName(string name)
        {
            var list = ExecuteStoredProcedure("sp_Permissions_GetByName",
                Map,
                new SqlParameter("@Name", name));
            return list.Count > 0 ? list[0] : null;
        }

        public bool IsNameExist(string name, int? exceptPermissionID = null)
        {
            var result = ExecuteStoredProcedure<dynamic>("sp_Permissions_IsNameExist",
                r => new { IsExist = Convert.ToBoolean(r["IsExist"]) },
                new SqlParameter("@Name", name),
                new SqlParameter("@ExceptedPermissionID", (object)exceptPermissionID ?? DBNull.Value));
            return result.Count > 0 && result[0].IsExist;
        }

        public List<Permission> GetAll()
        {
            return ExecuteStoredProcedure("sp_Permissions_GetAll", Map);
        }

        public List<Permission> GetAllPagination(int pageNumber = 1)
        {
            return ExecuteStoredProcedure("sp_Permissions_GetAllPagination",
                Map,
                new SqlParameter("@PageNumber", pageNumber));
        }
    }
}