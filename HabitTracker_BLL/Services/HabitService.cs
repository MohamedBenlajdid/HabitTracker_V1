using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class HabitService
    {
        private readonly HabitRepository _repo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string CREATE_PERMISSION = "HABIT_CREATE";
        public const string UPDATE_PERMISSION = "HABIT_UPDATE";
        public const string DELETE_PERMISSION = "HABIT_DELETE";
        public const string VIEW_PERMISSION   = "HABIT_VIEW";

        // Constructor now only takes CurrentUser (repositories are created inside)
        public HabitService(CurrentUser currentUser)
        {
            _repo = new HabitRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult ValidateHabit(Habit habit, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(habit.Name))
                result.Add("Habit name is required.");

            if (habit.UserID <= 0)
                result.Add("User is required.");

            if (!string.IsNullOrWhiteSpace(habit.Name) && habit.UserID > 0)
            {
                int? excludedId = isUpdate ? habit.HabitID : (int?)null;
                if (_repo.IsNameExist(habit.UserID, habit.Name, excludedId))
                    result.Add("A habit with this name already exists.");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(Habit habit)
        {
            if (!_currentUser.HasPermission(CREATE_PERMISSION))
                return Result<int>.Failure("Access denied.");

            var validation = ValidateHabit(habit, false);
            if (!validation.IsSuccess)
                return Result<int>.Failure(string.Join(" ", validation.Errors));

            int newId = _repo.Create(habit);
            if (newId <= 0)
                return Result<int>.Failure("Insert failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "Habits",
                RecordID = newId,
                NewValues = $"Name={habit.Name}",
                MachineName = Environment.MachineName
            });

            return Result<int>.Success(newId);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<bool> Update(Habit habit)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = ValidateHabit(habit, true);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            bool updated = _repo.Update(habit);
            if (!updated)
                return Result<bool>.Failure("Update failed (maybe the record does not exist).");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "UPDATE",
                TableName = "Habits",
                RecordID = habit.HabitID,
                NewValues = $"Name={habit.Name}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int habitId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var existing = _repo.GetByID(habitId);
            if (existing == null)
                return Result<bool>.Failure("Habit not found.");

            bool deleted = _repo.Delete(habitId);
            if (!deleted)
                return Result<bool>.Failure("Delete failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "Habits",
                RecordID = habitId,
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<Habit> GetByID(int habitId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<Habit>.Failure("Access denied.");

            var habit = _repo.GetByID(habitId);
            if (habit == null)
                return Result<Habit>.Failure("Habit not found.");

            return Result<Habit>.Success(habit);
        }

        // =========================
        // GET BY USER
        // =========================
        public Result<List<Habit>> GetByUserID(int userId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<Habit>>.Failure("Access denied.");

            var habits = _repo.GetByUserID(userId);
            return Result<List<Habit>>.Success(habits);
        }

        // =========================
        // CHECK NAME EXISTS
        // =========================
        public Result<bool> IsNameExist(int userId, string name, int? excludeId = null)
        {
            return Result<bool>.Success(_repo.IsNameExist(userId, name, excludeId));
        }
    }
}