using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_03_09_1458 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "TollValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(24,12)",
                precision: 24,
                scale: 12,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(22,4)",
                oldPrecision: 22,
                oldScale: 4,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TollValue",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(24,12)",
                precision: 24,
                scale: 12,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(22,4)",
                oldPrecision: 22,
                oldScale: 4,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TaxValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(24,12)",
                precision: 24,
                scale: 12,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(22,4)",
                oldPrecision: 22,
                oldScale: 4,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TaxValue",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(24,12)",
                precision: 24,
                scale: 12,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(22,4)",
                oldPrecision: 22,
                oldScale: 4,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "OffInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(24,12)",
                precision: 24,
                scale: 12,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,6)",
                oldPrecision: 18,
                oldScale: 6);

            migrationBuilder.AlterColumn<decimal>(
                name: "MainSellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(24,12)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "BuyPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(24,12)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OffCalculated",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxAndTollCalculated",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OffCalculated",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxAndTollCalculated",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OffCalculated",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "TaxAndTollCalculated",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "OffCalculated",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "TaxAndTollCalculated",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.AlterColumn<decimal>(
                name: "TollValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(22,4)",
                precision: 22,
                scale: 4,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)",
                oldPrecision: 24,
                oldScale: 12,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TollValue",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(22,4)",
                precision: 22,
                scale: 4,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)",
                oldPrecision: 24,
                oldScale: 12,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TaxValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(22,4)",
                precision: 22,
                scale: 4,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)",
                oldPrecision: 24,
                oldScale: 12,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TaxValue",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(22,4)",
                precision: 22,
                scale: 4,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)",
                oldPrecision: 24,
                oldScale: 12,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "OffInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,6)",
                precision: 18,
                scale: 6,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)",
                oldPrecision: 24,
                oldScale: 12);

            migrationBuilder.AlterColumn<decimal>(
                name: "MainSellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "BuyPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)",
                oldNullable: true);
        }
    }
}
