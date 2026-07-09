using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class HabitCategoryRepository : BaseRepository
    {
        private static HabitCategory Map(SqlDataReader reader) => new HabitCategory
        {
            CategoryID = Convert.ToInt32(reader["CategoryID"]),
            Name       = reader["Name"].ToString(),
            Icon       = reader["Icon"] == DBNull.Value ? null : reader["Icon"].ToString(),
            Color      = reader["Color"] == DBNull.Value ? null : reader["Color"].ToString(),
            CreatedAt  = Convert.ToDateTime(reader["CreatedAt"])
        };

        public int Create(HabitCategory cat)
        {
            var outParam = new SqlParameter("@NewCategoryID", SqlDbType.Int) { Direction = ParameterDirection.Output };
            ExecuteStoredProcedure("sp_HabitCategories_Create",
                new SqlParameter("@Name", cat.Name),
                new SqlParameter("@Icon", (object)cat.Icon ?? DBNull.Value),
                new SqlParameter("@Color", (object)cat.Color ?? DBNull.Value),
                outParam);
            return (int)outParam.Value;
        }

        public bool Update(HabitCategory cat)
        {
            int rows = ExecuteStoredProcedure("sp_HabitCategories_Update",
                new SqlParameter("@CategoryID", cat.CategoryID),
                new SqlParameter("@Name", cat.Name),
                new SqlParameter("@Icon", (object)cat.Icon ?? DBNull.Value),
                new SqlParameter("@Color", (object)cat.Color ?? DBNull.Value));
            return rows > 0;
        }

        public bool Delete(int id)
        {
            int rows = ExecuteStoredProcedure("sp_HabitCategories_Delete",
                new SqlParameter("@CategoryID", id));
            return rows > 0;
        }

        public HabitCategory GetByID(int id) =>
            ExecuteStoredProcedure("sp_HabitCategories_GetByID", Map, new SqlParameter("@CategoryID", id)).FirstOrDefault();

        public HabitCategory GetByName(string name) =>
            ExecuteStoredProcedure("sp_HabitCategories_GetByName", Map, new SqlParameter("@Name", name)).FirstOrDefault();

        public bool IsNameExist(string name, int? exceptId = null)
        {
            var res = ExecuteStoredProcedure<dynamic>("sp_HabitCategories_IsNameExist",
                r => new { IsExist = Convert.ToBoolean(r["IsExist"]) },
                new SqlParameter("@Name", name),
                new SqlParameter("@ExceptedCategoryID", (object)exceptId ?? DBNull.Value));
            return res.Count > 0 && res[0].IsExist;
        }

        public List<HabitCategory> GetAll() =>
            ExecuteStoredProcedure("sp_HabitCategories_GetAll", Map);

        public List<HabitCategory> GetAllPagination(int page = 1) =>
            ExecuteStoredProcedure("sp_HabitCategories_GetAllPagination", Map, new SqlParameter("@PageNumber", page));
    }
}