using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V_1007 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JpPurchaseNumber",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JpSellFactorNumber",
                schema: "dbo",
                table: "tblSellFactor",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblStoreHouseReceipt_JpPurchaseId",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                column: "JpPurchaseId",
                unique: true,
                filter: "[IsDeleted] = 0 AND [JpPurchaseId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tblStoreHouseReceipt_JpPurchaseNumber",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                column: "JpPurchaseNumber",
                unique: true,
                filter: "[IsDeleted] = 0 AND [JpPurchaseNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tblSellFactor_JpSellFactorNumber",
                schema: "dbo",
                table: "tblSellFactor",
                column: "JpSellFactorNumber",
                unique: true,
                filter: "[IsDeleted] = 0 AND [JpSellFactorNumber] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tblStoreHouseReceipt_JpPurchaseId",
                schema: "dbo",
                table: "tblStoreHouseReceipt");

            migrationBuilder.DropIndex(
                name: "IX_tblStoreHouseReceipt_JpPurchaseNumber",
                schema: "dbo",
                table: "tblStoreHouseReceipt");

            migrationBuilder.DropIndex(
                name: "IX_tblSellFactor_JpSellFactorNumber",
                schema: "dbo",
                table: "tblSellFactor");

            migrationBuilder.DropColumn(
                name: "JpPurchaseNumber",
                schema: "dbo",
                table: "tblStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "JpSellFactorNumber",
                schema: "dbo",
                table: "tblSellFactor");
        }
    }
}
