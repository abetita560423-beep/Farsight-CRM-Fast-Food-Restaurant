using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Farsight.infrastructure.Migrations.TenantCRMDb
{
    /// <inheritdoc />
    public partial class AddRetentionPromotionsAndOrderLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "FixedPrice",
                table: "Promotions",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetSegment",
                table: "Promotions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LoyaltyPoints",
                table: "Customers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountAmount",
                table: "CustomerOrders",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "PromotionId",
                table: "CustomerOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PromotionId",
                table: "BusinessActions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetCustomerIds",
                table: "BusinessActions",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PromotionItems",
                columns: table => new
                {
                    PromotionItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PromotionId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionItems", x => x.PromotionItemId);
                    table.ForeignKey(
                        name: "FK_PromotionItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PromotionItems_Promotions_PromotionId",
                        column: x => x.PromotionId,
                        principalTable: "Promotions",
                        principalColumn: "PromotionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerOrders_PromotionId",
                table: "CustomerOrders",
                column: "PromotionId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessActions_PromotionId",
                table: "BusinessActions",
                column: "PromotionId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionItems_ProductId",
                table: "PromotionItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionItems_PromotionId_ProductId",
                table: "PromotionItems",
                columns: new[] { "PromotionId", "ProductId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BusinessActions_Promotions_PromotionId",
                table: "BusinessActions",
                column: "PromotionId",
                principalTable: "Promotions",
                principalColumn: "PromotionId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerOrders_Promotions_PromotionId",
                table: "CustomerOrders",
                column: "PromotionId",
                principalTable: "Promotions",
                principalColumn: "PromotionId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BusinessActions_Promotions_PromotionId",
                table: "BusinessActions");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerOrders_Promotions_PromotionId",
                table: "CustomerOrders");

            migrationBuilder.DropTable(
                name: "PromotionItems");

            migrationBuilder.DropIndex(
                name: "IX_CustomerOrders_PromotionId",
                table: "CustomerOrders");

            migrationBuilder.DropIndex(
                name: "IX_BusinessActions_PromotionId",
                table: "BusinessActions");

            migrationBuilder.DropColumn(
                name: "FixedPrice",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "TargetSegment",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "LoyaltyPoints",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "DiscountAmount",
                table: "CustomerOrders");

            migrationBuilder.DropColumn(
                name: "PromotionId",
                table: "CustomerOrders");

            migrationBuilder.DropColumn(
                name: "PromotionId",
                table: "BusinessActions");

            migrationBuilder.DropColumn(
                name: "TargetCustomerIds",
                table: "BusinessActions");
        }
    }
}
