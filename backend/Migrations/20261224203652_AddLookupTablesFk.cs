using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddLookupTablesFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.DropCheckConstraint(
                name: "license_requests_status_check",
                table: "license_requests");

            migrationBuilder.CreateTable(
                name: "request_statuses",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name_ru = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_request_statuses", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name_ru = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.code);
                });

            migrationBuilder.InsertData(
                table: "request_statuses",
                columns: new[] { "code", "name_ru" },
                values: new object[,]
                {
                    { "Cancelled", "Отменена" },
                    { "Closed", "Закрыта" },
                    { "InProgress", "В работе" },
                    { "New", "Новая" }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "code", "name_ru" },
                values: new object[,]
                {
                    { "Manager", "Руководитель" },
                    { "SoftwareAdmin", "Администратор ПО" },
                    { "Teacher", "Преподаватель" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_users_role",
                table: "users",
                column: "role");

            migrationBuilder.AddForeignKey(
                name: "FK_license_requests_request_statuses_status",
                table: "license_requests",
                column: "status",
                principalTable: "request_statuses",
                principalColumn: "code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_users_roles_role",
                table: "users",
                column: "role",
                principalTable: "roles",
                principalColumn: "code",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_license_requests_request_statuses_status",
                table: "license_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_users_roles_role",
                table: "users");

            migrationBuilder.DropTable(
                name: "request_statuses");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropIndex(
                name: "IX_users_role",
                table: "users");

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "role IN ('Teacher', 'SoftwareAdmin', 'Manager')");

            migrationBuilder.AddCheckConstraint(
                name: "license_requests_status_check",
                table: "license_requests",
                sql: "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
        }
    }
}
