using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class UserSettingService
    {
        private readonly UserSettingRepository _repo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string CREATE_PERMISSION = "USERSETTING_CREATE";
        public const string UPDATE_PERMISSION = "USERSETTING_UPDATE";
        public const string DELETE_PERMISSION = "USERSETTING_DELETE";
        public const string VIEW_PERMISSION   = "USERSETTING_VIEW";

        public UserSettingService(CurrentUser currentUser)
        {
            _repo = new UserSettingRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(UserSetting setting, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(setting.SettingKey))
                result.Add("Setting key is required.");

            if (setting.UserID <= 0)
                result.Add("User is required.");

            if (!string.IsNullOrWhiteSpace(setting.SettingKey) && setting.UserID > 0)
            {
                int? excludedId = isUpdate ? setting.UserSettingID : (int?)null;
                if (_repo.IsKeyExist(setting.UserID, setting.SettingKey, excludedId))
                    result.Add("A setting with this key already exists for the user.");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(UserSetting setting)
        {
            if (!_currentUser.HasPermission(CREATE_PERMISSION))
                return Result<int>.Failure("Access denied.");

            var validation = Validate(setting, false);
            if (!validation.IsSuccess)
                return Result<int>.Failure(string.Join(" ", validation.Errors));

            int newId = _repo.Create(setting);
            if (newId <= 0)
                return Result<int>.Failure("Insert failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "UserSettings",
                RecordID = newId,
                NewValues = $"UserID={setting.UserID}, Key={setting.SettingKey}, Value={setting.SettingValue}",
                MachineName = Environment.MachineName
            });

            return Result<int>.Success(newId);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<bool> Update(UserSetting setting)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = Validate(setting, true);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            bool updated = _repo.Update(setting);
            if (!updated)
                return Result<bool>.Failure("Update failed (maybe the record does not exist).");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "UPDATE",
                TableName = "UserSettings",
                RecordID = setting.UserSettingID,
                NewValues = $"Key={setting.SettingKey}, Value={setting.SettingValue}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int settingId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var existing = _repo.GetByID(settingId);
            if (existing == null)
                return Result<bool>.Failure("Setting not found.");

            bool deleted = _repo.Delete(settingId);
            if (!deleted)
                return Result<bool>.Failure("Delete failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "UserSettings",
                RecordID = settingId,
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<UserSetting> GetByID(int settingId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<UserSetting>.Failure("Access denied.");

            var setting = _repo.GetByID(settingId);
            if (setting == null)
                return Result<UserSetting>.Failure("Setting not found.");

            return Result<UserSetting>.Success(setting);
        }

        // =========================
        // GET BY USER AND KEY
        // =========================
        public Result<UserSetting> GetByUserAndKey(int userId, string key)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<UserSetting>.Failure("Access denied.");

            var setting = _repo.GetByUserAndKey(userId, key);
            if (setting == null)
                return Result<UserSetting>.Failure("Setting not found.");

            return Result<UserSetting>.Success(setting);
        }

        // =========================
        // GET ALL SETTINGS FOR USER
        // =========================
        public Result<List<UserSetting>> GetByUser(int userId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<UserSetting>>.Failure("Access denied.");

            var settings = _repo.GetByUserID(userId);
            return Result<List<UserSetting>>.Success(settings);
        }

        // =========================
        // UPSERT (insert or update)
        // =========================
        public Result<int> Upsert(UserSetting setting)
        {
            var existing = _repo.GetByUserAndKey(setting.UserID, setting.SettingKey);
            if (existing != null)
            {
                existing.SettingValue = setting.SettingValue;
                var updateResult = Update(existing);
                if (!updateResult.IsSuccess)
                    return Result<int>.Failure(updateResult.ErrorMessage);
                return Result<int>.Success(existing.UserSettingID);
            }
            else
            {
                return Insert(setting);
            }
        }
    }
}