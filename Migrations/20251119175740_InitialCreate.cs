using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HallOfFame.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Persons",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    DisplayName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Level = table.Column<byte>(type: "INTEGER", nullable: false),
                    PersonId = table.Column<long>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Skills_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Persons",
                columns: new[] { "Id", "CreatedAt", "DisplayName", "IsActive", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4891), "Ivan Petrov", true, "Иван Петров", new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4892) },
                    { 2L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4894), "Maria Sidorova", true, "Мария Сидорова", new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4894) }
                });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "CreatedAt", "Level", "Name", "PersonId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4898), (byte)9, "C#", 1L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4898) },
                    { 2L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4900), (byte)8, "ASP.NET Core", 1L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4900) },
                    { 3L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4902), (byte)7, "SQL Server", 1L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4903) },
                    { 4L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4904), (byte)8, "TypeScript", 2L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4904) },
                    { 5L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4906), (byte)9, "React", 2L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4906) },
                    { 6L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4908), (byte)7, "Node.js", 2L, new DateTime(2025, 11, 19, 17, 57, 39, 989, DateTimeKind.Utc).AddTicks(4908) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Skills_PersonId",
                table: "Skills",
                column: "PersonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "Persons");
        }
    }
}
