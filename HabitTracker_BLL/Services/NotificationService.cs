using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class NotificationService
    {
        private readonly NotificationRepository _repo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string CREATE_PERMISSION = "NOTIFICATION_CREATE";
        public const string UPDATE_PERMISSION = "NOTIFICATION_UPDATE";
        public const string DELETE_PERMISSION = "NOTIFICATION_DELETE";
        public const string VIEW_PERMISSION   = "NOTIFICATION_VIEW";

        public NotificationService(CurrentUser currentUser)
        {
            _repo = new NotificationRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(Notification notification, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(notification.Title))
                result.Add("Title is required.");

            if (string.IsNullOrWhiteSpace(notification.Message))
                result.Add("Message is required.");

            if (notification.UserID <= 0)
                result.Add("User is required.");

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(Notification notification)
        {
            if (!_currentUser.HasPermission(CREATE_PERMISSION))
                return Result<int>.Failure("Access denied.");

            var validation = Validate(notification, false);
            if (!validation.IsSuccess)
                return Result<int>.Failure(string.Join(" ", validation.Errors));

            int newId = _repo.Create(notification);
            if (newId <= 0)
                return Result<int>.Failure("Insert failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "Notifications",
                RecordID = newId,
                NewValues = $"Title={notification.Title}, UserID={notification.UserID}, IsRead={notification.IsRead}",
                MachineName = Environment.MachineName
            });

            return Result<int>.Success(newId);
        }

        // =========================
        // UPDATE (e.g., mark as read, change content)
        // =========================
        public Result<bool> Update(Notification notification)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = Validate(notification, true);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            bool updated = _repo.Update(notification);
            if (!updated)
                return Result<bool>.Failure("Update failed (maybe the record does not exist).");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "UPDATE",
                TableName = "Notifications",
                RecordID = notification.NotificationID,
                NewValues = $"Title={notification.Title}, IsRead={notification.IsRead}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int notificationId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var existing = _repo.GetByID(notificationId);
            if (existing == null)
                return Result<bool>.Failure("Notification not found.");

            bool deleted = _repo.Delete(notificationId);
            if (!deleted)
                return Result<bool>.Failure("Delete failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "Notifications",
                RecordID = notificationId,
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<Notification> GetByID(int notificationId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<Notification>.Failure("Access denied.");

            var notification = _repo.GetByID(notificationId);
            if (notification == null)
                return Result<Notification>.Failure("Notification not found.");

            return Result<Notification>.Success(notification);
        }

        // =========================
        // GET BY USER
        // =========================
        public Result<List<Notification>> GetByUser(int userId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<Notification>>.Failure("Access denied.");

            var notifications = _repo.GetByUserID(userId);
            return Result<List<Notification>>.Success(notifications);
        }

        // =========================
        // MARK AS READ (convenience)
        // =========================
        public Result<bool> MarkAsRead(int notificationId)
        {
            var notification = _repo.GetByID(notificationId);
            if (notification == null)
                return Result<bool>.Failure("Notification not found.");

            notification.IsRead = true;
            return Update(notification);
        }

        // =========================
        // MARK ALL AS READ FOR USER
        // =========================
        public Result<bool> MarkAllAsRead(int userId)
        {
            var notifications = _repo.GetByUserID(userId);
            if (notifications == null || notifications.Count == 0)
                return Result<bool>.Failure("No notifications found.");

            foreach (var notification in notifications)
            {
                if (!notification.IsRead)
                {
                    notification.IsRead = true;
                    _repo.Update(notification);
                }
            }

            return Result<bool>.Success(true);
        }
    }
}