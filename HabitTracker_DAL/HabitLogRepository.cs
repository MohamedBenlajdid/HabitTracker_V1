using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class HabitLogRepository : BaseRepository
    {
        // Mapper
        private static HabitLog MapHabitLog(SqlDataReader reader) => new HabitLog
        {
            HabitLogID  = Convert.ToInt32(reader["HabitLogID"]),
            HabitID     = Convert.ToInt32(reader["HabitID"]),
            LogDate     = Convert.ToDateTime(reader["LogDate"]),
            Completed   = Convert.ToBoolean(reader["Completed"]),
            CompletedAt = reader["CompletedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["CompletedAt"]),
            Notes       = reader["Notes"] == DBNull.Value ? null : reader["Notes"].ToString(),
            CreatedAt   = Convert.ToDateTime(reader["CreatedAt"]),
            HabitName = reader["HabitName"] == DBNull.Value ? null : reader["HabitName"].ToString()
        };

        // Create
        public int Create(HabitLog log)
        {
            var outParam = new SqlParameter("@NewHabitLogID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            ExecuteStoredProcedure("sp_HabitLogs_Create",
                new SqlParameter("@HabitID", log.HabitID),
                new SqlParameter("@LogDate", log.LogDate),
                new SqlParameter("@Completed", log.Completed),
                new SqlParameter("@CompletedAt", (object)log.CompletedAt ?? DBNull.Value),
                new SqlParameter("@Notes", (object)log.Notes ?? DBNull.Value),
                outParam);

            return (int)outParam.Value;
        }

        // Update
        public bool Update(HabitLog log)
        {
            object rows = ExecuteScalar("sp_HabitLogs_Update",
            CommandType.StoredProcedure,
                new SqlParameter("@HabitLogID", log.HabitLogID),
                new SqlParameter("@LogDate", log.LogDate),
                new SqlParameter("@Completed", log.Completed),
                new SqlParameter("@CompletedAt", (object)log.CompletedAt ?? DBNull.Value),
                new SqlParameter("@Notes", (object)log.Notes ?? DBNull.Value));
            return Convert.ToInt32(rows) > 0;
        }

        // Delete
        public bool Delete(int habitLogId)
        {
            int rows = ExecuteStoredProcedure("sp_HabitLogs_Delete",
                new SqlParameter("@HabitLogID", habitLogId));
            return rows > 0;
        }

        // Get by ID
        public HabitLog GetByID(int habitLogId)
        {
            var list = ExecuteStoredProcedure("sp_HabitLogs_GetByID",
                MapHabitLog,
                new SqlParameter("@HabitLogID", habitLogId));
            return list.Count > 0 ? list[0] : null;
        }

        // Get by HabitID
        public List<HabitLog> GetByHabitID(int habitId)
        {
            return ExecuteStoredProcedure("sp_HabitLogs_GetByHabitID",
                MapHabitLog,
                new SqlParameter("@HabitID", habitId));
        }

        // Get by date range
        public List<HabitLog> GetByDateRange(int habitId, DateTime fromDate, DateTime toDate)
        {
            return ExecuteStoredProcedure("sp_HabitLogs_GetByDateRange",
                MapHabitLog,
                new SqlParameter("@HabitID", habitId),
                new SqlParameter("@FromDate", fromDate),
                new SqlParameter("@ToDate", toDate));
        }

        // Get by UserID and Date
public List<HabitLog> GetByUserAndDate(int userId, DateTime logDate)
{
    return ExecuteStoredProcedure("sp_HabitLogs_GetByUserAndDate",
        MapHabitLog,
        new SqlParameter("@UserID", userId),
        new SqlParameter("@LogDate", logDate));
}

        // Get all
        public List<HabitLog> GetAll()
        {
            return ExecuteStoredProcedure("sp_HabitLogs_GetAll", MapHabitLog);
        }

        // Get paginated
        public List<HabitLog> GetAllPagination(int pageNumber = 1)
        {
            return ExecuteStoredProcedure("sp_HabitLogs_GetAllPagination",
                MapHabitLog,
                new SqlParameter("@PageNumber", pageNumber));
        }
    }
}