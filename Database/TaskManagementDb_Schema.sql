/* =====================================================================
   Task Management System - SQL Server schema + seed data
   Database: TaskManagementDb  (LocalDB: (localdb)\MSSQLLocalDB)

   Ye script EF Core migration "InitialCreate" ki SQL shakal hai (documentation / manual setup ke liye).
   Normal setup ke liye ye command use karein (Backend folder se):
     dotnet ef database update --project TaskManagement.Infrastructure --startup-project TaskManagement.API
   EF ka khud generate kiya script chahiye ho to:
     dotnet ef migrations script --project TaskManagement.Infrastructure --startup-project TaskManagement.API -o ../Database/TaskManagementDb_EF_Generated.sql
   ===================================================================== */

-- ---------- Categories ----------
CREATE TABLE [Categories] (
    [Id]          INT            IDENTITY(1,1) NOT NULL,
    [Name]        NVARCHAR(50)   NOT NULL,
    [Description] NVARCHAR(250)  NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);

-- ---------- Users ----------
CREATE TABLE [Users] (
    [Id]           INT            IDENTITY(1,1) NOT NULL,
    [FullName]     NVARCHAR(100)  NOT NULL,
    [Email]        NVARCHAR(150)  NOT NULL,
    [PasswordHash] NVARCHAR(MAX)  NOT NULL,   -- BCrypt hash, plain password kabhi nahi
    [Role]         NVARCHAR(20)   NOT NULL,   -- 'Admin' / 'User'
    [CreatedAt]    DATETIME2      NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);

-- ---------- Tasks ----------
CREATE TABLE [Tasks] (
    [Id]               INT             IDENTITY(1,1) NOT NULL,
    [Title]            NVARCHAR(200)   NOT NULL,
    [Description]      NVARCHAR(2000)  NULL,
    [Status]           NVARCHAR(20)    NOT NULL,   -- 'Pending' / 'InProgress' / 'Completed'
    [Priority]         NVARCHAR(20)    NOT NULL,   -- 'Low' / 'Medium' / 'High'
    [DueDate]          DATETIME2       NULL,
    [CreatedAt]        DATETIME2       NOT NULL,
    [UpdatedAt]        DATETIME2       NULL,
    [CategoryId]       INT             NULL,
    [AssignedToUserId] INT             NULL,
    [CreatedByUserId]  INT             NOT NULL,
    CONSTRAINT [PK_Tasks] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Tasks_Categories_CategoryId]
        FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_Tasks_Users_AssignedToUserId]
        FOREIGN KEY ([AssignedToUserId]) REFERENCES [Users] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_Tasks_Users_CreatedByUserId]
        FOREIGN KEY ([CreatedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
);

-- ---------- Indexes ----------
CREATE UNIQUE INDEX [IX_Categories_Name]     ON [Categories] ([Name]);
CREATE UNIQUE INDEX [IX_Users_Email]         ON [Users] ([Email]);
CREATE INDEX        [IX_Tasks_AssignedToUserId] ON [Tasks] ([AssignedToUserId]);
CREATE INDEX        [IX_Tasks_CategoryId]       ON [Tasks] ([CategoryId]);
CREATE INDEX        [IX_Tasks_CreatedByUserId]  ON [Tasks] ([CreatedByUserId]);

-- ---------- Seed data ----------
SET IDENTITY_INSERT [Categories] ON;
INSERT INTO [Categories] ([Id], [Name], [Description]) VALUES
    (1, N'Work',     N'Office aur project ke kaam'),
    (2, N'Personal', N'Zaati kaam'),
    (3, N'Study',    N'Parhai aur seekhna');
SET IDENTITY_INSERT [Categories] OFF;

-- Demo users aur sample tasks yahan JAAN-BOOJH KAR nahi hain (hard-coded credentials ka khatra).
-- Development mein app khud DevelopmentDataSeeder ke zariye demo accounts banati hai.
-- Production mein admin account kisi private tareeqe se banayein (password kabhi repo mein na likhein).
