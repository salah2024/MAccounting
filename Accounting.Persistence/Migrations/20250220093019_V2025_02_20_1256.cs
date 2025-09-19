using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_02_20_1256 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblStoreHouseReceiptPayingTypeMixedChequePaper",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceiptPayingTypeMixedChequePaper",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "ValuePrice",
                schema: "dbo",
                table: "tblStoreHouseReceiptPayingTypeMixed",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "ValuePriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceiptPayingTypeMixed",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblSellFactorPayingTypeMixedChequePaper",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorPayingTypeMixedChequePaper",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "ValuePrice",
                schema: "dbo",
                table: "tblSellFactorPayingTypeMixed",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "ValuePriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorPayingTypeMixed",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblDocumentDetailsChequePaperReceived",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblDocumentDetailsChequePaperReceived",
                type: "decimal(24,12)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblDocumentDetailsChequePaperPaid",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblDocumentDetailsChequePaperPaid",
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
                table: "tblStoreHouseReceiptPayingTypeMixedChequePaper");

            migrationBuilder.DropColumn(
                name: "ValuePriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceiptPayingTypeMixed");

            migrationBuilder.DropColumn(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorPayingTypeMixedChequePaper");

            migrationBuilder.DropColumn(
                name: "ValuePriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorPayingTypeMixed");

            migrationBuilder.DropColumn(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblDocumentDetailsChequePaperReceived");

            migrationBuilder.DropColumn(
                name: "ValueInBaseCurrency",
                schema: "dbo",
                table: "tblDocumentDetailsChequePaperPaid");

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblStoreHouseReceiptPayingTypeMixedChequePaper",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ValuePrice",
                schema: "dbo",
                table: "tblStoreHouseReceiptPayingTypeMixed",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblSellFactorPayingTypeMixedChequePaper",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ValuePrice",
                schema: "dbo",
                table: "tblSellFactorPayingTypeMixed",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblDocumentDetailsChequePaperReceived",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "dbo",
                table: "tblDocumentDetailsChequePaperPaid",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");
        }
    }
}
