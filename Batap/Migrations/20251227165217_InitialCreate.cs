using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Batap.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Balance = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    UserLevel = table.Column<int>(type: "int", nullable: false),
                    TotalDeposit = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServiceCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BalanceBefore = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BalanceAfter = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transactions_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceCategoryId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BasePrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MinQuantity = table.Column<int>(type: "int", nullable: false),
                    MaxQuantity = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    Server = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DetailContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Services_ServiceCategories_ServiceCategoryId",
                        column: x => x.ServiceCategoryId,
                        principalTable: "ServiceCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    TargetUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrderId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Prices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    UserLevel = table.Column<int>(type: "int", nullable: false),
                    PricePerUnit = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prices_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ServiceCategories",
                columns: new[] { "Id", "Description", "DisplayOrder", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "Dịch vụ Facebook", 1, true, "Facebook" },
                    { 2, "Dịch vụ Tiktok", 2, true, "Tiktok" },
                    { 3, "Dịch vụ Instagram", 3, true, "Instagram" },
                    { 4, "Dịch vụ Youtube, Google", 4, true, "Youtube, Google" },
                    { 5, "Dịch vụ Shopee", 5, true, "Shopee" },
                    { 6, "Dịch vụ Telegram, Twitter", 6, true, "Telegram, Twitter" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "BasePrice", "CreatedAt", "Description", "DetailContent", "DisplayOrder", "IsActive", "MaxQuantity", "MinQuantity", "Name", "Server", "ServiceCategoryId", "Slug", "Unit", "VideoUrl" },
                values: new object[,]
                {
                    { 1, 30m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5709), "Like bất kì bài viết công khai nào với chi phí cực rẻ", null, 1, true, null, 1, "Tăng Like bài viết FB", null, 1, null, "đ", null },
                    { 2, 300m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5721), "Bài viết bạn tiếp cận được nhiều người hơn", null, 2, true, null, 1, "Tăng share bài viết FB", null, 1, null, "đ", null },
                    { 3, 250m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5723), "Seeding bán hàng, tăng độ uy tín cho bài viết", null, 3, true, null, 1, "Tăng Comment FB", null, 1, null, "đ", null },
                    { 4, 40m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5725), "Hack like cmt cho các cuộc thi ảnh...", null, 4, true, null, 1, "Tăng like cho Bình luận", null, 1, null, "đ", null },
                    { 5, 2m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5727), "Hàng ngàn người xem liveStream tạo hiệu ứng", null, 5, true, null, 1, "Tăng mắt LiveStream", null, 1, null, "đ", null },
                    { 6, 50m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5729), "Tăng độ uy tín cho nick cá nhân", null, 6, true, null, 1, "Tăng Follow FB cá nhân", null, 1, null, "đ", null },
                    { 7, 50m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5731), "Tăng độ uy tín cho Shop, tăng tỉ lệ chốt đơn", null, 7, true, null, 1, "Tăng like, follow Fanpage", null, 1, null, "đ", null },
                    { 8, 50m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5733), "Tăng nhiều thành viên đẩy mạnh thương hiệu", null, 8, true, null, 1, "Tăng member Group", null, 1, null, "đ", null },
                    { 9, 10m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5734), "Thêm hàng ngàn lượt xem cho video", null, 9, true, null, 1, "Tăng view Video FB", null, 1, null, "đ", null },
                    { 10, 1000m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5740), "Tăng đánh giá, tăng uy tín cho fanpage", null, 10, true, null, 1, "Tăng đánh giá Fanpage", null, 1, null, "đ", null },
                    { 11, 12m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5741), "Viplike - cài một lần sử dụng 1 tháng", null, 11, true, null, 1, "VipLike - Like tháng", null, 1, null, "đ", null },
                    { 12, 20m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5743), "Thêm hàng ngàn lượt xem cho Story của bạn", null, 12, true, null, 1, "Tăng view Story", null, 1, null, "đ", null },
                    { 13, 0m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5744), "Dịch vụ lên tích xanh Facebook cá nhân", null, 13, true, null, 1, "Lên tích xanh FB", null, 1, null, "đ", null },
                    { 14, 30m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5746), "Càng nhiều tim, càng vui", null, 1, true, null, 1, "Tăng like, tim Tiktok", null, 2, null, "đ", null },
                    { 15, 60m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5748), "Follow tăng độ trust cho nick cá nhân", null, 2, true, null, 1, "Tăng Follow Tiktok", null, 2, null, "đ", null },
                    { 16, 6m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5750), "Tăng mắt tiktok tạo hiệu ứng tuyệt vời", null, 3, true, null, 1, "Tăng mắt live Tiktok", null, 2, null, "đ", null },
                    { 17, 1m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5752), "Idol Tiktok triệu view thật đơn giản", null, 4, true, null, 1, "Tăng view Tiktok", null, 2, null, "đ", null },
                    { 18, 300m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5754), "Càng nhiều comment, càng nhiều tương tác", null, 5, true, null, 1, "Tăng comment Tiktok", null, 2, null, "đ", null },
                    { 19, 20m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5756), "Follow tăng độ trust cho nick cá nhân", null, 6, true, null, 1, "Tăng Save Tiktok", null, 2, null, "đ", null },
                    { 20, 30m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5757), "Tăng độ trust tin tưởng cho nick cá nhân", null, 7, true, null, 1, "Tăng Share Tiktok", null, 2, null, "đ", null },
                    { 21, 95m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5759), "Follow tăng độ trust cho nick cá nhân", null, 1, true, null, 1, "Tăng Follow Instagram", null, 3, null, "đ", null },
                    { 22, 3m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5760), "View instagram với chi phí cực rẻ", null, 2, true, null, 1, "Tăng view Instagram", null, 3, null, "đ", null },
                    { 23, 40m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5764), "Like instagram với chi phí cực rẻ", null, 3, true, null, 1, "Tăng like, tim Instagram", null, 3, null, "đ", null },
                    { 24, 300m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5765), "Seeding bán hàng, tăng độ uy tín cho bài viết", null, 4, true, null, 1, "Tăng comment Instagram", null, 3, null, "đ", null },
                    { 25, 50m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5766), "Viplike Instagram - cài một lần sử dụng 1 tháng", null, 5, true, null, 1, "Viplike Ins - gói tháng", null, 3, null, "đ", null },
                    { 26, 300000m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5768), "Dịch vụ Nâng cấp tài khoản Youtube Premium giá rẻ tốt nhất", null, 1, true, null, 1, "Youtube Premium", null, 4, null, "đ", null },
                    { 27, 50m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5769), "Tăng hàng ngàn lượt xem Youtube 1 cú Click", null, 2, true, null, 1, "Tăng view, giờ xem YT", null, 4, null, "đ", null },
                    { 28, 50m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5771), "Tăng hàng ngàn lượt like Youtube, kênh chất hơn", null, 3, true, null, 1, "Tăng Like Youtube", null, 4, null, "đ", null },
                    { 29, 3m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5772), "Hack mắt liveStream youtube", null, 4, true, null, 1, "Tăng mắt LiveStream YT", null, 4, null, "đ", null },
                    { 30, 500m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5774), "Tăng follow, sub cho kênh Youtube", null, 5, true, null, 1, "Tăng Sub Youtube", null, 4, null, "đ", null },
                    { 31, 200m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5775), "Tăng comment bình luận cho youtube, seeding video", null, 6, true, null, 1, "Tăng comment Youtube", null, 4, null, "đ", null },
                    { 32, 16000m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5777), "Tăng độ uy tín, bán hàng dễ dàng hơn", null, 7, true, null, 1, "Tăng đánh giá GG maps", null, 4, null, "đ", null },
                    { 33, 60m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5778), "Tăng like sản phẩm shopee, tăng vị trí tìm kiếm", null, 1, true, null, 1, "Tăng like Shopee", null, 5, null, "đ", null },
                    { 34, 90m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5798), "Follow shopee bán hàng nhanh hơn", null, 2, true, null, 1, "Tăng Follow Shopee", null, 5, null, "đ", null },
                    { 35, 60m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5800), "Tăng like Twitter", null, 1, true, null, 1, "Tăng like Twitter", null, 6, null, "đ", null },
                    { 36, 120m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5801), "Tăng Follow Twitter", null, 2, true, null, 1, "Follow Twitter", null, 6, null, "đ", null },
                    { 37, 0m, new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5803), "Tăng member cho group/chanel Telegram", null, 3, true, null, 1, "Member/Sub Telegram", null, 6, null, "đ", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ServiceId",
                table: "Orders",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Prices_ServiceId_UserLevel",
                table: "Prices",
                columns: new[] { "ServiceId", "UserLevel" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Services_ServiceCategoryId",
                table: "Services",
                column: "ServiceCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_UserId",
                table: "Transactions",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Prices");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "ServiceCategories");
        }
    }
}
