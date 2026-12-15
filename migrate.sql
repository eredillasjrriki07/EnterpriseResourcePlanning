DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'identity') THEN
        CREATE SCHEMA identity;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS identity."__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'identity') THEN
            CREATE SCHEMA identity;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE TABLE identity."AuditEntries" (
        "Id" uuid NOT NULL,
        "OccurredAt" timestamp with time zone NOT NULL,
        "ActorId" uuid,
        "ActorEmail" character varying(254),
        "Action" character varying(100) NOT NULL,
        "SubjectId" uuid,
        "Outcome" character varying(20) NOT NULL,
        "IpAddress" character varying(45),
        "UserAgent" character varying(512),
        "CorrelationId" character varying(100),
        "DetailsJson" jsonb,
        CONSTRAINT "PK_AuditEntries" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE TABLE identity."OutboxMessages" (
        "Id" uuid NOT NULL,
        "Type" character varying(300) NOT NULL,
        "Payload" jsonb NOT NULL,
        "OccurredAt" timestamp with time zone NOT NULL,
        "ProcessedAt" timestamp with time zone,
        "RetryCount" integer NOT NULL,
        "NextAttemptAt" timestamp with time zone,
        "Error" character varying(2000),
        CONSTRAINT "PK_OutboxMessages" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE TABLE identity."Permissions" (
        "Code" character varying(100) NOT NULL,
        "Description" character varying(500) NOT NULL,
        "IsObsolete" boolean NOT NULL,
        CONSTRAINT "PK_Permissions" PRIMARY KEY ("Code")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE TABLE identity."Roles" (
        "Id" uuid NOT NULL,
        "Name" character varying(100) NOT NULL,
        "Description" character varying(500) NOT NULL,
        "IsSystem" boolean NOT NULL,
        CONSTRAINT "PK_Roles" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE TABLE identity."Users" (
        "Id" uuid NOT NULL,
        "Email" character varying(254) NOT NULL,
        "DisplayName" character varying(100) NOT NULL,
        "Status" character varying(20) NOT NULL,
        "MustChangePassword" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "LastLoginAt" timestamp with time zone,
        CONSTRAINT "PK_Users" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE TABLE identity."RolePermissions" (
        "Code" character varying(100) NOT NULL,
        "RoleId" uuid NOT NULL,
        CONSTRAINT "PK_RolePermissions" PRIMARY KEY ("RoleId", "Code"),
        CONSTRAINT "FK_RolePermissions_Roles_RoleId" FOREIGN KEY ("RoleId") REFERENCES identity."Roles" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE TABLE identity."Credentials" (
        "Id" uuid NOT NULL,
        "PasswordHash" character varying(500),
        "SecurityStamp" character varying(64) NOT NULL,
        "AccessFailedCount" integer NOT NULL,
        "LockoutEnd" timestamp with time zone,
        CONSTRAINT "PK_Credentials" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Credentials_Users_Id" FOREIGN KEY ("Id") REFERENCES identity."Users" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE TABLE identity."OneTimeTokens" (
        "Id" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "Purpose" character varying(30) NOT NULL,
        "TokenHash" character varying(64) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "ExpiresAt" timestamp with time zone NOT NULL,
        "UsedAt" timestamp with time zone,
        "InvalidatedAt" timestamp with time zone,
        CONSTRAINT "PK_OneTimeTokens" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_OneTimeTokens_Users_UserId" FOREIGN KEY ("UserId") REFERENCES identity."Users" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE TABLE identity."RoleAssignments" (
        "Id" uuid NOT NULL,
        "RoleId" uuid NOT NULL,
        "Scope" character varying(200) NOT NULL,
        "UserId" uuid NOT NULL,
        CONSTRAINT "PK_RoleAssignments" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_RoleAssignments_Roles_RoleId" FOREIGN KEY ("RoleId") REFERENCES identity."Roles" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_RoleAssignments_Users_UserId" FOREIGN KEY ("UserId") REFERENCES identity."Users" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE TABLE identity."Sessions" (
        "Id" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "IpAddress" character varying(45),
        "UserAgent" character varying(512),
        "CreatedAt" timestamp with time zone NOT NULL,
        "AbsoluteExpiresAt" timestamp with time zone NOT NULL,
        "RevokedAt" timestamp with time zone,
        "RevokeReason" character varying(50),
        CONSTRAINT "PK_Sessions" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Sessions_Users_UserId" FOREIGN KEY ("UserId") REFERENCES identity."Users" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE TABLE identity."RefreshTokens" (
        "Id" uuid NOT NULL,
        "SessionId" uuid NOT NULL,
        "TokenHash" character varying(64) NOT NULL,
        "ExpiresAt" timestamp with time zone NOT NULL,
        "UsedAt" timestamp with time zone,
        "ReplacedById" uuid,
        CONSTRAINT "PK_RefreshTokens" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_RefreshTokens_Sessions_SessionId" FOREIGN KEY ("SessionId") REFERENCES identity."Sessions" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE INDEX "IX_AuditEntries_Action" ON identity."AuditEntries" ("Action");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE INDEX "IX_AuditEntries_ActorId" ON identity."AuditEntries" ("ActorId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE INDEX "IX_AuditEntries_OccurredAt" ON identity."AuditEntries" ("OccurredAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE INDEX "IX_AuditEntries_SubjectId" ON identity."AuditEntries" ("SubjectId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE UNIQUE INDEX "IX_OneTimeTokens_TokenHash" ON identity."OneTimeTokens" ("TokenHash");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE INDEX "IX_OneTimeTokens_UserId_Purpose" ON identity."OneTimeTokens" ("UserId", "Purpose");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE INDEX "IX_OutboxMessages_Pending" ON identity."OutboxMessages" ("OccurredAt") WHERE "ProcessedAt" IS NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE INDEX "IX_RefreshTokens_SessionId" ON identity."RefreshTokens" ("SessionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE UNIQUE INDEX "IX_RefreshTokens_TokenHash" ON identity."RefreshTokens" ("TokenHash");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE INDEX "IX_RoleAssignments_RoleId" ON identity."RoleAssignments" ("RoleId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE UNIQUE INDEX "UX_RoleAssignments_User_Role_Scope" ON identity."RoleAssignments" ("UserId", "RoleId", "Scope");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE UNIQUE INDEX "UX_Roles_Name" ON identity."Roles" ("Name");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE INDEX "IX_Sessions_UserId" ON identity."Sessions" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE INDEX "IX_Users_Status" ON identity."Users" ("Status");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    CREATE UNIQUE INDEX "UX_Users_Email" ON identity."Users" ("Email");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206074413_InitialIdentity') THEN
    INSERT INTO identity."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261206074413_InitialIdentity', '10.0.15');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206075102_AuditAppendOnly') THEN
    DO $$
    BEGIN
        IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'erp_app') THEN
            REVOKE UPDATE, DELETE, TRUNCATE ON identity."AuditEntries" FROM erp_app;
        END IF;
    END $$;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM identity."__EFMigrationsHistory" WHERE "MigrationId" = '20261206075102_AuditAppendOnly') THEN
    INSERT INTO identity."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261206075102_AuditAppendOnly', '10.0.15');
    END IF;
END $EF$;
COMMIT;

