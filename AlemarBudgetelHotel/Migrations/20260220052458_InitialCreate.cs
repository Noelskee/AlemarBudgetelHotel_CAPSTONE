using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AlemarBudgetelHotel.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    AdminId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.AdminId);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    LogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LogType = table.Column<int>(type: "int", nullable: false),
                    UserType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Username = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Details = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.LogId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    RoomId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Price3Hours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price12Hours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price24Hours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Floor = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.RoomId);
                });

            migrationBuilder.CreateTable(
                name: "Staffs",
                columns: table => new
                {
                    StaffId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staffs", x => x.StaffId);
                });

            migrationBuilder.CreateTable(
                name: "HousekeepingTasks",
                columns: table => new
                {
                    TaskId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    TaskDescription = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    AssignedToAdminId = table.Column<int>(type: "int", nullable: true),
                    ScheduledDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByAdminId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HousekeepingTasks", x => x.TaskId);
                    table.ForeignKey(
                        name: "FK_HousekeepingTasks_Admins_AssignedToAdminId",
                        column: x => x.AssignedToAdminId,
                        principalTable: "Admins",
                        principalColumn: "AdminId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HousekeepingTasks_Admins_CreatedByAdminId",
                        column: x => x.CreatedByAdminId,
                        principalTable: "Admins",
                        principalColumn: "AdminId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HousekeepingTasks_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "RoomId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    ReservationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    CheckInDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckOutDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    NumberOfGuests = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SpecialRequests = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckedInByAdminId = table.Column<int>(type: "int", nullable: true),
                    ActualCheckInTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckedOutByAdminId = table.Column<int>(type: "int", nullable: true),
                    ActualCheckOutTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.ReservationId);
                    table.ForeignKey(
                        name: "FK_Reservations_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "RoomId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    PaymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservationId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TransactionReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GCashReferenceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GCashPhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PaymentProof = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.PaymentId);
                    table.ForeignKey(
                        name: "FK_Payments_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalTable: "Reservations",
                        principalColumn: "ReservationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "AdminId", "CreatedAt", "Email", "FullName", "IsActive", "LastLoginAt", "PasswordHash", "PhoneNumber", "Role", "Username" },
                values: new object[] { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@alemarbudgetel.com", "System Administrator", true, null, "YIGv8tVy5cQuP5QmRoAhZCBD7/Jv5dNWXLYB6m9GWp0rKzMm3VHg/NgJZfAs7RLJ", "09123456789", "SuperAdmin", "admin" });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "RoomId", "Capacity", "CreatedAt", "Description", "Floor", "ImageUrl", "Price12Hours", "Price24Hours", "Price3Hours", "RoomNumber", "Status", "Type", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cozy single room with city view", 1, "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=800&q=85", 800m, 1200m, 300m, "101", 0, 0, null },
                    { 2, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cozy single room with city view", 1, "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=800&q=85", 800m, 1200m, 300m, "102", 0, 0, null },
                    { 3, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cozy single room with city view", 1, "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=800&q=85", 800m, 1200m, 300m, "103", 0, 0, null },
                    { 4, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cozy single room with garden view", 1, "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=800&q=85", 800m, 1200m, 300m, "104", 0, 0, null },
                    { 5, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cozy single room with garden view", 1, "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=800&q=85", 800m, 1200m, 300m, "105", 0, 0, null },
                    { 6, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cozy single room with garden view", 1, "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=800&q=85", 800m, 1200m, 300m, "106", 0, 0, null },
                    { 7, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cozy single room, quiet corner unit", 1, "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=800&q=85", 800m, 1200m, 300m, "107", 0, 0, null },
                    { 8, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cozy single room, quiet corner unit", 1, "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=800&q=85", 800m, 1200m, 300m, "108", 0, 0, null },
                    { 9, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cozy single room, quiet corner unit", 1, "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=800&q=85", 800m, 1200m, 300m, "109", 0, 0, null },
                    { 10, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cozy single room with ensuite bath", 1, "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=800&q=85", 800m, 1200m, 300m, "110", 0, 0, null },
                    { 11, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cozy single room with ensuite bath", 1, "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=800&q=85", 800m, 1200m, 300m, "111", 0, 0, null },
                    { 12, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cozy single room with ensuite bath", 1, "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=800&q=85", 800m, 1200m, 300m, "112", 0, 0, null },
                    { 13, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comfortable double room with city view", 2, "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800&q=85", 1200m, 1800m, 500m, "201", 0, 1, null },
                    { 14, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comfortable double room with city view", 2, "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800&q=85", 1200m, 1800m, 500m, "202", 0, 1, null },
                    { 15, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comfortable double room with city view", 2, "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800&q=85", 1200m, 1800m, 500m, "203", 0, 1, null },
                    { 16, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comfortable double room, garden side", 2, "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800&q=85", 1200m, 1800m, 500m, "204", 0, 1, null },
                    { 17, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comfortable double room, garden side", 2, "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800&q=85", 1200m, 1800m, 500m, "205", 0, 1, null },
                    { 18, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comfortable double room, garden side", 2, "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800&q=85", 1200m, 1800m, 500m, "206", 0, 1, null },
                    { 19, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comfortable double room, corner unit", 2, "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800&q=85", 1200m, 1800m, 500m, "207", 0, 1, null },
                    { 20, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comfortable double room, corner unit", 2, "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800&q=85", 1200m, 1800m, 500m, "208", 0, 1, null },
                    { 21, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comfortable double room, corner unit", 2, "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800&q=85", 1200m, 1800m, 500m, "209", 0, 1, null },
                    { 22, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comfortable double room with balcony", 2, "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800&q=85", 1200m, 1800m, 500m, "210", 0, 1, null },
                    { 23, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comfortable double room with balcony", 2, "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800&q=85", 1200m, 1800m, 500m, "211", 0, 1, null },
                    { 24, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comfortable double room with balcony", 2, "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800&q=85", 1200m, 1800m, 500m, "212", 0, 1, null },
                    { 25, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard room with modern amenities", 3, "https://images.unsplash.com/photo-1505692952047-1a78307da8f2?w=800&q=85", 1800m, 2500m, 700m, "301", 0, 2, null },
                    { 26, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard room with modern amenities", 3, "https://images.unsplash.com/photo-1505692952047-1a78307da8f2?w=800&q=85", 1800m, 2500m, 700m, "302", 0, 2, null },
                    { 27, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard room with modern amenities", 3, "https://images.unsplash.com/photo-1505692952047-1a78307da8f2?w=800&q=85", 1800m, 2500m, 700m, "303", 0, 2, null },
                    { 28, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard room, city-facing windows", 3, "https://images.unsplash.com/photo-1505692952047-1a78307da8f2?w=800&q=85", 1800m, 2500m, 700m, "304", 0, 2, null },
                    { 29, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard room, city-facing windows", 3, "https://images.unsplash.com/photo-1505692952047-1a78307da8f2?w=800&q=85", 1800m, 2500m, 700m, "305", 0, 2, null },
                    { 30, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard room, city-facing windows", 3, "https://images.unsplash.com/photo-1505692952047-1a78307da8f2?w=800&q=85", 1800m, 2500m, 700m, "306", 0, 2, null },
                    { 31, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard room with smart TV & WiFi", 3, "https://images.unsplash.com/photo-1505692952047-1a78307da8f2?w=800&q=85", 1800m, 2500m, 700m, "307", 0, 2, null },
                    { 32, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard room with smart TV & WiFi", 3, "https://images.unsplash.com/photo-1505692952047-1a78307da8f2?w=800&q=85", 1800m, 2500m, 700m, "308", 0, 2, null },
                    { 33, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard room with smart TV & WiFi", 3, "https://images.unsplash.com/photo-1505692952047-1a78307da8f2?w=800&q=85", 1800m, 2500m, 700m, "309", 0, 2, null },
                    { 34, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard room, quiet end unit", 3, "https://images.unsplash.com/photo-1505692952047-1a78307da8f2?w=800&q=85", 1800m, 2500m, 700m, "310", 0, 2, null },
                    { 35, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard room, quiet end unit", 3, "https://images.unsplash.com/photo-1505692952047-1a78307da8f2?w=800&q=85", 1800m, 2500m, 700m, "311", 0, 2, null },
                    { 36, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard room, quiet end unit", 3, "https://images.unsplash.com/photo-1505692952047-1a78307da8f2?w=800&q=85", 1800m, 2500m, 700m, "312", 0, 2, null },
                    { 37, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deluxe room with premium facilities", 4, "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=85", 2500m, 3500m, 1000m, "401", 0, 3, null },
                    { 38, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deluxe room with premium facilities", 4, "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=85", 2500m, 3500m, 1000m, "402", 0, 3, null },
                    { 39, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deluxe room with premium facilities", 4, "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=85", 2500m, 3500m, 1000m, "403", 0, 3, null },
                    { 40, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deluxe room, panoramic city view", 4, "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=85", 2500m, 3500m, 1000m, "404", 0, 3, null },
                    { 41, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deluxe room, panoramic city view", 4, "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=85", 2500m, 3500m, 1000m, "405", 0, 3, null },
                    { 42, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deluxe room, panoramic city view", 4, "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=85", 2500m, 3500m, 1000m, "406", 0, 3, null },
                    { 43, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deluxe room with rain shower & bathtub", 4, "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=85", 2500m, 3500m, 1000m, "407", 0, 3, null },
                    { 44, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deluxe room with rain shower & bathtub", 4, "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=85", 2500m, 3500m, 1000m, "408", 0, 3, null },
                    { 45, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deluxe room with rain shower & bathtub", 4, "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=85", 2500m, 3500m, 1000m, "409", 0, 3, null },
                    { 46, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deluxe corner room, wrap-around view", 4, "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=85", 2500m, 3500m, 1000m, "410", 0, 3, null },
                    { 47, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deluxe corner room, wrap-around view", 4, "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=85", 2500m, 3500m, 1000m, "411", 0, 3, null },
                    { 48, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deluxe corner room, wrap-around view", 4, "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=85", 2500m, 3500m, 1000m, "412", 0, 3, null },
                    { 49, 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super deluxe with luxury amenities", 5, "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=800&q=85", 3500m, 5000m, 1500m, "501", 0, 4, null },
                    { 50, 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super deluxe with luxury amenities", 5, "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=800&q=85", 3500m, 5000m, 1500m, "502", 0, 4, null },
                    { 51, 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super deluxe with luxury amenities", 5, "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=800&q=85", 3500m, 5000m, 1500m, "503", 0, 4, null },
                    { 52, 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super deluxe, floor-to-ceiling windows", 5, "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=800&q=85", 3500m, 5000m, 1500m, "504", 0, 4, null },
                    { 53, 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super deluxe, floor-to-ceiling windows", 5, "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=800&q=85", 3500m, 5000m, 1500m, "505", 0, 4, null },
                    { 54, 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super deluxe, floor-to-ceiling windows", 5, "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=800&q=85", 3500m, 5000m, 1500m, "506", 0, 4, null },
                    { 55, 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super deluxe with private lounge area", 5, "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=800&q=85", 3500m, 5000m, 1500m, "507", 0, 4, null },
                    { 56, 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super deluxe with private lounge area", 5, "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=800&q=85", 3500m, 5000m, 1500m, "508", 0, 4, null },
                    { 57, 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super deluxe with private lounge area", 5, "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=800&q=85", 3500m, 5000m, 1500m, "509", 0, 4, null },
                    { 58, 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super deluxe corner suite", 5, "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=800&q=85", 3500m, 5000m, 1500m, "510", 0, 4, null },
                    { 59, 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Premium super duper suite", 6, "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=85", 5000m, 7000m, 2000m, "601", 0, 5, null },
                    { 60, 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Premium super duper suite", 6, "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=85", 5000m, 7000m, 2000m, "602", 0, 5, null },
                    { 61, 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Premium super duper suite", 6, "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=85", 5000m, 7000m, 2000m, "603", 0, 5, null },
                    { 62, 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super duper suite with skyline view", 6, "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=85", 5000m, 7000m, 2000m, "604", 0, 5, null },
                    { 63, 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super duper suite with skyline view", 6, "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=85", 5000m, 7000m, 2000m, "605", 0, 5, null },
                    { 64, 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super duper suite with skyline view", 6, "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=85", 5000m, 7000m, 2000m, "606", 0, 5, null },
                    { 65, 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super duper suite, jacuzzi & kitchenette", 6, "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=85", 5000m, 7000m, 2000m, "607", 0, 5, null },
                    { 66, 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super duper suite, jacuzzi & kitchenette", 6, "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=85", 5000m, 7000m, 2000m, "608", 0, 5, null },
                    { 67, 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super duper suite, jacuzzi & kitchenette", 6, "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=85", 5000m, 7000m, 2000m, "609", 0, 5, null },
                    { 68, 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super duper presidential corner suite", 6, "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=85", 5000m, 7000m, 2000m, "610", 0, 5, null },
                    { 69, 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super duper presidential corner suite", 6, "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=85", 5000m, 7000m, 2000m, "611", 0, 5, null }
                });

            migrationBuilder.InsertData(
                table: "Staffs",
                columns: new[] { "StaffId", "CreatedAt", "Email", "FullName", "IsActive", "LastLoginAt", "PasswordHash", "PhoneNumber", "Role", "Username" },
                values: new object[] { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "staff@alemarbudgetel.com", "Front Desk Staff", true, null, "LzAq/v8+4XjvJU4ZigHw/ZomW3RUlF4xHjLk8XTKuns=", "09123456780", 2, "staff" });

            migrationBuilder.CreateIndex(
                name: "IX_Admins_Email",
                table: "Admins",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Admins_Username",
                table: "Admins",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingTasks_AssignedToAdminId",
                table: "HousekeepingTasks",
                column: "AssignedToAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingTasks_CreatedByAdminId",
                table: "HousekeepingTasks",
                column: "CreatedByAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingTasks_RoomId",
                table: "HousekeepingTasks",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_ReservationId",
                table: "Payments",
                column: "ReservationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CustomerId",
                table: "Reservations",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_RoomId",
                table: "Reservations",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomNumber",
                table: "Rooms",
                column: "RoomNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_Email",
                table: "Staffs",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_Username",
                table: "Staffs",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "HousekeepingTasks");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Staffs");

            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Rooms");
        }
    }
}
