using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_02_12_1630 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "BuyPrice",
                schema: "dbo",
                table: "tblProductModelStockHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "BuyPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "ManualPrice",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "MainSellPrice",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "LIFOPrice",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "FIFOPrice",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AVGPrice",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "AVGPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FIFOPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LIFOPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MainSellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ManualPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BuyPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockHistory");

            migrationBuilder.DropColumn(
                name: "AVGPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock");

            migrationBuilder.DropColumn(
                name: "FIFOPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock");

            migrationBuilder.DropColumn(
                name: "LIFOPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock");

            migrationBuilder.DropColumn(
                name: "MainSellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock");

            migrationBuilder.DropColumn(
                name: "ManualPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock");

            migrationBuilder.AlterColumn<decimal>(
                name: "BuyPrice",
                schema: "dbo",
                table: "tblProductModelStockHistory",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ManualPrice",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "MainSellPrice",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "LIFOPrice",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "FIFOPrice",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AVGPrice",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");
        }
    }
}
