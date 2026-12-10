using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Farsight.infrastructure.Migrations.TenantCRMDb
{
    /// <inheritdoc />
    public partial class AddBusinessActionApprovalFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApprovedByUserId",
                table: "BusinessActions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "BusinessActions",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "BusinessActions");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "BusinessActions");
        }
    }
}
