-- DROP SCHEMA dbo;

CREATE SCHEMA dbo;
-- HabitTrackerDB.dbo.HabitCategories definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.HabitCategories;

CREATE TABLE HabitTrackerDB.dbo.HabitCategories ( CategoryID int IDENTITY(1, 1) NOT NULL,
Name nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
Icon nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
Color nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
CreatedAt datetime2 DEFAULT getdate() NOT NULL,
CONSTRAINT PK__HabitCat__19093A2B46AC15E8 PRIMARY KEY (CategoryID),
CONSTRAINT UQ_HabitCategories_Name UNIQUE (Name));
-- HabitTrackerDB.dbo.Moods definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.Moods;

CREATE TABLE HabitTrackerDB.dbo.Moods ( MoodID int IDENTITY(1, 1) NOT NULL,
Name nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
Emoji nvarchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
Color nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
CreatedAt datetime2 DEFAULT getdate() NOT NULL,
CONSTRAINT PK__Moods__E8B0F6F42D4B069A PRIMARY KEY (MoodID),
CONSTRAINT UQ_Moods_Name UNIQUE (Name));
-- HabitTrackerDB.dbo.Permissions definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.Permissions;

CREATE TABLE HabitTrackerDB.dbo.Permissions ( PermissionID int IDENTITY(1, 1) NOT NULL,
Name nvarchar(150) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
Description nvarchar(500) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
CreatedAt datetime2 DEFAULT getdate() NOT NULL,
CONSTRAINT PK__Permissi__EFA6FB0FB4550522 PRIMARY KEY (PermissionID),
CONSTRAINT UQ__Permissi__737584F607FD3ABC UNIQUE (Name));
-- HabitTrackerDB.dbo.Roles definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.Roles;

CREATE TABLE HabitTrackerDB.dbo.Roles ( RoleID int IDENTITY(1, 1) NOT NULL,
Name nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
Description nvarchar(500) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
CreatedAt datetime2 DEFAULT getdate() NOT NULL,
CONSTRAINT PK__Roles__8AFACE3A2FBAEECA PRIMARY KEY (RoleID),
CONSTRAINT UQ__Roles__737584F62F69F527 UNIQUE (Name));
-- HabitTrackerDB.dbo.Tags definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.Tags;

CREATE TABLE HabitTrackerDB.dbo.Tags ( TagID int IDENTITY(1, 1) NOT NULL,
Name nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
CreatedAt datetime2 DEFAULT getdate() NOT NULL,
CONSTRAINT PK__Tags__657CFA4C0503FC79 PRIMARY KEY (TagID),
CONSTRAINT UQ__Tags__737584F685D47A0A UNIQUE (Name));
-- HabitTrackerDB.dbo.Users definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.Users;

CREATE TABLE HabitTrackerDB.dbo.Users ( UserID int IDENTITY(1, 1) NOT NULL,
FirstName nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
LastName nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
Email nvarchar(255) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
PasswordHash nvarchar(500) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
IsActive bit DEFAULT 1 NOT NULL,
LastLogin datetime2 NULL,
CreatedAt datetime2 DEFAULT getdate() NOT NULL,
UpdatedAt datetime2 NULL,
CONSTRAINT PK__Users__1788CCACA16C0E8D PRIMARY KEY (UserID),
CONSTRAINT UQ__Users__A9D10534C7F68D52 UNIQUE (Email));
-- HabitTrackerDB.dbo.AuditLogs definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.AuditLogs;

CREATE TABLE HabitTrackerDB.dbo.AuditLogs ( AuditLogID bigint IDENTITY(1, 1) NOT NULL,
UserID int NULL,
[Action] nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
TableName nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
RecordID int NULL,
OldValues nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
NewValues nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
MachineName nvarchar(255) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
IPAddress nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
CreatedAt datetime2 DEFAULT getdate() NOT NULL,
CONSTRAINT PK__AuditLog__EB5F6CDD9F596727 PRIMARY KEY (AuditLogID),
CONSTRAINT FK__AuditLogs__UserI__6B24EA82 FOREIGN KEY (UserID) REFERENCES HabitTrackerDB.dbo.Users(UserID));

CREATE NONCLUSTERED INDEX IX_AuditLogs_UserID ON
HabitTrackerDB.dbo.AuditLogs ( UserID ASC )  
	 WITH ( PAD_INDEX = OFF ,
FILLFACTOR = 100 ,
SORT_IN_TEMPDB = OFF ,
IGNORE_DUP_KEY = OFF ,
STATISTICS_NORECOMPUTE = OFF ,
ONLINE = OFF ,
ALLOW_ROW_LOCKS = ON
,
ALLOW_PAGE_LOCKS = ON
)
	 ON
[PRIMARY ] ;
-- HabitTrackerDB.dbo.ErrorLogs definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.ErrorLogs;

CREATE TABLE HabitTrackerDB.dbo.ErrorLogs ( ErrorLogID bigint IDENTITY(1, 1) NOT NULL,
UserID int NULL,
ExceptionType nvarchar(300) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
Message nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
StackTrace nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
[Source] nvarchar(500) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
CreatedAt datetime2 DEFAULT getdate() NOT NULL,
CONSTRAINT PK__ErrorLog__D65247E227988B80 PRIMARY KEY (ErrorLogID),
CONSTRAINT FK__ErrorLogs__UserI__6EF57B66 FOREIGN KEY (UserID) REFERENCES HabitTrackerDB.dbo.Users(UserID));

CREATE NONCLUSTERED INDEX IX_ErrorLogs_UserID ON
HabitTrackerDB.dbo.ErrorLogs ( UserID ASC )  
	 WITH ( PAD_INDEX = OFF ,
FILLFACTOR = 100 ,
SORT_IN_TEMPDB = OFF ,
IGNORE_DUP_KEY = OFF ,
STATISTICS_NORECOMPUTE = OFF ,
ONLINE = OFF ,
ALLOW_ROW_LOCKS = ON
,
ALLOW_PAGE_LOCKS = ON
)
	 ON
[PRIMARY ] ;
-- HabitTrackerDB.dbo.Habits definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.Habits;

CREATE TABLE HabitTrackerDB.dbo.Habits ( HabitID int IDENTITY(1, 1) NOT NULL,
UserID int NOT NULL,
CategoryID int NULL,
Name nvarchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
Description nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
TargetPerDay int DEFAULT 1 NOT NULL,
TargetPerWeek int DEFAULT 7 NOT NULL,
ReminderTime time NULL,
IsArchived bit DEFAULT 0 NOT NULL,
CreatedAt datetime2 DEFAULT getdate() NOT NULL,
UpdatedAt datetime2 NULL,
CONSTRAINT PK__Habits__C587AF03A6A98056 PRIMARY KEY (HabitID),
CONSTRAINT UQ_Habits_UserID_Name UNIQUE (UserID,
Name),
CONSTRAINT FK__Habits__Category__534D60F1 FOREIGN KEY (CategoryID) REFERENCES HabitTrackerDB.dbo.HabitCategories(CategoryID),
CONSTRAINT FK__Habits__UserID__52593CB8 FOREIGN KEY (UserID) REFERENCES HabitTrackerDB.dbo.Users(UserID));

CREATE NONCLUSTERED INDEX IX_Habits_UserID ON
HabitTrackerDB.dbo.Habits ( UserID ASC )  
	 WITH ( PAD_INDEX = OFF ,
FILLFACTOR = 100 ,
SORT_IN_TEMPDB = OFF ,
IGNORE_DUP_KEY = OFF ,
STATISTICS_NORECOMPUTE = OFF ,
ONLINE = OFF ,
ALLOW_ROW_LOCKS = ON
,
ALLOW_PAGE_LOCKS = ON
)
	 ON
[PRIMARY ] ;
-- HabitTrackerDB.dbo.JournalEntries definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.JournalEntries;

CREATE TABLE HabitTrackerDB.dbo.JournalEntries ( JournalEntryID int IDENTITY(1, 1) NOT NULL,
UserID int NOT NULL,
MoodID int NULL,
EntryDate date NOT NULL,
Title nvarchar(300) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
Content nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
CreatedAt datetime2 DEFAULT getdate() NOT NULL,
UpdatedAt datetime2 NULL,
CONSTRAINT PK__JournalE__575A70BBC27B317D PRIMARY KEY (JournalEntryID),
CONSTRAINT FK__JournalEn__MoodI__5FB337D6 FOREIGN KEY (MoodID) REFERENCES HabitTrackerDB.dbo.Moods(MoodID),
CONSTRAINT FK__JournalEn__UserI__5EBF139D FOREIGN KEY (UserID) REFERENCES HabitTrackerDB.dbo.Users(UserID));

CREATE NONCLUSTERED INDEX IX_JournalEntries_MoodID ON
HabitTrackerDB.dbo.JournalEntries ( MoodID ASC )  
	 WITH ( PAD_INDEX = OFF ,
FILLFACTOR = 100 ,
SORT_IN_TEMPDB = OFF ,
IGNORE_DUP_KEY = OFF ,
STATISTICS_NORECOMPUTE = OFF ,
ONLINE = OFF ,
ALLOW_ROW_LOCKS = ON
,
ALLOW_PAGE_LOCKS = ON
)
	 ON
[PRIMARY ] ;

CREATE NONCLUSTERED INDEX IX_JournalEntries_UserID ON
HabitTrackerDB.dbo.JournalEntries ( UserID ASC )  
	 WITH ( PAD_INDEX = OFF ,
FILLFACTOR = 100 ,
SORT_IN_TEMPDB = OFF ,
IGNORE_DUP_KEY = OFF ,
STATISTICS_NORECOMPUTE = OFF ,
ONLINE = OFF ,
ALLOW_ROW_LOCKS = ON
,
ALLOW_PAGE_LOCKS = ON
)
	 ON
[PRIMARY ] ;
-- HabitTrackerDB.dbo.JournalTags definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.JournalTags;

CREATE TABLE HabitTrackerDB.dbo.JournalTags ( JournalEntryID int NOT NULL,
TagID int NOT NULL,
CONSTRAINT PK__JournalT__810DBF1F62DA5E6D PRIMARY KEY (JournalEntryID,
TagID),
CONSTRAINT FK__JournalTa__Journ__66603565 FOREIGN KEY (JournalEntryID) REFERENCES HabitTrackerDB.dbo.JournalEntries(JournalEntryID) ON
DELETE
    CASCADE,
    CONSTRAINT FK__JournalTa__TagID__6754599E FOREIGN KEY (TagID) REFERENCES HabitTrackerDB.dbo.Tags(TagID) ON
    DELETE
        CASCADE);
-- HabitTrackerDB.dbo.Notifications definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.Notifications;

CREATE TABLE HabitTrackerDB.dbo.Notifications ( NotificationID int IDENTITY(1, 1) NOT NULL,
UserID int NOT NULL,
Title nvarchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
Message nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
IsRead bit DEFAULT 0 NOT NULL,
CreatedAt datetime2 DEFAULT getdate() NOT NULL,
CONSTRAINT PK__Notifica__20CF2E328F9F1483 PRIMARY KEY (NotificationID),
CONSTRAINT FK__Notificat__UserI__76969D2E FOREIGN KEY (UserID) REFERENCES HabitTrackerDB.dbo.Users(UserID) ON
DELETE
    CASCADE);

CREATE NONCLUSTERED INDEX IX_Notifications_UserID ON
HabitTrackerDB.dbo.Notifications ( UserID ASC )  
	 WITH ( PAD_INDEX = OFF ,
FILLFACTOR = 100 ,
SORT_IN_TEMPDB = OFF ,
IGNORE_DUP_KEY = OFF ,
STATISTICS_NORECOMPUTE = OFF ,
ONLINE = OFF ,
ALLOW_ROW_LOCKS = ON
,
ALLOW_PAGE_LOCKS = ON
)
	 ON
[PRIMARY ] ;
-- HabitTrackerDB.dbo.RolePermissions definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.RolePermissions;

CREATE TABLE HabitTrackerDB.dbo.RolePermissions ( RoleID int NOT NULL,
PermissionID int NOT NULL,
CONSTRAINT PK__RolePerm__6400A18AE3D17980 PRIMARY KEY (RoleID,
PermissionID),
CONSTRAINT FK__RolePermi__Permi__48CFD27E FOREIGN KEY (PermissionID) REFERENCES HabitTrackerDB.dbo.Permissions(PermissionID) ON
DELETE
    CASCADE,
    CONSTRAINT FK__RolePermi__RoleI__47DBAE45 FOREIGN KEY (RoleID) REFERENCES HabitTrackerDB.dbo.Roles(RoleID) ON
    DELETE
        CASCADE);
-- HabitTrackerDB.dbo.UserRoles definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.UserRoles;

CREATE TABLE HabitTrackerDB.dbo.UserRoles ( UserID int NOT NULL,
RoleID int NOT NULL,
CONSTRAINT PK__UserRole__AF27604F51451F36 PRIMARY KEY (UserID,
RoleID),
CONSTRAINT FK__UserRoles__RoleI__44FF419A FOREIGN KEY (RoleID) REFERENCES HabitTrackerDB.dbo.Roles(RoleID) ON
DELETE
    CASCADE,
    CONSTRAINT FK__UserRoles__UserI__440B1D61 FOREIGN KEY (UserID) REFERENCES HabitTrackerDB.dbo.Users(UserID) ON
    DELETE
        CASCADE);
-- HabitTrackerDB.dbo.UserSettings definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.UserSettings;

CREATE TABLE HabitTrackerDB.dbo.UserSettings ( UserSettingID int IDENTITY(1, 1) NOT NULL,
UserID int NOT NULL,
SettingKey nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
SettingValue nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
CONSTRAINT PK__UserSett__C40DB81F00697702 PRIMARY KEY (UserSettingID),
CONSTRAINT FK__UserSetti__UserI__71D1E811 FOREIGN KEY (UserID) REFERENCES HabitTrackerDB.dbo.Users(UserID) ON
DELETE
    CASCADE);
-- HabitTrackerDB.dbo.HabitLogs definition
-- Drop table
-- DROP TABLE HabitTrackerDB.dbo.HabitLogs;

CREATE TABLE HabitTrackerDB.dbo.HabitLogs ( HabitLogID int IDENTITY(1, 1) NOT NULL,
HabitID int NOT NULL,
LogDate date NOT NULL,
Completed bit DEFAULT 0 NOT NULL,
CompletedAt datetime2 NULL,
Notes nvarchar(1000) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
CreatedAt datetime2 DEFAULT getdate() NOT NULL,
CONSTRAINT PK__HabitLog__B153D8CE68F91A33 PRIMARY KEY (HabitLogID),
CONSTRAINT FK__HabitLogs__Habit__5812160E FOREIGN KEY (HabitID) REFERENCES HabitTrackerDB.dbo.Habits(HabitID) ON
DELETE
    CASCADE);

CREATE NONCLUSTERED INDEX IX_HabitLogs_HabitID ON
HabitTrackerDB.dbo.HabitLogs ( HabitID ASC )  
	 WITH ( PAD_INDEX = OFF ,
FILLFACTOR = 100 ,
SORT_IN_TEMPDB = OFF ,
IGNORE_DUP_KEY = OFF ,
STATISTICS_NORECOMPUTE = OFF ,
ONLINE = OFF ,
ALLOW_ROW_LOCKS = ON
,
ALLOW_PAGE_LOCKS = ON
)
	 ON
[PRIMARY ] ;
