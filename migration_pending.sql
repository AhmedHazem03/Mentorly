BEGIN TRANSACTION;
ALTER TABLE [AspNetUsers] ADD [RefreshToken] nvarchar(max) NULL;

ALTER TABLE [AspNetUsers] ADD [RefreshTokenExpiryTime] datetime2 NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260319155057_Add_RefreshToken_To_User', N'9.0.11');

ALTER TABLE [AspNetUsers] ADD [OtpExpiresAt] datetime2 NULL;

ALTER TABLE [AspNetUsers] ADD [PasswordResetOtpHash] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260321142141_Add_OtpFields_ToUser', N'9.0.11');

COMMIT;
GO

-- ============================================================
-- Migration: 20260321170813_Add_EmailConfirmOtp_ToUser
-- Adds email-confirmation OTP columns if not already present.
-- ============================================================
BEGIN TRANSACTION;

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.AspNetUsers')
      AND name = N'EmailConfirmOtpExpiresAt')
BEGIN
    ALTER TABLE [AspNetUsers] ADD [EmailConfirmOtpExpiresAt] datetime2 NULL;
END

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.AspNetUsers')
      AND name = N'EmailConfirmOtpHash')
BEGIN
    ALTER TABLE [AspNetUsers] ADD [EmailConfirmOtpHash] nvarchar(max) NULL;
END

IF NOT EXISTS (
    SELECT 1 FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260321170813_Add_EmailConfirmOtp_ToUser')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260321170813_Add_EmailConfirmOtp_ToUser', N'9.0.11');
END

COMMIT;
GO

-- ============================================================
-- Migration: 20260325000001_Fix_IdempotencyIndex_AddSenderId
-- ROOT CAUSE FIX for the 500 "duplicate key" error.
--
-- The old index IX_Messages_ConversationId_ClientMessageId only
-- covered (ConversationId, ClientMessageId), so two different
-- senders using the same clientMessageId in the same conversation
-- (e.g. Swagger default GUID 3fa85f64-...) would collide.
--
-- The new index adds SenderId, giving each user an independent
-- idempotency namespace inside each conversation — exactly what
-- the application-level check already assumed.
-- ============================================================
BEGIN TRANSACTION;

-- Drop old two-column index (may already be gone if the next migration ran).
IF EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.Messages')
      AND name = N'IX_Messages_ConversationId_ClientMessageId')
BEGIN
    DROP INDEX [IX_Messages_ConversationId_ClientMessageId] ON [Messages];
END

-- Create new three-column index (idempotent).
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.Messages')
      AND name = N'IX_Messages_ConversationId_SenderId_ClientMessageId')
BEGIN
    CREATE UNIQUE INDEX [IX_Messages_ConversationId_SenderId_ClientMessageId]
        ON [Messages] ([ConversationId], [SenderId], [ClientMessageId])
        WHERE [ClientMessageId] IS NOT NULL;
END

IF NOT EXISTS (
    SELECT 1 FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260325000001_Fix_IdempotencyIndex_AddSenderId')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260325000001_Fix_IdempotencyIndex_AddSenderId', N'9.0.11');
END

COMMIT;
GO

-- ============================================================
-- Migration: 20260325195306_edit in Messages table
-- This migration is a duplicate of 20260325000001 above.
-- The schema changes are already applied; only register it in
-- __EFMigrationsHistory so EF Core is satisfied.
-- ============================================================
BEGIN TRANSACTION;

IF NOT EXISTS (
    SELECT 1 FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260325195306_edit in Messages table')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260325195306_edit in Messages table', N'9.0.11');
END

COMMIT;
GO

