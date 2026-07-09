using System;
using System.Collections.Generic;
using System.Linq;
using HabitTracker.BLL.Utils;
using HabitTracker.DAL;
using HabitTracker.Models;

namespace HabitTracker.BLL.Authentication
{
    public class AuthenticationService
    {
        private readonly UserRepository _userRepo;
        private readonly UserRoleRepository _userRoleRepo;
        
        // STATIC current user – accessible from anywhere
        public static CurrentUser CurrentUser { get; private set; } = new CurrentUser();

        public AuthenticationService()
        {
            _userRepo = new UserRepository();
            _userRoleRepo = new UserRoleRepository();
        }

        // =========================
        // LOGIN
        // =========================
        public Result<bool> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                return Result<bool>.Failure("Email is required");

            if (string.IsNullOrWhiteSpace(password))
                return Result<bool>.Failure("Password is required");

            var passwordHash = PasswordHasher.Hash(password);
            var userDto = _userRepo.Authenticate(email, passwordHash);

            if (userDto == null)
                return Result<bool>.Failure("Invalid email or password");

            if (!userDto.IsActive)
                return Result<bool>.Failure("User account is inactive");

            var roles = new List<string>();
            if (!string.IsNullOrEmpty(userDto.RoleIDs))
            {
                var roleIds = userDto.RoleIDs.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                              .Select(int.Parse);
                foreach (int roleId in roleIds)
                {
                    var role = _userRoleRepo.GetRolesForUser(userDto.UserID)
                                            .FirstOrDefault(r => r.RoleID == roleId);
                    if (role != null)
                        roles.Add(role.Name);
                }
            }

            var permissions = _userRepo.GetEffectivePermissions(userDto.UserID)
                                       .Select(p => p.Name);

            // Initialize the static CurrentUser
            CurrentUser.Initialize(
                userDto.UserID,
                userDto.Email,
                userDto.FirstName,
                userDto.LastName,
                roles,
                permissions
            );

            return Result<bool>.Success(true);
        }

        // =========================
        // LOGOUT
        // =========================
        public void Logout()
        {
            CurrentUser.Clear();
        }
    }
}