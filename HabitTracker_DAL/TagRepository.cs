using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class TagRepository : BaseRepository
    {
        private static Tag Map(SqlDataReader reader) => new Tag
        {
            TagID     = Convert.ToInt32(reader["TagID"]),
            Name      = reader["Name"].ToString(),
            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
        };

        public int Create(Tag tag)
        {
            var outParam = new SqlParameter("@TagID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            ExecuteStoredProcedure("sp_Tags_Create",
                new SqlParameter("@Name", tag.Name),
                outParam);

            return (int)outParam.Value;
        }

        public bool Update(Tag tag)
        {
            int rows = ExecuteStoredProcedure("sp_Tags_Update",
                new SqlParameter("@TagID", tag.TagID),
                new SqlParameter("@Name", tag.Name));
            return rows > 0;
        }

        public bool Delete(int tagId)
        {
            int rows = ExecuteStoredProcedure("sp_Tags_Delete",
                new SqlParameter("@TagID", tagId));
            return rows > 0;
        }

        public Tag GetByID(int tagId)
        {
            var list = ExecuteStoredProcedure("sp_Tags_GetByID",
                Map,
                new SqlParameter("@TagID", tagId));
            return list.Count > 0 ? list[0] : null;
        }

        public Tag GetByName(string name)
        {
            var list = ExecuteStoredProcedure("sp_Tags_GetByName",
                Map,
                new SqlParameter("@Name", name));
            return list.Count > 0 ? list[0] : null;
        }

        public bool IsNameExist(string name, int? exceptTagID = null)
        {
            var result = ExecuteStoredProcedure<dynamic>("sp_Tags_IsNameExist",
                r => new { IsExist = Convert.ToBoolean(r["IsExist"]) },
                new SqlParameter("@Name", name),
                new SqlParameter("@ExceptedTagID", (object)exceptTagID ?? DBNull.Value));
            return result.Count > 0 && result[0].IsExist;
        }

        public List<Tag> GetAll()
        {
            return ExecuteStoredProcedure("sp_Tags_GetAll", Map);
        }

        public List<Tag> GetAllPagination(int pageNumber = 1)
        {
            return ExecuteStoredProcedure("sp_Tags_GetAllPagination",
                Map,
                new SqlParameter("@PageNumber", pageNumber));
        }
    }
}