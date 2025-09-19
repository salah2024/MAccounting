using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_03_25_1636 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllProfit",
                schema: "dbo",
                table: "tblProductModelStock");

            migrationBuilder.DropColumn(
                name: "AllProfitInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock");

            migrationBuilder.AddColumn<decimal>(
                name: "AllProfit",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AllProfitInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllProfit",
                schema: "dbo",
                table: "tblSellFactor");

            migrationBuilder.DropColumn(
                name: "AllProfitInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor");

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
    }
}
