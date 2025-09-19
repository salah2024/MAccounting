using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V_0203 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_tblProductModelStoreHouseReceipt_JpPurchaseItemId",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                column: "JpPurchaseItemId",
                unique: true,
                filter: "[IsDeleted] = 0 AND [JpPurchaseItemId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tblProductModelStockSellFactor_JpSellFactorItemId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                column: "JpSellFactorItemId",
                unique: true,
                filter: "[IsDeleted] = 0 AND [JpSellFactorItemId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tblProductModelStoreHouseReceipt_JpPurchaseItemId",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.DropIndex(
                name: "IX_tblProductModelStockSellFactor_JpSellFactorItemId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");
        }
    }
}
