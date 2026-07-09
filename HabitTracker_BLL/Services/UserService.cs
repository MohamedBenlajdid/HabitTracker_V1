using System;
using System.Collections.Generic;
using HabitTracker.BLL.Authentication;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Services
{
    public class UserService
    {
        private readonly UserRepository _repo;
        private readonly AuditLogRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string CREATE_PERMISSION = "USER_CREATE";
        public const string UPDATE_PERMISSION = "USER_UPDATE";
        public const string DELETE_PERMISSION = "USER_DELETE";
        public const string VIEW_PERMISSION   = "USER_VIEW";

        public UserService(CurrentUser currentUser)
        {
            _repo = new UserRepository();
            _audit = new AuditLogRepository();
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(User user, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(user.FirstName))
                result.Add("First name is required.");

            if (string.IsNullOrWhiteSpace(user.LastName))
                result.Add("Last name is required.");

            if (string.IsNullOrWhiteSpace(user.Email))
                result.Add("Email is required.");

            if (string.IsNullOrWhiteSpace(user.PasswordHash))
                result.Add("Password is required.");

            if (!string.IsNullOrWhiteSpace(user.Email))
            {
                int? excludedId = isUpdate ? user.UserID : (int?)null;
                if (_repo.IsEmailExist(user.Email, excludedId))
                    result.Add("A user with this email already exists.");
            }

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(User user)
        {
          // if (!_currentUser.HasPermission(CREATE_PERMISSION))
            //    return Result<int>.Failure("Access denied.");

            var validation = Validate(user, false);
            if (!validation.IsSuccess)
                return Result<int>.Failure(string.Join(" ", validation.Errors));

            // hash password (if not already hashed)
            if (user.PasswordHash?.Length != 64) // SHA256 hash length
                user.PasswordHash = PasswordHasher.Hash(user.PasswordHash);

            int newId = _repo.Create(user);
            if (newId <= 0)
                return Result<int>.Failure("Insert failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "INSERT",
                TableName = "Users",
                RecordID = newId,
                NewValues = $"FirstName={user.FirstName}, LastName={user.LastName}, Email={user.Email}",
                MachineName = Environment.MachineName
            });

            return Result<int>.Success(newId);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<bool> Update(User user)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var validation = Validate(user, true);
            if (!validation.IsSuccess)
                return Result<bool>.Failure(string.Join(" ", validation.Errors));

            // hash password if changed and not already hashed
            if (!string.IsNullOrWhiteSpace(user.PasswordHash) && user.PasswordHash.Length != 64)
                user.PasswordHash = PasswordHasher.Hash(user.PasswordHash);

            bool updated = _repo.Update(user);
            if (!updated)
                return Result<bool>.Failure("Update failed (maybe the record does not exist).");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "UPDATE",
                TableName = "Users",
                RecordID = user.UserID,
                NewValues = $"FirstName={user.FirstName}, LastName={user.LastName}, Email={user.Email}",
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int userId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied.");

            var existing = _repo.GetByID(userId);
            if (existing == null)
                return Result<bool>.Failure("User not found.");

            bool deleted = _repo.Delete(userId);
            if (!deleted)
                return Result<bool>.Failure("Delete failed.");

            _audit.Create(new AuditLog
            {
                UserID = _currentUser.UserId,
                Action = "DELETE",
                TableName = "Users",
                RecordID = userId,
                MachineName = Environment.MachineName
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<User> GetByID(int userId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<User>.Failure("Access denied.");

            var user = _repo.GetByID(userId);
            if (user == null)
                return Result<User>.Failure("User not found.");

            // never expose password hash
            user.PasswordHash = null;
            return Result<User>.Success(user);
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<User>> GetAll()
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<User>>.Failure("Access denied.");

            var users = _repo.GetAll();
            foreach (var u in users) u.PasswordHash = null;
            return Result<List<User>>.Success(users);
        }
    }
}