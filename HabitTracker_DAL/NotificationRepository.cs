using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class NotificationRepository : BaseRepository
    {
        private static Notification Map(SqlDataReader reader) => new Notification
        {
            NotificationID = Convert.ToInt32(reader["NotificationID"]),
            UserID         = Convert.ToInt32(reader["UserID"]),
            Title          = reader["Title"].ToString(),
            Message        = reader["Message"].ToString(),
            IsRead         = Convert.ToBoolean(reader["IsRead"]),
            CreatedAt      = Convert.ToDateTime(reader["CreatedAt"])
        };

        public int Create(Notification notification)
        {
            var outParam = new SqlParameter("@NewNotificationID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            ExecuteStoredProcedure("sp_Notifications_Create",
                new SqlParameter("@UserID", notification.UserID),
                new SqlParameter("@Title", notification.Title),
                new SqlParameter("@Message", notification.Message),
                new SqlParameter("@IsRead", notification.IsRead),
                outParam);

            return (int)outParam.Value;
        }

        public bool Update(Notification notification)
        {
            int rows = ExecuteStoredProcedure("sp_Notifications_Update",
                new SqlParameter("@NotificationID", notification.NotificationID),
                new SqlParameter("@Title", notification.Title),
                new SqlParameter("@Message", notification.Message),
                new SqlParameter("@IsRead", notification.IsRead));
            return rows > 0;
        }

        public bool Delete(int notificationId)
        {
            int rows = ExecuteStoredProcedure("sp_Notifications_Delete",
                new SqlParameter("@NotificationID", notificationId));
            return rows > 0;
        }

        public Notification GetByID(int notificationId)
        {
            var list = ExecuteStoredProcedure("sp_Notifications_GetByID",
                Map,
                new SqlParameter("@NotificationID", notificationId));
            return list.Count > 0 ? list[0] : null;
        }

        public List<Notification> GetByUserID(int userId)
        {
            return ExecuteStoredProcedure("sp_Notifications_GetByUserID",
                Map,
                new SqlParameter("@UserID", userId));
        }

        public List<Notification> GetAll()
        {
            return ExecuteStoredProcedure("sp_Notifications_GetAll", Map);
        }

        public List<Notification> GetAllPagination(int pageNumber = 1)
        {
            return ExecuteStoredProcedure("sp_Notifications_GetAllPagination",
                Map,
                new SqlParameter("@PageNumber", pageNumber));
        }

        // Convenience method: mark a single notification as read
        public bool MarkAsRead(int notificationId)
        {
            // We assume the stored procedure sp_Notifications_Update can set IsRead = 1.
            // Alternatively, call a dedicated SP, but we reuse Update.
            var notification = GetByID(notificationId);
            if (notification == null) return false;
            notification.IsRead = true;
            return Update(notification);
        }
    }
}