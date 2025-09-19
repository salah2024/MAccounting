using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_02_19_1732 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblStorehouseReceiptChequePaperHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblStorehouseReceiptChequePaperHistory",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblStorehouseReceiptChequePaper",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblStorehouseReceiptChequePaper",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblSellFactorChequePaperHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorChequePaperHistory",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblSellFactorChequePaper",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorChequePaper",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblStorehouseReceiptChequePaperHistory");

            migrationBuilder.DropColumn(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblStorehouseReceiptChequePaper");

            migrationBuilder.DropColumn(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorChequePaperHistory");

            migrationBuilder.DropColumn(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorChequePaper");

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblStorehouseReceiptChequePaperHistory",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblStorehouseReceiptChequePaper",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblSellFactorChequePaperHistory",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblSellFactorChequePaper",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");
        }
    }
}
