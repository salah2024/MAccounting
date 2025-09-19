using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_03_09_1607 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "OffCalculatedInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxAndTollCalculatedInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OffCalculatedInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxAndTollCalculatedInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OffCalculatedInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "TaxAndTollCalculatedInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "OffCalculatedInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "TaxAndTollCalculatedInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");
        }
    }
}
