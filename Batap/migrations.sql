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
GO

CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [FullName] nvarchar(max) NULL,
    [Balance] decimal(18,2) NOT NULL,
    [UserLevel] int NOT NULL,
    [TotalDeposit] decimal(18,2) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Notifications] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ExpiresAt] datetime2 NULL,
    [IsActive] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [ServiceCategories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [DisplayOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_ServiceCategories] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Transactions] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [BalanceBefore] decimal(18,2) NOT NULL,
    [BalanceAfter] decimal(18,2) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [PaymentMethod] nvarchar(max) NULL,
    [TransactionCode] nvarchar(max) NULL,
    [Notes] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CompletedAt] datetime2 NULL,
    CONSTRAINT [PK_Transactions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Transactions_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Services] (
    [Id] int NOT NULL IDENTITY,
    [ServiceCategoryId] int NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [BasePrice] decimal(18,2) NOT NULL,
    [Unit] nvarchar(max) NOT NULL,
    [MinQuantity] int NOT NULL,
    [MaxQuantity] int NULL,
    [IsActive] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    [Server] nvarchar(max) NULL,
    [VideoUrl] nvarchar(max) NULL,
    [DetailContent] nvarchar(max) NULL,
    [Slug] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Services] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Services_ServiceCategories_ServiceCategoryId] FOREIGN KEY ([ServiceCategoryId]) REFERENCES [ServiceCategories] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Orders] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ServiceId] int NOT NULL,
    [TargetUrl] nvarchar(max) NOT NULL,
    [Quantity] int NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [TotalPrice] decimal(18,2) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [OrderId] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CompletedAt] datetime2 NULL,
    [Notes] nvarchar(max) NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Orders_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Orders_Services_ServiceId] FOREIGN KEY ([ServiceId]) REFERENCES [Services] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Prices] (
    [Id] int NOT NULL IDENTITY,
    [ServiceId] int NOT NULL,
    [UserLevel] int NOT NULL,
    [PricePerUnit] decimal(18,2) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Prices] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Prices_Services_ServiceId] FOREIGN KEY ([ServiceId]) REFERENCES [Services] ([Id]) ON DELETE CASCADE
);
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'DisplayOrder', N'IsActive', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceCategories]'))
    SET IDENTITY_INSERT [ServiceCategories] ON;
INSERT INTO [ServiceCategories] ([Id], [Description], [DisplayOrder], [IsActive], [Name])
VALUES (1, N'Dịch vụ Facebook', 1, CAST(1 AS bit), N'Facebook'),
(2, N'Dịch vụ Tiktok', 2, CAST(1 AS bit), N'Tiktok'),
(3, N'Dịch vụ Instagram', 3, CAST(1 AS bit), N'Instagram'),
(4, N'Dịch vụ Youtube, Google', 4, CAST(1 AS bit), N'Youtube, Google'),
(5, N'Dịch vụ Shopee', 5, CAST(1 AS bit), N'Shopee'),
(6, N'Dịch vụ Telegram, Twitter', 6, CAST(1 AS bit), N'Telegram, Twitter');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'DisplayOrder', N'IsActive', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceCategories]'))
    SET IDENTITY_INSERT [ServiceCategories] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BasePrice', N'CreatedAt', N'Description', N'DetailContent', N'DisplayOrder', N'IsActive', N'MaxQuantity', N'MinQuantity', N'Name', N'Server', N'ServiceCategoryId', N'Slug', N'Unit', N'VideoUrl') AND [object_id] = OBJECT_ID(N'[Services]'))
    SET IDENTITY_INSERT [Services] ON;
INSERT INTO [Services] ([Id], [BasePrice], [CreatedAt], [Description], [DetailContent], [DisplayOrder], [IsActive], [MaxQuantity], [MinQuantity], [Name], [Server], [ServiceCategoryId], [Slug], [Unit], [VideoUrl])
VALUES (1, 30.0, '2025-12-27T16:52:17.1945709Z', N'Like bất kì bài viết công khai nào với chi phí cực rẻ', NULL, 1, CAST(1 AS bit), NULL, 1, N'Tăng Like bài viết FB', NULL, 1, NULL, N'đ', NULL),
(2, 300.0, '2025-12-27T16:52:17.1945721Z', N'Bài viết bạn tiếp cận được nhiều người hơn', NULL, 2, CAST(1 AS bit), NULL, 1, N'Tăng share bài viết FB', NULL, 1, NULL, N'đ', NULL),
(3, 250.0, '2025-12-27T16:52:17.1945723Z', N'Seeding bán hàng, tăng độ uy tín cho bài viết', NULL, 3, CAST(1 AS bit), NULL, 1, N'Tăng Comment FB', NULL, 1, NULL, N'đ', NULL),
(4, 40.0, '2025-12-27T16:52:17.1945725Z', N'Hack like cmt cho các cuộc thi ảnh...', NULL, 4, CAST(1 AS bit), NULL, 1, N'Tăng like cho Bình luận', NULL, 1, NULL, N'đ', NULL),
(5, 2.0, '2025-12-27T16:52:17.1945727Z', N'Hàng ngàn người xem liveStream tạo hiệu ứng', NULL, 5, CAST(1 AS bit), NULL, 1, N'Tăng mắt LiveStream', NULL, 1, NULL, N'đ', NULL),
(6, 50.0, '2025-12-27T16:52:17.1945729Z', N'Tăng độ uy tín cho nick cá nhân', NULL, 6, CAST(1 AS bit), NULL, 1, N'Tăng Follow FB cá nhân', NULL, 1, NULL, N'đ', NULL),
(7, 50.0, '2025-12-27T16:52:17.1945731Z', N'Tăng độ uy tín cho Shop, tăng tỉ lệ chốt đơn', NULL, 7, CAST(1 AS bit), NULL, 1, N'Tăng like, follow Fanpage', NULL, 1, NULL, N'đ', NULL),
(8, 50.0, '2025-12-27T16:52:17.1945733Z', N'Tăng nhiều thành viên đẩy mạnh thương hiệu', NULL, 8, CAST(1 AS bit), NULL, 1, N'Tăng member Group', NULL, 1, NULL, N'đ', NULL),
(9, 10.0, '2025-12-27T16:52:17.1945734Z', N'Thêm hàng ngàn lượt xem cho video', NULL, 9, CAST(1 AS bit), NULL, 1, N'Tăng view Video FB', NULL, 1, NULL, N'đ', NULL),
(10, 1000.0, '2025-12-27T16:52:17.1945740Z', N'Tăng đánh giá, tăng uy tín cho fanpage', NULL, 10, CAST(1 AS bit), NULL, 1, N'Tăng đánh giá Fanpage', NULL, 1, NULL, N'đ', NULL),
(11, 12.0, '2025-12-27T16:52:17.1945741Z', N'Viplike - cài một lần sử dụng 1 tháng', NULL, 11, CAST(1 AS bit), NULL, 1, N'VipLike - Like tháng', NULL, 1, NULL, N'đ', NULL),
(12, 20.0, '2025-12-27T16:52:17.1945743Z', N'Thêm hàng ngàn lượt xem cho Story của bạn', NULL, 12, CAST(1 AS bit), NULL, 1, N'Tăng view Story', NULL, 1, NULL, N'đ', NULL),
(13, 0.0, '2025-12-27T16:52:17.1945744Z', N'Dịch vụ lên tích xanh Facebook cá nhân', NULL, 13, CAST(1 AS bit), NULL, 1, N'Lên tích xanh FB', NULL, 1, NULL, N'đ', NULL),
(14, 30.0, '2025-12-27T16:52:17.1945746Z', N'Càng nhiều tim, càng vui', NULL, 1, CAST(1 AS bit), NULL, 1, N'Tăng like, tim Tiktok', NULL, 2, NULL, N'đ', NULL),
(15, 60.0, '2025-12-27T16:52:17.1945748Z', N'Follow tăng độ trust cho nick cá nhân', NULL, 2, CAST(1 AS bit), NULL, 1, N'Tăng Follow Tiktok', NULL, 2, NULL, N'đ', NULL),
(16, 6.0, '2025-12-27T16:52:17.1945750Z', N'Tăng mắt tiktok tạo hiệu ứng tuyệt vời', NULL, 3, CAST(1 AS bit), NULL, 1, N'Tăng mắt live Tiktok', NULL, 2, NULL, N'đ', NULL),
(17, 1.0, '2025-12-27T16:52:17.1945752Z', N'Idol Tiktok triệu view thật đơn giản', NULL, 4, CAST(1 AS bit), NULL, 1, N'Tăng view Tiktok', NULL, 2, NULL, N'đ', NULL),
(18, 300.0, '2025-12-27T16:52:17.1945754Z', N'Càng nhiều comment, càng nhiều tương tác', NULL, 5, CAST(1 AS bit), NULL, 1, N'Tăng comment Tiktok', NULL, 2, NULL, N'đ', NULL),
(19, 20.0, '2025-12-27T16:52:17.1945756Z', N'Follow tăng độ trust cho nick cá nhân', NULL, 6, CAST(1 AS bit), NULL, 1, N'Tăng Save Tiktok', NULL, 2, NULL, N'đ', NULL),
(20, 30.0, '2025-12-27T16:52:17.1945757Z', N'Tăng độ trust tin tưởng cho nick cá nhân', NULL, 7, CAST(1 AS bit), NULL, 1, N'Tăng Share Tiktok', NULL, 2, NULL, N'đ', NULL),
(21, 95.0, '2025-12-27T16:52:17.1945759Z', N'Follow tăng độ trust cho nick cá nhân', NULL, 1, CAST(1 AS bit), NULL, 1, N'Tăng Follow Instagram', NULL, 3, NULL, N'đ', NULL),
(22, 3.0, '2025-12-27T16:52:17.1945760Z', N'View instagram với chi phí cực rẻ', NULL, 2, CAST(1 AS bit), NULL, 1, N'Tăng view Instagram', NULL, 3, NULL, N'đ', NULL),
(23, 40.0, '2025-12-27T16:52:17.1945764Z', N'Like instagram với chi phí cực rẻ', NULL, 3, CAST(1 AS bit), NULL, 1, N'Tăng like, tim Instagram', NULL, 3, NULL, N'đ', NULL),
(24, 300.0, '2025-12-27T16:52:17.1945765Z', N'Seeding bán hàng, tăng độ uy tín cho bài viết', NULL, 4, CAST(1 AS bit), NULL, 1, N'Tăng comment Instagram', NULL, 3, NULL, N'đ', NULL),
(25, 50.0, '2025-12-27T16:52:17.1945766Z', N'Viplike Instagram - cài một lần sử dụng 1 tháng', NULL, 5, CAST(1 AS bit), NULL, 1, N'Viplike Ins - gói tháng', NULL, 3, NULL, N'đ', NULL),
(26, 300000.0, '2025-12-27T16:52:17.1945768Z', N'Dịch vụ Nâng cấp tài khoản Youtube Premium giá rẻ tốt nhất', NULL, 1, CAST(1 AS bit), NULL, 1, N'Youtube Premium', NULL, 4, NULL, N'đ', NULL),
(27, 50.0, '2025-12-27T16:52:17.1945769Z', N'Tăng hàng ngàn lượt xem Youtube 1 cú Click', NULL, 2, CAST(1 AS bit), NULL, 1, N'Tăng view, giờ xem YT', NULL, 4, NULL, N'đ', NULL),
(28, 50.0, '2025-12-27T16:52:17.1945771Z', N'Tăng hàng ngàn lượt like Youtube, kênh chất hơn', NULL, 3, CAST(1 AS bit), NULL, 1, N'Tăng Like Youtube', NULL, 4, NULL, N'đ', NULL),
(29, 3.0, '2025-12-27T16:52:17.1945772Z', N'Hack mắt liveStream youtube', NULL, 4, CAST(1 AS bit), NULL, 1, N'Tăng mắt LiveStream YT', NULL, 4, NULL, N'đ', NULL),
(30, 500.0, '2025-12-27T16:52:17.1945774Z', N'Tăng follow, sub cho kênh Youtube', NULL, 5, CAST(1 AS bit), NULL, 1, N'Tăng Sub Youtube', NULL, 4, NULL, N'đ', NULL),
(31, 200.0, '2025-12-27T16:52:17.1945775Z', N'Tăng comment bình luận cho youtube, seeding video', NULL, 6, CAST(1 AS bit), NULL, 1, N'Tăng comment Youtube', NULL, 4, NULL, N'đ', NULL),
(32, 16000.0, '2025-12-27T16:52:17.1945777Z', N'Tăng độ uy tín, bán hàng dễ dàng hơn', NULL, 7, CAST(1 AS bit), NULL, 1, N'Tăng đánh giá GG maps', NULL, 4, NULL, N'đ', NULL),
(33, 60.0, '2025-12-27T16:52:17.1945778Z', N'Tăng like sản phẩm shopee, tăng vị trí tìm kiếm', NULL, 1, CAST(1 AS bit), NULL, 1, N'Tăng like Shopee', NULL, 5, NULL, N'đ', NULL),
(34, 90.0, '2025-12-27T16:52:17.1945798Z', N'Follow shopee bán hàng nhanh hơn', NULL, 2, CAST(1 AS bit), NULL, 1, N'Tăng Follow Shopee', NULL, 5, NULL, N'đ', NULL),
(35, 60.0, '2025-12-27T16:52:17.1945800Z', N'Tăng like Twitter', NULL, 1, CAST(1 AS bit), NULL, 1, N'Tăng like Twitter', NULL, 6, NULL, N'đ', NULL),
(36, 120.0, '2025-12-27T16:52:17.1945801Z', N'Tăng Follow Twitter', NULL, 2, CAST(1 AS bit), NULL, 1, N'Follow Twitter', NULL, 6, NULL, N'đ', NULL),
(37, 0.0, '2025-12-27T16:52:17.1945803Z', N'Tăng member cho group/chanel Telegram', NULL, 3, CAST(1 AS bit), NULL, 1, N'Member/Sub Telegram', NULL, 6, NULL, N'đ', NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BasePrice', N'CreatedAt', N'Description', N'DetailContent', N'DisplayOrder', N'IsActive', N'MaxQuantity', N'MinQuantity', N'Name', N'Server', N'ServiceCategoryId', N'Slug', N'Unit', N'VideoUrl') AND [object_id] = OBJECT_ID(N'[Services]'))
    SET IDENTITY_INSERT [Services] OFF;
GO

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
GO

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
GO

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
GO

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO

CREATE INDEX [IX_Orders_ServiceId] ON [Orders] ([ServiceId]);
GO

CREATE INDEX [IX_Orders_UserId] ON [Orders] ([UserId]);
GO

CREATE UNIQUE INDEX [IX_Prices_ServiceId_UserLevel] ON [Prices] ([ServiceId], [UserLevel]);
GO

CREATE INDEX [IX_Services_ServiceCategoryId] ON [Services] ([ServiceCategoryId]);
GO

CREATE INDEX [IX_Transactions_UserId] ON [Transactions] ([UserId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251227165217_InitialCreate', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Transactions] ADD [Bank] nvarchar(max) NULL;
GO

ALTER TABLE [Transactions] ADD [ConfirmedAt] datetime2 NULL;
GO

ALTER TABLE [Transactions] ADD [ConfirmedBy] nvarchar(max) NULL;
GO

ALTER TABLE [Transactions] ADD [ReferenceCode] nvarchar(450) NULL;
GO

ALTER TABLE [AspNetUsers] ADD [PaymentAccountName] nvarchar(max) NULL;
GO

ALTER TABLE [AspNetUsers] ADD [PaymentAccountNumber] nvarchar(450) NULL;
GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147146Z'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147171Z'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147175Z'
WHERE [Id] = 3;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147177Z'
WHERE [Id] = 4;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147180Z'
WHERE [Id] = 5;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147185Z'
WHERE [Id] = 6;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147187Z'
WHERE [Id] = 7;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147190Z'
WHERE [Id] = 8;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147193Z'
WHERE [Id] = 9;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147198Z'
WHERE [Id] = 10;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147200Z'
WHERE [Id] = 11;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147203Z'
WHERE [Id] = 12;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147206Z'
WHERE [Id] = 13;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147209Z'
WHERE [Id] = 14;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147213Z'
WHERE [Id] = 15;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147215Z'
WHERE [Id] = 16;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147218Z'
WHERE [Id] = 17;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147222Z'
WHERE [Id] = 18;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147225Z'
WHERE [Id] = 19;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147227Z'
WHERE [Id] = 20;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147230Z'
WHERE [Id] = 21;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147233Z'
WHERE [Id] = 22;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147279Z'
WHERE [Id] = 23;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147287Z'
WHERE [Id] = 24;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147289Z'
WHERE [Id] = 25;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147292Z'
WHERE [Id] = 26;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147295Z'
WHERE [Id] = 27;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147298Z'
WHERE [Id] = 28;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147300Z'
WHERE [Id] = 29;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147303Z'
WHERE [Id] = 30;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147306Z'
WHERE [Id] = 31;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147308Z'
WHERE [Id] = 32;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147311Z'
WHERE [Id] = 33;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147315Z'
WHERE [Id] = 34;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147319Z'
WHERE [Id] = 35;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147326Z'
WHERE [Id] = 36;
SELECT @@ROWCOUNT;

GO

UPDATE [Services] SET [CreatedAt] = '2025-12-27T19:06:20.0147328Z'
WHERE [Id] = 37;
SELECT @@ROWCOUNT;

GO

CREATE UNIQUE INDEX [IX_Transactions_ReferenceCode] ON [Transactions] ([ReferenceCode]) WHERE [ReferenceCode] IS NOT NULL;
GO

CREATE UNIQUE INDEX [IX_AspNetUsers_PaymentAccountNumber] ON [AspNetUsers] ([PaymentAccountNumber]) WHERE [PaymentAccountNumber] IS NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251227190621_AddPaymentInfoToUserAndTransaction', N'8.0.0');
GO

COMMIT;
GO

