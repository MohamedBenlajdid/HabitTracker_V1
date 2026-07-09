using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class UserSettingRepository : BaseRepository
    {
        private static UserSetting Map(SqlDataReader reader) => new UserSetting
        {
            UserSettingID = Convert.ToInt32(reader["UserSettingID"]),
            UserID        = Convert.ToInt32(reader["UserID"]),
            SettingKey    = reader["SettingKey"].ToString(),
            SettingValue  = reader["SettingValue"] == DBNull.Value ? null : reader["SettingValue"].ToString()
        };

        public int Create(UserSetting setting)
        {
            var outParam = new SqlParameter("@NewUserSettingID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            ExecuteStoredProcedure("sp_UserSettings_Create",
                new SqlParameter("@UserID", setting.UserID),
                new SqlParameter("@SettingKey", setting.SettingKey),
                new SqlParameter("@SettingValue", (object)setting.SettingValue ?? DBNull.Value),
                outParam);

            return (int)outParam.Value;
        }

        public bool Update(UserSetting setting)
        {
            int rows = ExecuteStoredProcedure("sp_UserSettings_Update",
                new SqlParameter("@UserSettingID", setting.UserSettingID),
                new SqlParameter("@SettingKey", setting.SettingKey),
                new SqlParameter("@SettingValue", (object)setting.SettingValue ?? DBNull.Value));
            return rows > 0;
        }

        public bool Delete(int userSettingId)
        {
            int rows = ExecuteStoredProcedure("sp_UserSettings_Delete",
                new SqlParameter("@UserSettingID", userSettingId));
            return rows > 0;
        }

        public UserSetting GetByID(int userSettingId)
        {
            var list = ExecuteStoredProcedure("sp_UserSettings_GetByID",
                Map,
                new SqlParameter("@UserSettingID", userSettingId));
            return list.Count > 0 ? list[0] : null;
        }

        public UserSetting GetByUserAndKey(int userId, string key)
        {
            var list = ExecuteStoredProcedure("sp_UserSettings_GetByUserIDAndKey",
                Map,
                new SqlParameter("@UserID", userId),
                new SqlParameter("@SettingKey", key));
            return list.Count > 0 ? list[0] : null;
        }

        public List<UserSetting> GetByUserID(int userId)
        {
            return ExecuteStoredProcedure("sp_UserSettings_GetByUserID",
                Map,
                new SqlParameter("@UserID", userId));
        }

        public bool IsKeyExist(int userId, string key, int? exceptSettingID = null)
        {
            var result = ExecuteStoredProcedure<dynamic>("sp_UserSettings_IsKeyExist",
                r => new { IsExist = Convert.ToBoolean(r["IsExist"]) },
                new SqlParameter("@UserID", userId),
                new SqlParameter("@SettingKey", key),
                new SqlParameter("@ExceptedUserSettingID", (object)exceptSettingID ?? DBNull.Value));
            return result.Count > 0 && result[0].IsExist;
        }

        public List<UserSetting> GetAll()
        {
            return ExecuteStoredProcedure("sp_UserSettings_GetAll", Map);
        }

        public List<UserSetting> GetAllPagination(int pageNumber = 1)
        {
            return ExecuteStoredProcedure("sp_UserSettings_GetAllPagination",
                Map,
                new SqlParameter("@PageNumber", pageNumber));
        }

        // Helper: Upsert (if key exists for user, update; else insert)
        public int Upsert(UserSetting setting)
        {
            var existing = GetByUserAndKey(setting.UserID, setting.SettingKey);
            if (existing != null)
            {
                existing.SettingValue = setting.SettingValue;
                Update(existing);
                return existing.UserSettingID;
            }
            else
            {
                return Create(setting);
            }
        }
    }
}