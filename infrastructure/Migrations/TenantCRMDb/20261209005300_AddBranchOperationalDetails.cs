using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Farsight.infrastructure.Migrations.TenantCRMDb
{
    /// <inheritdoc />
    public partial class AddBranchOperationalDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Branches",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClosingTime",
                table: "Branches",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Branches",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "OffersDelivery",
                table: "Branches",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "OffersDineIn",
                table: "Branches",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "OffersTakeOut",
                table: "Branches",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OpeningTime",
                table: "Branches",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "ClosingTime",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "OffersDelivery",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "OffersDineIn",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "OffersTakeOut",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "OpeningTime",
                table: "Branches");
        }
    }
}
