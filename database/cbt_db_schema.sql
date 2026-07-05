IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE TABLE [LegalDocuments] (
        [Id] uniqueidentifier NOT NULL,
        [DocumentType] nvarchar(max) NOT NULL,
        [Language] nvarchar(max) NOT NULL,
        [Version] nvarchar(max) NOT NULL,
        [Content] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_LegalDocuments] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE TABLE [Promotions] (
        [Id] uniqueidentifier NOT NULL,
        [Title] nvarchar(max) NOT NULL,
        [Subtitle] nvarchar(max) NOT NULL,
        [ImageUrl] nvarchar(max) NULL,
        [Category] nvarchar(max) NOT NULL,
        [SortOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [Language] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Promotions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerName] nvarchar(max) NOT NULL,
        [IcNumber] nvarchar(450) NOT NULL,
        [MobileNumber] nvarchar(max) NOT NULL,
        [NormalizedMobileNumber] nvarchar(450) NOT NULL,
        [Email] nvarchar(450) NOT NULL,
        [PinHash] nvarchar(max) NULL,
        [EmergencyPinHash] nvarchar(max) NULL,
        [IsBiometricEnabled] bit NOT NULL,
        [PreferredLanguage] nvarchar(max) NOT NULL,
        [OnboardingStep] nvarchar(max) NOT NULL,
        [UserStatus] nvarchar(max) NOT NULL,
        [IsMobileVerified] bit NOT NULL,
        [IsEmailVerified] bit NOT NULL,
        [PinFailedAttempts] int NOT NULL,
        [PinLockedUntil] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE TABLE [AuditEvents] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NULL,
        [EventType] nvarchar(max) NOT NULL,
        [Metadata] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_AuditEvents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AuditEvents_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE TABLE [UserLegalAcceptances] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [LegalDocumentId] uniqueidentifier NOT NULL,
        [AcceptedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_UserLegalAcceptances] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserLegalAcceptances_LegalDocuments_LegalDocumentId] FOREIGN KEY ([LegalDocumentId]) REFERENCES [LegalDocuments] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserLegalAcceptances_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE TABLE [UserSessions] (
        [Id] uniqueidentifier NOT NULL,
        [SessionTokenHash] nvarchar(450) NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [FlowType] nvarchar(max) NOT NULL,
        [CurrentStep] nvarchar(max) NOT NULL,
        [SessionKind] nvarchar(max) NOT NULL,
        [ExpiresAt] datetime2 NOT NULL,
        [IsRevoked] bit NOT NULL,
        [PendingPinHash] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_UserSessions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserSessions_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE TABLE [OtpChallenges] (
        [Id] uniqueidentifier NOT NULL,
        [SessionId] uniqueidentifier NOT NULL,
        [Channel] nvarchar(max) NOT NULL,
        [Destination] nvarchar(450) NOT NULL,
        [CodeHash] nvarchar(max) NOT NULL,
        [Purpose] nvarchar(450) NOT NULL,
        [ExpiresAt] datetime2 NOT NULL,
        [AttemptCount] int NOT NULL,
        [ResendAvailableAt] datetime2 NOT NULL,
        [IsUsed] bit NOT NULL,
        [PlainCodeForDev] nvarchar(max) NULL,
        CONSTRAINT [PK_OtpChallenges] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OtpChallenges_UserSessions_SessionId] FOREIGN KEY ([SessionId]) REFERENCES [UserSessions] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AuditEvents_UserId] ON [AuditEvents] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OtpChallenges_Destination_Purpose_ExpiresAt] ON [OtpChallenges] ([Destination], [Purpose], [ExpiresAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OtpChallenges_SessionId] ON [OtpChallenges] ([SessionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserLegalAcceptances_LegalDocumentId] ON [UserLegalAcceptances] ([LegalDocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserLegalAcceptances_UserId] ON [UserLegalAcceptances] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_IcNumber] ON [Users] ([IcNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Users_NormalizedMobileNumber] ON [Users] ([NormalizedMobileNumber]) WHERE [UserStatus] IN (''Pending'', ''Active'')');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserSessions_SessionTokenHash_ExpiresAt] ON [UserSessions] ([SessionTokenHash], [ExpiresAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserSessions_UserId] ON [UserSessions] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260703071757_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260703071757_InitialCreate', N'10.0.9');
END;

COMMIT;
GO

