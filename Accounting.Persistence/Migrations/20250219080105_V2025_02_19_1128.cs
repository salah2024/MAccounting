using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_02_19_1128 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "BuyPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockHistory",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ManualPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "MainSellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "LIFOPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "FIFOPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AVGPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(24,12)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "BuyPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ManualPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "MainSellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "LIFOPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "FIFOPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AVGPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(24,12)");
        }
    }
}
