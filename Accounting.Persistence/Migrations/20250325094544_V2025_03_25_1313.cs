using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_03_25_1313 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BuyPrice",
                schema: "dbo",
                table: "tblProductModelStock",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "BuyPriceInBaseCurrency",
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
                name: "BuyPrice",
                schema: "dbo",
                table: "tblProductModelStock");

            migrationBuilder.DropColumn(
                name: "BuyPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStock");
        }
    }
}
