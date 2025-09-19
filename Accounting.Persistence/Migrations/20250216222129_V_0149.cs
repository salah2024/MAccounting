using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V_0149 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JpAllData",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JpHashedAllData",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JpPurchaseItemId",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JpAllData",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JpHashedAllData",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JpSellFactorItemId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JpAllData",
                schema: "dbo",
                table: "tblDocumentDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JpHashedAllData",
                schema: "dbo",
                table: "tblDocumentDetails",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JpAllData",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "JpHashedAllData",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "JpPurchaseItemId",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "JpAllData",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropColumn(
                name: "JpHashedAllData",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropColumn(
                name: "JpSellFactorItemId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropColumn(
                name: "JpAllData",
                schema: "dbo",
                table: "tblDocumentDetails");

            migrationBuilder.DropColumn(
                name: "JpHashedAllData",
                schema: "dbo",
                table: "tblDocumentDetails");
        }
    }
}
