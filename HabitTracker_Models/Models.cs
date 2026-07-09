namespace HabitTracker.Models;

// ──────────────────────────────────────────────
//  Basic, join‑friendly models (no navigation)
// ──────────────────────────────────────────────

public class User
{
    public int UserID { get; set; }
    public string RoleIDs { get; set; }   // e.g., "1,3"
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public bool IsActive { get; set; }
    public DateTime? LastLogin { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class Role
{
    public int RoleID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class Permission
{
    public int PermissionID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ── Junction tables – only the two FK columns ──
public class UserRole
{
    public int UserID { get; set; }
    public int RoleID { get; set; }
}

public class RolePermission
{
    public int RoleID { get; set; }
    public int PermissionID { get; set; }
}

public class HabitCategory
{
    public int CategoryID { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }
    public string Color { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class Habit
{
    public int HabitID { get; set; }
    public int UserID { get; set; }           // FK → Users
    public int? CategoryID { get; set; }      // FK → HabitCategories (nullable)
    public string Name { get; set; }
    public string Description { get; set; }
    public int? TargetPerDay { get; set; }
    public int? TargetPerWeek { get; set; }
    public TimeSpan? ReminderTime { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class HabitLog
{
    public int HabitLogID { get; set; }
    public int HabitID { get; set; }          // FK → Habits
    public DateTime LogDate { get; set; }
    public bool Completed { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public string HabitName {get;set;}
}

public class Mood
{
    public int MoodID { get; set; }
    public string Name { get; set; }
    public string Emoji { get; set; }
    public string Color { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class JournalEntry
{
    public int JournalEntryID { get; set; }
    public int UserID { get; set; }           // FK → Users
    public int? MoodID { get; set; }          // FK → Moods (nullable)
    public DateTime EntryDate { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class Tag
{
    public int TagID { get; set; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class JournalTag
{
    public int JournalEntryID { get; set; }   // FK → JournalEntries
    public int TagID { get; set; }            // FK → Tags
}

public class Notification
{
    public int NotificationID { get; set; }
    public int UserID { get; set; }           // FK → Users
    public string Title { get; set; }
    public string Message { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserSetting
{
    public int UserSettingID { get; set; }
    public int UserID { get; set; }           // FK → Users
    public string SettingKey { get; set; }
    public string SettingValue { get; set; }
}

public class AuditLog
{
    public long AuditLogID { get; set; }
    public int? UserID { get; set; }          // FK → Users (nullable)
    public string Action { get; set; }
    public string TableName { get; set; }
    public int? RecordID { get; set; }
    public string OldValues { get; set; }
    public string NewValues { get; set; }
    public string MachineName { get; set; }
    public string IPAddress { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ErrorLog
{
    public long ErrorLogID { get; set; }
    public int? UserID { get; set; }          // FK → Users (nullable)
    public string ExceptionType { get; set; }
    public string Message { get; set; }
    public string StackTrace { get; set; }
    public string Source { get; set; }
    public DateTime CreatedAt { get; set; }
}