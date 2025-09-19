using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_03_04_1745 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "OffCalculated",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OffCalculatedInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxAndTollCalculated",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxAndTollCalculatedInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OffCalculated",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory");

            migrationBuilder.DropColumn(
                name: "OffCalculatedInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory");

            migrationBuilder.DropColumn(
                name: "TaxAndTollCalculated",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory");

            migrationBuilder.DropColumn(
                name: "TaxAndTollCalculatedInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory");
        }
    }
}
