using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Farsight.infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeBranchAndMustChangePassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BranchId",
                table: "AppUsers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BranchName",
                table: "AppUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "MustChangePassword",
                table: "AppUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "BranchId", "BranchName", "MustChangePassword" },
                values: new object[] { null, null, false });

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "BranchId", "BranchName", "MustChangePassword" },
                values: new object[] { null, null, false });

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "BranchId", "BranchName", "MustChangePassword" },
                values: new object[] { null, null, false });

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "BranchId", "BranchName", "MustChangePassword" },
                values: new object[] { null, null, false });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "AppUsers");

            migrationBuilder.DropColumn(
                name: "BranchName",
                table: "AppUsers");

            migrationBuilder.DropColumn(
                name: "MustChangePassword",
                table: "AppUsers");
        }
    }
}
