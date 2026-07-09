using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class ErrorLogRepository : BaseRepository
    {
        private static ErrorLog Map(SqlDataReader reader) => new ErrorLog
        {
            ErrorLogID    = Convert.ToInt64(reader["ErrorLogID"]),
            UserID        = reader["UserID"] == DBNull.Value ? null : Convert.ToInt32(reader["UserID"]),
            ExceptionType = reader["ExceptionType"] == DBNull.Value ? null : reader["ExceptionType"].ToString(),
            Message       = reader["Message"].ToString(),
            StackTrace    = reader["StackTrace"] == DBNull.Value ? null : reader["StackTrace"].ToString(),
            Source        = reader["Source"] == DBNull.Value ? null : reader["Source"].ToString(),
            CreatedAt     = Convert.ToDateTime(reader["CreatedAt"])
        };

        public long Create(ErrorLog log)
        {
            var outParam = new SqlParameter("@NewErrorLogID", SqlDbType.BigInt)
            {
                Direction = ParameterDirection.Output
            };

            ExecuteStoredProcedure("sp_ErrorLogs_Create",
                new SqlParameter("@UserID", (object)log.UserID ?? DBNull.Value),
                new SqlParameter("@ExceptionType", (object)log.ExceptionType ?? DBNull.Value),
                new SqlParameter("@Message", log.Message),
                new SqlParameter("@StackTrace", (object)log.StackTrace ?? DBNull.Value),
                new SqlParameter("@Source", (object)log.Source ?? DBNull.Value),
                outParam);

            return (long)outParam.Value;
        }

        public bool Update(ErrorLog log)
        {
            int rows = ExecuteStoredProcedure("sp_ErrorLogs_Update",
                new SqlParameter("@ErrorLogID", log.ErrorLogID),
                new SqlParameter("@UserID", (object)log.UserID ?? DBNull.Value),
                new SqlParameter("@ExceptionType", (object)log.ExceptionType ?? DBNull.Value),
                new SqlParameter("@Message", log.Message),
                new SqlParameter("@StackTrace", (object)log.StackTrace ?? DBNull.Value),
                new SqlParameter("@Source", (object)log.Source ?? DBNull.Value));
            return rows > 0;
        }

        public bool Delete(long errorLogId)
        {
            int rows = ExecuteStoredProcedure("sp_ErrorLogs_Delete",
                new SqlParameter("@ErrorLogID", errorLogId));
            return rows > 0;
        }

        public ErrorLog GetByID(long errorLogId)
        {
            var list = ExecuteStoredProcedure("sp_ErrorLogs_GetByID",
                Map,
                new SqlParameter("@ErrorLogID", errorLogId));
            return list.Count > 0 ? list[0] : null;
        }

        public List<ErrorLog> GetByUserID(int userId)
        {
            return ExecuteStoredProcedure("sp_ErrorLogs_GetByUserID",
                Map,
                new SqlParameter("@UserID", userId));
        }

        public List<ErrorLog> GetAll()
        {
            return ExecuteStoredProcedure("sp_ErrorLogs_GetAll", Map);
        }

        public List<ErrorLog> GetAllPagination(int pageNumber = 1)
        {
            return ExecuteStoredProcedure("sp_ErrorLogs_GetAllPagination",
                Map,
                new SqlParameter("@PageNumber", pageNumber));
        }
    }
}