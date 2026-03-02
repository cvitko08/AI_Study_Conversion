-- ============================================================================
-- One-time migration: SimpleMembership → ASP.NET Core Identity
-- Target database: BadgeRelease
--
-- Prerequisites:
--   1. ASP.NET Core Identity tables created via EF Core migrations
--      (dotnet ef database update) or the schema below.
--   2. The legacy tables still exist: UserAccount, webpages_Membership,
--      webpages_Roles, webpages_UsersInRoles.
--
-- IMPORTANT: Run in a transaction, test on a backup first.
-- ============================================================================

SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- ── 1. Create ASP.NET Core Identity tables if they don't exist ──────────────

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AspNetUsers')
BEGIN
    CREATE TABLE dbo.AspNetUsers (
        Id                   NVARCHAR(450)   NOT NULL CONSTRAINT PK_AspNetUsers PRIMARY KEY,
        UserName             NVARCHAR(256)   NULL,
        NormalizedUserName   NVARCHAR(256)   NULL,
        Email                NVARCHAR(256)   NULL,
        NormalizedEmail      NVARCHAR(256)   NULL,
        EmailConfirmed       BIT             NOT NULL DEFAULT 0,
        PasswordHash         NVARCHAR(MAX)   NULL,
        SecurityStamp        NVARCHAR(MAX)   NULL,
        ConcurrencyStamp     NVARCHAR(MAX)   NULL,
        PhoneNumber          NVARCHAR(MAX)   NULL,
        PhoneNumberConfirmed BIT             NOT NULL DEFAULT 0,
        TwoFactorEnabled     BIT             NOT NULL DEFAULT 0,
        LockoutEnd           DATETIMEOFFSET  NULL,
        LockoutEnabled       BIT             NOT NULL DEFAULT 0,
        AccessFailedCount    INT             NOT NULL DEFAULT 0,
        -- BrsUser extension columns
        FirstName            NVARCHAR(50)    NOT NULL DEFAULT '',
        LastName             NVARCHAR(50)    NOT NULL DEFAULT '',
        CustomerId           INT             NULL,
        Active               BIT             NOT NULL DEFAULT 1,
        PartnerToken         NVARCHAR(256)   NULL,
        SkinId               INT             NOT NULL DEFAULT 0,
        CreateDate           DATETIME2       NOT NULL DEFAULT SYSUTCDATETIME(),
        MadeInactive         DATETIME2       NULL,
        CanEditAddresses     BIT             NOT NULL DEFAULT 0,
        CanEditProfile       BIT             NOT NULL DEFAULT 0,
        CanGenerateReports   BIT             NOT NULL DEFAULT 0,
        CanReorderInventory  BIT             NOT NULL DEFAULT 0,
        CanSubmitOrders      BIT             NOT NULL DEFAULT 0,
        CanViewInventoryActivity BIT         NOT NULL DEFAULT 0,
        CanViewOrderSummary  BIT             NOT NULL DEFAULT 0,
        LegacyUserId         INT             NOT NULL DEFAULT 0
    );

    CREATE UNIQUE INDEX IX_AspNetUsers_NormalizedUserName
        ON dbo.AspNetUsers (NormalizedUserName) WHERE NormalizedUserName IS NOT NULL;
    CREATE INDEX IX_AspNetUsers_NormalizedEmail
        ON dbo.AspNetUsers (NormalizedEmail);
END;

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AspNetRoles')
BEGIN
    CREATE TABLE dbo.AspNetRoles (
        Id               NVARCHAR(450)  NOT NULL CONSTRAINT PK_AspNetRoles PRIMARY KEY,
        Name             NVARCHAR(256)  NULL,
        NormalizedName   NVARCHAR(256)  NULL,
        ConcurrencyStamp NVARCHAR(MAX)  NULL
    );

    CREATE UNIQUE INDEX IX_AspNetRoles_NormalizedName
        ON dbo.AspNetRoles (NormalizedName) WHERE NormalizedName IS NOT NULL;
END;

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AspNetUserRoles')
BEGIN
    CREATE TABLE dbo.AspNetUserRoles (
        UserId NVARCHAR(450) NOT NULL,
        RoleId NVARCHAR(450) NOT NULL,
        CONSTRAINT PK_AspNetUserRoles PRIMARY KEY (UserId, RoleId),
        CONSTRAINT FK_AspNetUserRoles_AspNetUsers FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE,
        CONSTRAINT FK_AspNetUserRoles_AspNetRoles FOREIGN KEY (RoleId) REFERENCES dbo.AspNetRoles(Id) ON DELETE CASCADE
    );

    CREATE INDEX IX_AspNetUserRoles_RoleId ON dbo.AspNetUserRoles (RoleId);
END;

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AspNetUserClaims')
BEGIN
    CREATE TABLE dbo.AspNetUserClaims (
        Id         INT            NOT NULL IDENTITY(1,1) CONSTRAINT PK_AspNetUserClaims PRIMARY KEY,
        UserId     NVARCHAR(450)  NOT NULL,
        ClaimType  NVARCHAR(MAX)  NULL,
        ClaimValue NVARCHAR(MAX)  NULL,
        CONSTRAINT FK_AspNetUserClaims_AspNetUsers FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE
    );

    CREATE INDEX IX_AspNetUserClaims_UserId ON dbo.AspNetUserClaims (UserId);
END;

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AspNetUserLogins')
BEGIN
    CREATE TABLE dbo.AspNetUserLogins (
        LoginProvider       NVARCHAR(128) NOT NULL,
        ProviderKey         NVARCHAR(128) NOT NULL,
        ProviderDisplayName NVARCHAR(MAX) NULL,
        UserId              NVARCHAR(450) NOT NULL,
        CONSTRAINT PK_AspNetUserLogins PRIMARY KEY (LoginProvider, ProviderKey),
        CONSTRAINT FK_AspNetUserLogins_AspNetUsers FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE
    );

    CREATE INDEX IX_AspNetUserLogins_UserId ON dbo.AspNetUserLogins (UserId);
END;

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AspNetUserTokens')
BEGIN
    CREATE TABLE dbo.AspNetUserTokens (
        UserId        NVARCHAR(450) NOT NULL,
        LoginProvider NVARCHAR(128) NOT NULL,
        Name          NVARCHAR(128) NOT NULL,
        Value         NVARCHAR(MAX) NULL,
        CONSTRAINT PK_AspNetUserTokens PRIMARY KEY (UserId, LoginProvider, Name),
        CONSTRAINT FK_AspNetUserTokens_AspNetUsers FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AspNetRoleClaims')
BEGIN
    CREATE TABLE dbo.AspNetRoleClaims (
        Id         INT            NOT NULL IDENTITY(1,1) CONSTRAINT PK_AspNetRoleClaims PRIMARY KEY,
        RoleId     NVARCHAR(450)  NOT NULL,
        ClaimType  NVARCHAR(MAX)  NULL,
        ClaimValue NVARCHAR(MAX)  NULL,
        CONSTRAINT FK_AspNetRoleClaims_AspNetRoles FOREIGN KEY (RoleId) REFERENCES dbo.AspNetRoles(Id) ON DELETE CASCADE
    );

    CREATE INDEX IX_AspNetRoleClaims_RoleId ON dbo.AspNetRoleClaims (RoleId);
END;

-- ── 2. Migrate Roles ────────────────────────────────────────────────────────

INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
SELECT
    CAST(r.RoleId AS NVARCHAR(450)),
    r.RoleName,
    UPPER(r.RoleName),
    NEWID()
FROM dbo.webpages_Roles r
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.AspNetRoles ar WHERE ar.Name = r.RoleName
);

-- ── 3. Migrate Users ────────────────────────────────────────────────────────
-- Maps UserAccount + webpages_Membership → AspNetUsers
-- Password hashes from SimpleMembership are NOT directly compatible with
-- ASP.NET Core Identity. Users will need to reset their passwords, OR you
-- must register a custom IPasswordHasher<BrsUser> that can verify legacy hashes.

INSERT INTO dbo.AspNetUsers (
    Id, UserName, NormalizedUserName, Email, NormalizedEmail,
    EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp,
    LockoutEnabled, AccessFailedCount,
    FirstName, LastName, CustomerId, Active, PartnerToken, SkinId,
    CreateDate, MadeInactive,
    CanEditAddresses, CanEditProfile, CanGenerateReports,
    CanReorderInventory, CanSubmitOrders,
    CanViewInventoryActivity, CanViewOrderSummary,
    LegacyUserId
)
SELECT
    CAST(ua.Id AS NVARCHAR(450))        AS Id,
    ua.UserName                          AS UserName,
    UPPER(ua.UserName)                   AS NormalizedUserName,
    ua.Email                             AS Email,
    UPPER(ua.Email)                      AS NormalizedEmail,
    1                                    AS EmailConfirmed,
    m.[Password]                         AS PasswordHash,
    NEWID()                              AS SecurityStamp,
    NEWID()                              AS ConcurrencyStamp,
    1                                    AS LockoutEnabled,
    0                                    AS AccessFailedCount,
    ISNULL(ua.FirstName, '')             AS FirstName,
    ISNULL(ua.LastName, '')              AS LastName,
    ua.CustomerId                        AS CustomerId,
    ua.Active                            AS Active,
    ua.PartnerToken                      AS PartnerToken,
    ISNULL(ua.SkinId, 0)                 AS SkinId,
    ISNULL(ua.CreateDate, GETUTCDATE())  AS CreateDate,
    ua.MadeInactive                      AS MadeInactive,
    ISNULL(ua.CanEditAddresses, 0)       AS CanEditAddresses,
    ISNULL(ua.CanEditProfile, 0)         AS CanEditProfile,
    ISNULL(ua.CanGenerateReports, 0)     AS CanGenerateReports,
    ISNULL(ua.CanReorderInventory, 0)    AS CanReorderInventory,
    ISNULL(ua.CanSubmitOrders, 0)        AS CanSubmitOrders,
    ISNULL(ua.CanViewInventoryActivity, 0) AS CanViewInventoryActivity,
    ISNULL(ua.CanViewOrderSummary, 0)    AS CanViewOrderSummary,
    ua.Id                                AS LegacyUserId
FROM dbo.UserAccount ua
LEFT JOIN dbo.webpages_Membership m ON m.UserId = ua.Id
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.AspNetUsers au WHERE au.LegacyUserId = ua.Id
);

-- ── 4. Migrate User-Role Assignments ────────────────────────────────────────

INSERT INTO dbo.AspNetUserRoles (UserId, RoleId)
SELECT
    CAST(ur.UserId AS NVARCHAR(450)),
    CAST(ur.RoleId AS NVARCHAR(450))
FROM dbo.webpages_UsersInRoles ur
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.AspNetUserRoles aur
    WHERE aur.UserId = CAST(ur.UserId AS NVARCHAR(450))
      AND aur.RoleId = CAST(ur.RoleId AS NVARCHAR(450))
);

-- ── 5. Verify ───────────────────────────────────────────────────────────────

SELECT 'AspNetUsers'     AS [Table], COUNT(*) AS [Count] FROM dbo.AspNetUsers
UNION ALL
SELECT 'AspNetRoles',    COUNT(*) FROM dbo.AspNetRoles
UNION ALL
SELECT 'AspNetUserRoles', COUNT(*) FROM dbo.AspNetUserRoles;

COMMIT TRANSACTION;

PRINT 'Identity migration completed successfully.';
PRINT 'NOTE: Password hashes from SimpleMembership may not be directly compatible.';
PRINT 'Consider implementing a custom IPasswordHasher<BrsUser> or requiring password resets.';
