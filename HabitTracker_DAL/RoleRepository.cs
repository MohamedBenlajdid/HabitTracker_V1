using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class RoleRepository : BaseRepository
    {
        private static Role Map(SqlDataReader reader) => new Role
        {
            RoleID      = Convert.ToInt32(reader["RoleID"]),
            Name        = reader["Name"].ToString(),
            Description = reader["Description"] == DBNull.Value ? null : reader["Description"].ToString(),
            CreatedAt   = Convert.ToDateTime(reader["CreatedAt"])
        };

        public int Create(Role role)
        {
            var outParam = new SqlParameter("@NewRoleID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            ExecuteStoredProcedure("sp_Roles_Create",
                new SqlParameter("@Name", role.Name),
                new SqlParameter("@Description", (object)role.Description ?? DBNull.Value),
                outParam);

            return (int)outParam.Value;
        }

        public bool Update(Role role)
        {
            int rows = ExecuteStoredProcedure("sp_Roles_Update",
                new SqlParameter("@RoleID", role.RoleID),
                new SqlParameter("@Name", role.Name),
                new SqlParameter("@Description", (object)role.Description ?? DBNull.Value));
            return rows > 0;
        }

        public bool Delete(int roleId)
        {
            int rows = ExecuteStoredProcedure("sp_Roles_Delete",
                new SqlParameter("@RoleID", roleId));
            return rows > 0;
        }

        public Role GetByID(int roleId)
        {
            var list = ExecuteStoredProcedure("sp_Roles_GetByID",
                Map,
                new SqlParameter("@RoleID", roleId));
            return list.Count > 0 ? list[0] : null;
        }

        public Role GetByName(string name)
        {
            var list = ExecuteStoredProcedure("sp_Roles_GetByName",
                Map,
                new SqlParameter("@Name", name));
            return list.Count > 0 ? list[0] : null;
        }

        public bool IsNameExist(string name, int? exceptRoleID = null)
        {
            var result = ExecuteStoredProcedure<dynamic>("sp_Roles_IsNameExist",
                r => new { IsExist = Convert.ToBoolean(r["IsExist"]) },
                new SqlParameter("@Name", name),
                new SqlParameter("@ExceptedRoleID", (object)exceptRoleID ?? DBNull.Value));
            return result.Count > 0 && result[0].IsExist;
        }

        public List<Role> GetAll()
        {
            return ExecuteStoredProcedure("sp_Roles_GetAll", Map);
        }

        public List<Role> GetAllPagination(int pageNumber = 1)
        {
            return ExecuteStoredProcedure("sp_Roles_GetAllPagination",
                Map,
                new SqlParameter("@PageNumber", pageNumber));
        }
    }
}