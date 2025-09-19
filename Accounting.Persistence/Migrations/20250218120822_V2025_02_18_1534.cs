using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_02_18_1534 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnStoreHouseReceiptInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPriceWithFactorOffInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(24,12)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(24,12)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "OffSellFactorOnCircularInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnSellFactorInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(24,12)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(24,12)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TollValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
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
                table: "tblProductModelStoreHouseReceipt",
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
                table: "tblProductModelStoreHouseReceipt",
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
                table: "tblProductModelStoreHouseReceipt",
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
                table: "tblProductModelStoreHouseReceipt",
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
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(24,12)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "BuyPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(24,12)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "VisitorPoorsantInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "SellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnCircularInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnStoreHouseReceiptInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPriceWithFactorOffInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "OffSellFactorOnCircularInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnSellFactorInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TollValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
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
                table: "tblProductModelStoreHouseReceipt",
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
                table: "tblProductModelStoreHouseReceipt",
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
                table: "tblProductModelStoreHouseReceipt",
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
                table: "tblProductModelStoreHouseReceipt",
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
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "BuyPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "VisitorPoorsantInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "SellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnCircularInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");
        }
    }
}
