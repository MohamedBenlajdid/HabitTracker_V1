using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class AuditLogRepository : BaseRepository
    {
        private static AuditLog Map(SqlDataReader reader) => new AuditLog
        {
            AuditLogID  = Convert.ToInt64(reader["AuditLogID"]),
            UserID      = reader["UserID"] == DBNull.Value ? null : Convert.ToInt32(reader["UserID"]),
            Action      = reader["Action"].ToString(),
            TableName   = reader["TableName"].ToString(),
            RecordID    = reader["RecordID"] == DBNull.Value ? null : Convert.ToInt32(reader["RecordID"]),
            OldValues   = reader["OldValues"] == DBNull.Value ? null : reader["OldValues"].ToString(),
            NewValues   = reader["NewValues"] == DBNull.Value ? null : reader["NewValues"].ToString(),
            MachineName = reader["MachineName"] == DBNull.Value ? null : reader["MachineName"].ToString(),
            IPAddress   = reader["IPAddress"] == DBNull.Value ? null : reader["IPAddress"].ToString(),
            CreatedAt   = Convert.ToDateTime(reader["CreatedAt"])
        };

        public long Create(AuditLog log)
        {
            var outParam = new SqlParameter("@NewAuditLogID", SqlDbType.BigInt)
            {
                Direction = ParameterDirection.Output
            };

            ExecuteStoredProcedure("sp_AuditLogs_Create",
                new SqlParameter("@UserID", (object)log.UserID ?? DBNull.Value),
                new SqlParameter("@Action", log.Action),
                new SqlParameter("@TableName", log.TableName),
                new SqlParameter("@RecordID", (object)log.RecordID ?? DBNull.Value),
                new SqlParameter("@OldValues", (object)log.OldValues ?? DBNull.Value),
                new SqlParameter("@NewValues", (object)log.NewValues ?? DBNull.Value),
                new SqlParameter("@MachineName", (object)log.MachineName ?? DBNull.Value),
                new SqlParameter("@IPAddress", (object)log.IPAddress ?? DBNull.Value),
                outParam);

            return (long)outParam.Value;
        }

        public bool Update(AuditLog log)
        {
            int rows = ExecuteStoredProcedure("sp_AuditLogs_Update",
                new SqlParameter("@AuditLogID", log.AuditLogID),
                new SqlParameter("@UserID", (object)log.UserID ?? DBNull.Value),
                new SqlParameter("@Action", log.Action),
                new SqlParameter("@TableName", log.TableName),
                new SqlParameter("@RecordID", (object)log.RecordID ?? DBNull.Value),
                new SqlParameter("@OldValues", (object)log.OldValues ?? DBNull.Value),
                new SqlParameter("@NewValues", (object)log.NewValues ?? DBNull.Value),
                new SqlParameter("@MachineName", (object)log.MachineName ?? DBNull.Value),
                new SqlParameter("@IPAddress", (object)log.IPAddress ?? DBNull.Value));
            return rows > 0;
        }

        public bool Delete(long auditLogId)
        {
            int rows = ExecuteStoredProcedure("sp_AuditLogs_Delete",
                new SqlParameter("@AuditLogID", auditLogId));
            return rows > 0;
        }

        public AuditLog GetByID(long auditLogId)
        {
            var list = ExecuteStoredProcedure("sp_AuditLogs_GetByID",
                Map,
                new SqlParameter("@AuditLogID", auditLogId));
            return list.Count > 0 ? list[0] : null;
        }

        public List<AuditLog> GetByUserID(int userId)
        {
            return ExecuteStoredProcedure("sp_AuditLogs_GetByUserID",
                Map,
                new SqlParameter("@UserID", userId));
        }

        public List<AuditLog> GetAll()
        {
            return ExecuteStoredProcedure("sp_AuditLogs_GetAll", Map);
        }

        public List<AuditLog> GetAllPagination(int pageNumber = 1)
        {
            return ExecuteStoredProcedure("sp_AuditLogs_GetAllPagination",
                Map,
                new SqlParameter("@PageNumber", pageNumber));
        }
    }
}