using HabitTracker.Models;      // for the Habit model
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class HabitRepository : BaseRepository
    {
        // ── Reusable mapper ──
        private static Habit MapHabit(SqlDataReader reader)
        {
            return new Habit
            {
                HabitID      = reader.GetInt32("HabitID"),
                UserID       = reader.GetInt32("UserID"),
                CategoryID   = reader.IsDBNull("CategoryID") ? null : reader.GetInt32("CategoryID"),
                Name         = reader.GetString("Name"),
                Description  = reader.IsDBNull("Description") ? null : reader.GetString("Description"),
                TargetPerDay = reader.IsDBNull("TargetPerDay") ? null : reader.GetInt32("TargetPerDay"),
                TargetPerWeek = reader.IsDBNull("TargetPerWeek") ? null : reader.GetInt32("TargetPerWeek"),
                ReminderTime = reader["ReminderTime"] == DBNull.Value ? null : (TimeSpan)reader["ReminderTime"],  // ✅ cast works,
                IsArchived   = reader.GetBoolean("IsArchived"),
               // CreatedAt    = reader.GetDateTime("CreatedAt"),
               // UpdatedAt    = reader.IsDBNull("UpdatedAt") ? null : reader.GetDateTime("UpdatedAt")
            };

        }

        // ── Create ──
        public int Create(Habit habit)
        {
            var outParam = new SqlParameter("@HabitID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            ExecuteStoredProcedure("sp_Habits_Create",
                new SqlParameter("@UserID", habit.UserID),
                new SqlParameter("@CategoryID", (object)habit.CategoryID ?? DBNull.Value),
                new SqlParameter("@Name", habit.Name),
                new SqlParameter("@Description", (object)habit.Description ?? DBNull.Value),
                new SqlParameter("@TargetPerDay", (object)habit.TargetPerDay ?? DBNull.Value),
                new SqlParameter("@TargetPerWeek", (object)habit.TargetPerWeek ?? DBNull.Value),
                new SqlParameter("@ReminderTime", habit.ReminderTime.HasValue ? habit.ReminderTime.Value : DBNull.Value),
                new SqlParameter("@IsArchived", habit.IsArchived),
                outParam
            );

            return (int)outParam.Value;
        }

        // ── Update ──
        public bool Update(Habit habit)
        {
            // Coerce nullable targets to 0 (as required by the SP's non‑nullable INT params)
            int targetPerDay  = habit.TargetPerDay ?? 0;
            int targetPerWeek = habit.TargetPerWeek ?? 0;
        
            // ExecuteScalar will run the SP and return the first column of the first row.
            // In the happy path that's RowsAffected, in the CATCH block it's Success (0).
            object result = ExecuteScalar(
                "sp_Habits_Update",                    // procedure name
                CommandType.StoredProcedure,           // tell ADO.NET it's a stored proc
                new SqlParameter("@HabitID",     habit.HabitID),
                new SqlParameter("@CategoryID",  (object)habit.CategoryID ?? DBNull.Value),
                new SqlParameter("@Name",        habit.Name),
                new SqlParameter("@Description", (object)habit.Description ?? DBNull.Value),
                new SqlParameter("@TargetPerDay", targetPerDay),
                new SqlParameter("@TargetPerWeek", targetPerWeek),
                new SqlParameter("@ReminderTime", habit.ReminderTime.HasValue
                                                    ? (object)habit.ReminderTime.Value
                                                    : DBNull.Value),
                new SqlParameter("@IsArchived",  habit.IsArchived)
            );
        
            // result is either:
            //   - the RowsAffected count (if update succeeded) → >= 0
            //   - 0 from the CATCH block's Success column       → false
            int rowsAffected = Convert.ToInt32(result);
            Console.WriteLine($"Rows affected: {rowsAffected}");
            return rowsAffected > 0;
        }

        // ── Delete ──
        public bool Delete(int habitId)
        {
            int rows = ExecuteStoredProcedure("sp_Habits_Delete",
                new SqlParameter("@HabitID", habitId));
            return rows > 0;
        }

        // ── Get by ID ──
        public Habit GetByID(int habitId)
        {
            var list = ExecuteStoredProcedure("sp_Habits_GetByID",
                MapHabit,
                new SqlParameter("@HabitID", habitId));
            return list.Count > 0 ? list[0] : null;
        }

        // ── Get all habits for a user ──
        public List<Habit> GetByUserID(int userId)
        {
            return ExecuteStoredProcedure("sp_Habits_GetByUserID",
                MapHabit,
                new SqlParameter("@UserID", userId));
        }

        // ── Get by user and title (to enforce unique per user) ──
        public Habit GetByUserIDAndName(int userId, string name)
        {
            var list = ExecuteStoredProcedure("sp_Habits_GetByUserIDAndName",
                MapHabit,
                new SqlParameter("@UserID", userId),
                new SqlParameter("@Name", name));
            return list.Count > 0 ? list[0] : null;
        }

        // ── Check if name exists (useful for validation) ──
        public bool IsNameExist(int userId, string name, int? exceptHabitID = null)
        {
            var reader = ExecuteStoredProcedure<dynamic>("sp_Habits_IsNameExist",
                r => new { IsExist = r.GetBoolean(0) },  // first column
                new SqlParameter("@UserID", userId),
                new SqlParameter("@Name", name),
                new SqlParameter("@ExceptedHabitID", (object)exceptHabitID ?? DBNull.Value)
            );
            return reader.Count > 0 ? reader[0].IsExist : false;
        }

        // ── Get all (for admin/reporting) ──
        public List<Habit> GetAll()
        {
            return ExecuteStoredProcedure("sp_Habits_GetAll", MapHabit);
        }

        // ── Get paginated ──
        public List<Habit> GetAllPagination(int pageNumber = 1)
        {
            return ExecuteStoredProcedure("sp_Habits_GetAllPagination",
                MapHabit,
                new SqlParameter("@PageNumber", pageNumber));
        }
    }
}