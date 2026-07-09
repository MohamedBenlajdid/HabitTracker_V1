using System.Collections.Generic;

namespace HabitTracker.BLL.Authentication
{
    public class CurrentUser
    {
        public int UserId { get; private set; }
        public string Email { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public List<string> Roles { get; private set; }
        public List<string> Permissions { get; private set; }

        public bool IsLoggedIn => UserId > 0;

        public void Initialize(int userId, string email, string firstName, string lastName, 
                               IEnumerable<string> roles, IEnumerable<string> permissions)
        {
            UserId = userId;
            Email = email;
            FirstName = firstName;
            LastName = lastName;
            Roles = new List<string>(roles);
            Permissions = new List<string>(permissions);
        }

        public void Clear()
        {
            UserId = 0;
            Email = null;
            FirstName = null;
            LastName = null;
            Roles = null;
            Permissions = null;
        }

        // Optional: check permission
        public bool HasPermission(string permissionName)
        {
            return Permissions != null && Permissions.Contains(permissionName);
        }
    }
}