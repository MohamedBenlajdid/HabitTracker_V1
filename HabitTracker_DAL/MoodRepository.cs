using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class MoodRepository : BaseRepository
    {
        // Mapper
        private static Mood MapMood(SqlDataReader reader) => new Mood
        {
            MoodID    = Convert.ToInt32(reader["MoodID"]),
            Name      = reader["Name"].ToString(),
            Emoji     = reader["Emoji"] == DBNull.Value ? null : reader["Emoji"].ToString(),
            Color     = reader["Color"] == DBNull.Value ? null : reader["Color"].ToString(),
            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
        };

        // Create
        public int Create(Mood mood)
        {
            var outParam = new SqlParameter("@MoodID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            ExecuteStoredProcedure("sp_Moods_Create",
                new SqlParameter("@Name", mood.Name),
                new SqlParameter("@Emoji", (object)mood.Emoji ?? DBNull.Value),
                new SqlParameter("@Color", (object)mood.Color ?? DBNull.Value),
                outParam);

            return (int)outParam.Value;
        }

        // Update
        public bool Update(Mood mood)
        {
            int rows = ExecuteStoredProcedure("sp_Moods_Update",
                new SqlParameter("@MoodID", mood.MoodID),
                new SqlParameter("@Name", mood.Name),
                new SqlParameter("@Emoji", (object)mood.Emoji ?? DBNull.Value),
                new SqlParameter("@Color", (object)mood.Color ?? DBNull.Value));
            return rows > 0;
        }

        // Delete
        public bool Delete(int moodId)
        {
            int rows = ExecuteStoredProcedure("sp_Moods_Delete",
                new SqlParameter("@MoodID", moodId));
            return rows > 0;
        }

        // Get by ID
        public Mood GetByID(int moodId)
        {
            var list = ExecuteStoredProcedure("sp_Moods_GetByID",
                MapMood,
                new SqlParameter("@MoodID", moodId));
            return list.Count > 0 ? list[0] : null;
        }

        // Get by Name
        public Mood GetByName(string name)
        {
            var list = ExecuteStoredProcedure("sp_Moods_GetByName",
                MapMood,
                new SqlParameter("@Name", name));
            return list.Count > 0 ? list[0] : null;
        }

        // Check if name exists
        public bool IsNameExist(string name, int? exceptMoodID = null)
        {
            var result = ExecuteStoredProcedure<dynamic>("sp_Moods_IsNameExist",
                r => new { IsExist = Convert.ToBoolean(r["IsExist"]) },
                new SqlParameter("@Name", name),
                new SqlParameter("@ExceptedMoodID", (object)exceptMoodID ?? DBNull.Value));
            return result.Count > 0 && result[0].IsExist;
        }

        // Get all
        public List<Mood> GetAll()
        {
            return ExecuteStoredProcedure("sp_Moods_GetAll", MapMood);
        }

        // Get paginated
        public List<Mood> GetAllPagination(int pageNumber = 1)
        {
            return ExecuteStoredProcedure("sp_Moods_GetAllPagination",
                MapMood,
                new SqlParameter("@PageNumber", pageNumber));
        }
    }
}