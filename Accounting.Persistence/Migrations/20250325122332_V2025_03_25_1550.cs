using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_03_25_1550 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Profit",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ProfitInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SellPrice",
                schema: "dbo",
                table: "tblProductModelStockHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockHistory",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AllProfit",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AllProfitInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Profit",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropColumn(
                name: "ProfitInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropColumn(
                name: "SellPrice",
                schema: "dbo",
                table: "tblProductModelStockHistory");

            migrationBuilder.DropColumn(
                name: "SellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockHistory");

            migrationBuilder.DropColumn(
                name: "AllProfit",
                schema: "dbo",
                table: "tblProductModelStock");

            migrationBuilder.DropColumn(
                name: "AllProfitInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock");
        }
    }
}
