using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class HabitCategoryService
    {
        private readonly HabitCategoryRepository _repo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string CREATE_PERMISSION = "HABITCATEGORY_CREATE";
        public const string UPDATE_PERMISSION = "HABITCATEGORY_UPDATE";
        public const string DELETE_PERMISSION = "HABITCATEGORY_DELETE";
        public const string VIEW_PERMISSION   = "HABITCATEGORY_VIEW";

        public HabitCategoryService(CurrentUser currentUser)
        {
            _repo = new HabitCategoryRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(HabitCategory category, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(category.Name))
                result.Add("Category name is required.");

            if (!string.IsNullOrWhiteSpace(category.Name))
            {
                int? excludedId = isUpdate ? category.CategoryID : (int?)null;
                if (_repo.IsNameExist(category.Name, excludedId))
                    result.Add("A category with this name already exists.");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(HabitCategory category)
        {
            if (!_currentUser.HasPermission(CREATE_PERMISSION))
                return Result<int>.Failure("Access denied.");

            var validation = Validate(category, false);
            if (!validation.IsSuccess)
                return Result<int>.Failure(string.Join(" ", validation.Errors));

            int newId = _repo.Create(category);
            if (newId <= 0)
                return Result<int>.Failure("Insert failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "HabitCategories",
                RecordID = newId,
                NewValues = $"Name={category.Name}, Icon={category.Icon}, Color={category.Color}",
                MachineName = Environment.MachineName
            });

            return Result<int>.Success(newId);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<bool> Update(HabitCategory category)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = Validate(category, true);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            bool updated = _repo.Update(category);
            if (!updated)
                return Result<bool>.Failure("Update failed (maybe the record does not exist).");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "UPDATE",
                TableName = "HabitCategories",
                RecordID = category.CategoryID,
                NewValues = $"Name={category.Name}, Icon={category.Icon}, Color={category.Color}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int categoryId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var existing = _repo.GetByID(categoryId);
            if (existing == null)
                return Result<bool>.Failure("Category not found.");

            bool deleted = _repo.Delete(categoryId);
            if (!deleted)
                return Result<bool>.Failure("Delete failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "HabitCategories",
                RecordID = categoryId,
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<HabitCategory> GetByID(int categoryId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<HabitCategory>.Failure("Access denied.");

            var category = _repo.GetByID(categoryId);
            if (category == null)
                return Result<HabitCategory>.Failure("Category not found.");

            return Result<HabitCategory>.Success(category);
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<HabitCategory>> GetAll()
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<HabitCategory>>.Failure("Access denied.");

            var categories = _repo.GetAll();
            return Result<List<HabitCategory>>.Success(categories);
        }

        // =========================
        // GET BY NAME
        // =========================
        public Result<HabitCategory> GetByName(string name)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<HabitCategory>.Failure("Access denied.");

            var category = _repo.GetByName(name);
            if (category == null)
                return Result<HabitCategory>.Failure("Category not found.");

            return Result<HabitCategory>.Success(category);
        }
    }
}