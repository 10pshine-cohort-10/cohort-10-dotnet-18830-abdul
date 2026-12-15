using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskManagement.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261212075946_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Tasks",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CategoryId = table.Column<int>(type: "int", nullable: true),
                AssignedToUserId = table.Column<int>(type: "int", nullable: true),
                CreatedByUserId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tasks", x => x.Id);
                table.ForeignKey(
                    name: "FK_Tasks_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Tasks_Users_AssignedToUserId",
                    column: x => x.AssignedToUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Tasks_Users_CreatedByUserId",
                    column: x => x.CreatedByUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "Categories",
            columns: new[] { "Id", "Description", "Name" },
            values: new object[,]
            {
                { 1, "Office aur project ke kaam", "Work" },
                { 2, "Zaati kaam", "Personal" },
                { 3, "Parhai aur seekhna", "Study" }
            });

        migrationBuilder.InsertData(
            table: "Users",
            columns: new[] { "Id", "CreatedAt", "Email", "FullName", "PasswordHash", "Role" },
            values: new object[,]
            {
                { 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@taskmanager.com", "System Admin", "$2a$11$ZH5ks8Ju9ol2WCEGAU1l0uHibwFJrAxeoG2TmXWJkSU5l4JlX/Fa.", "Admin" },
                { 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "user@taskmanager.com", "Demo User", "$2a$11$zatyWJ097w8NmeST3Hww4.PsjrD1ufmSmknbVTqXvUazVCcFx6TBC", "User" }
            });

        migrationBuilder.InsertData(
            table: "Tasks",
            columns: new[] { "Id", "AssignedToUserId", "CategoryId", "CreatedAt", "CreatedByUserId", "Description", "DueDate", "Priority", "Status", "Title", "UpdatedAt" },
            values: new object[,]
            {
                { 1, 2, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Layered solution banana aur Git initialize karna", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), "High", "Completed", "Setup project structure", null },
                { 2, 2, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Users, Tasks aur Categories tables", new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Utc), "High", "InProgress", "Design database schema", null },
                { 3, 2, 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Components, props aur state", new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Medium", "Pending", "Learn React basics", null }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Categories_Name",
            table: "Categories",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Tasks_AssignedToUserId",
            table: "Tasks",
            column: "AssignedToUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Tasks_CategoryId",
            table: "Tasks",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Tasks_CreatedByUserId",
            table: "Tasks",
            column: "CreatedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Tasks");

        migrationBuilder.DropTable(
            name: "Categories");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
