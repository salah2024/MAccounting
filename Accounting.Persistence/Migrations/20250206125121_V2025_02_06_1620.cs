using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_02_06_1620 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelSellFactor_tblBaseInfo_OffTypeId",
                schema: "dbo",
                table: "tblProductModelSellFactor");

            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelSellFactor_tblBaseInfo_OffTypeOnCircularId",
                schema: "dbo",
                table: "tblProductModelSellFactor");

            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelSellFactor_tblBaseInfo_VisitorPoorsantTypeId",
                schema: "dbo",
                table: "tblProductModelSellFactor");

            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelSellFactor_tblProductModelStock_ProductModelStockId",
                schema: "dbo",
                table: "tblProductModelSellFactor");

            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelSellFactor_tblSellFactor_SellFactorId",
                schema: "dbo",
                table: "tblProductModelSellFactor");

            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelSellFactorHistory_tblProductModelSellFactor_ProductModelStockSellFactorId",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelStockSellFactorReturn_tblProductModelSellFactor_ProductModelStockSellFactorId",
                schema: "dbo",
                table: "tblProductModelStockSellFactorReturn");

            migrationBuilder.DropForeignKey(
                name: "FK_tblSellFactorHistoryProductModelStockSellFactorReview_tblProductModelSellFactor_ProductModelStockSellFactorId",
                schema: "dbo",
                table: "tblSellFactorHistoryProductModelStockSellFactorReview");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblProductModelSellFactor",
                schema: "dbo",
                table: "tblProductModelSellFactor");

            migrationBuilder.RenameTable(
                name: "tblProductModelSellFactor",
                schema: "dbo",
                newName: "tblProductModelStockSellFactor",
                newSchema: "dbo");

            migrationBuilder.RenameIndex(
                name: "IX_tblProductModelSellFactor_VisitorPoorsantTypeId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                newName: "IX_tblProductModelStockSellFactor_VisitorPoorsantTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_tblProductModelSellFactor_SellFactorId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                newName: "IX_tblProductModelStockSellFactor_SellFactorId");

            migrationBuilder.RenameIndex(
                name: "IX_tblProductModelSellFactor_ProductModelStockId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                newName: "IX_tblProductModelStockSellFactor_ProductModelStockId");

            migrationBuilder.RenameIndex(
                name: "IX_tblProductModelSellFactor_OffTypeOnCircularId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                newName: "IX_tblProductModelStockSellFactor_OffTypeOnCircularId");

            migrationBuilder.RenameIndex(
                name: "IX_tblProductModelSellFactor_OffTypeId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                newName: "IX_tblProductModelStockSellFactor_OffTypeId");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnStoreHouseReceipt",
                schema: "dbo",
                table: "tblStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPrice",
                schema: "dbo",
                table: "tblStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPrice",
                schema: "dbo",
                table: "tblStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OffOnStoreHouseReceiptInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnStoreHouseReceipt",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPrice",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPriceWithFactorOff",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPrice",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AllPriceWithFactorOffInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OffOnStoreHouseReceiptInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "OffSellFactorOnCircular",
                schema: "dbo",
                table: "tblSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnSellFactor",
                schema: "dbo",
                table: "tblSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPrice",
                schema: "dbo",
                table: "tblSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPrice",
                schema: "dbo",
                table: "tblSellFactorHistory",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorHistory",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorHistory",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OffOnSellFactorInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OffSellFactorOnCircularInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorHistory",
                type: "decimal(8,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "OffSellFactorOnCircular",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(8,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnSellFactor",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPrice",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPrice",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OffOnSellFactorInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OffSellFactorOnCircularInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "MainSellPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "BuyPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BuyPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MainSellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OffInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,6)",
                precision: 18,
                scale: 6,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(22,4)",
                precision: 22,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TollValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(22,4)",
                precision: 22,
                scale: 4,
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "MainSellPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "BuyPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BuyPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MainSellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OffInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,6)",
                precision: 18,
                scale: 6,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(22,4)",
                precision: 22,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TollValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(22,4)",
                precision: 22,
                scale: 4,
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "VisitorPoorsant",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(8,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "SellPrice",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnCircular",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Off",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(8,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "OffInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OffOnCircularInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "VisitorPoorsantInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "VisitorPoorsant",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(8,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "SellPrice",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnCircular",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(8,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Off",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(8,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "OffInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OffOnCircularInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "VisitorPoorsantInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblProductModelStockSellFactor",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelSellFactorHistory_tblProductModelStockSellFactor_ProductModelStockSellFactorId",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                column: "ProductModelStockSellFactorId",
                principalSchema: "dbo",
                principalTable: "tblProductModelStockSellFactor",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelStockSellFactor_tblBaseInfo_OffTypeId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                column: "OffTypeId",
                principalSchema: "dbo",
                principalTable: "tblBaseInfo",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelStockSellFactor_tblBaseInfo_OffTypeOnCircularId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                column: "OffTypeOnCircularId",
                principalSchema: "dbo",
                principalTable: "tblBaseInfo",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelStockSellFactor_tblBaseInfo_VisitorPoorsantTypeId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                column: "VisitorPoorsantTypeId",
                principalSchema: "dbo",
                principalTable: "tblBaseInfo",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelStockSellFactor_tblProductModelStock_ProductModelStockId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                column: "ProductModelStockId",
                principalSchema: "dbo",
                principalTable: "tblProductModelStock",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelStockSellFactor_tblSellFactor_SellFactorId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor",
                column: "SellFactorId",
                principalSchema: "dbo",
                principalTable: "tblSellFactor",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelStockSellFactorReturn_tblProductModelStockSellFactor_ProductModelStockSellFactorId",
                schema: "dbo",
                table: "tblProductModelStockSellFactorReturn",
                column: "ProductModelStockSellFactorId",
                principalSchema: "dbo",
                principalTable: "tblProductModelStockSellFactor",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblSellFactorHistoryProductModelStockSellFactorReview_tblProductModelStockSellFactor_ProductModelStockSellFactorId",
                schema: "dbo",
                table: "tblSellFactorHistoryProductModelStockSellFactorReview",
                column: "ProductModelStockSellFactorId",
                principalSchema: "dbo",
                principalTable: "tblProductModelStockSellFactor",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelSellFactorHistory_tblProductModelStockSellFactor_ProductModelStockSellFactorId",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelStockSellFactor_tblBaseInfo_OffTypeId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelStockSellFactor_tblBaseInfo_OffTypeOnCircularId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelStockSellFactor_tblBaseInfo_VisitorPoorsantTypeId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelStockSellFactor_tblProductModelStock_ProductModelStockId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelStockSellFactor_tblSellFactor_SellFactorId",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModelStockSellFactorReturn_tblProductModelStockSellFactor_ProductModelStockSellFactorId",
                schema: "dbo",
                table: "tblProductModelStockSellFactorReturn");

            migrationBuilder.DropForeignKey(
                name: "FK_tblSellFactorHistoryProductModelStockSellFactorReview_tblProductModelStockSellFactor_ProductModelStockSellFactorId",
                schema: "dbo",
                table: "tblSellFactorHistoryProductModelStockSellFactorReview");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblProductModelStockSellFactor",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropColumn(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "OffOnStoreHouseReceiptInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "AllPriceWithFactorOffInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "OffOnStoreHouseReceiptInBaseCurrency",
                schema: "dbo",
                table: "tblStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorHistory");

            migrationBuilder.DropColumn(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorHistory");

            migrationBuilder.DropColumn(
                name: "OffOnSellFactorInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorHistory");

            migrationBuilder.DropColumn(
                name: "OffSellFactorOnCircularInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactorHistory");

            migrationBuilder.DropColumn(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor");

            migrationBuilder.DropColumn(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor");

            migrationBuilder.DropColumn(
                name: "OffOnSellFactorInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor");

            migrationBuilder.DropColumn(
                name: "OffSellFactorOnCircularInBaseCurrency",
                schema: "dbo",
                table: "tblSellFactor");

            migrationBuilder.DropColumn(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "BuyPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "MainSellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "OffInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "TaxValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "TollValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory");

            migrationBuilder.DropColumn(
                name: "AllPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "BuyPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "CarryPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "MainSellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "OffInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "TaxValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "TollValueInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "OffInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory");

            migrationBuilder.DropColumn(
                name: "OffOnCircularInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory");

            migrationBuilder.DropColumn(
                name: "SellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory");

            migrationBuilder.DropColumn(
                name: "VisitorPoorsantInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory");

            migrationBuilder.DropColumn(
                name: "OffInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropColumn(
                name: "OffOnCircularInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropColumn(
                name: "SellPriceInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.DropColumn(
                name: "VisitorPoorsantInBaseCurrency",
                schema: "dbo",
                table: "tblProductModelStockSellFactor");

            migrationBuilder.RenameTable(
                name: "tblProductModelStockSellFactor",
                schema: "dbo",
                newName: "tblProductModelSellFactor",
                newSchema: "dbo");

            migrationBuilder.RenameIndex(
                name: "IX_tblProductModelStockSellFactor_VisitorPoorsantTypeId",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                newName: "IX_tblProductModelSellFactor_VisitorPoorsantTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_tblProductModelStockSellFactor_SellFactorId",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                newName: "IX_tblProductModelSellFactor_SellFactorId");

            migrationBuilder.RenameIndex(
                name: "IX_tblProductModelStockSellFactor_ProductModelStockId",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                newName: "IX_tblProductModelSellFactor_ProductModelStockId");

            migrationBuilder.RenameIndex(
                name: "IX_tblProductModelStockSellFactor_OffTypeOnCircularId",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                newName: "IX_tblProductModelSellFactor_OffTypeOnCircularId");

            migrationBuilder.RenameIndex(
                name: "IX_tblProductModelStockSellFactor_OffTypeId",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                newName: "IX_tblProductModelSellFactor_OffTypeId");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnStoreHouseReceipt",
                schema: "dbo",
                table: "tblStoreHouseReceiptHistory",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPrice",
                schema: "dbo",
                table: "tblStoreHouseReceiptHistory",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPrice",
                schema: "dbo",
                table: "tblStoreHouseReceiptHistory",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnStoreHouseReceipt",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPrice",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPriceWithFactorOff",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPrice",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "OffSellFactorOnCircular",
                schema: "dbo",
                table: "tblSellFactorHistory",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnSellFactor",
                schema: "dbo",
                table: "tblSellFactorHistory",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPrice",
                schema: "dbo",
                table: "tblSellFactorHistory",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPrice",
                schema: "dbo",
                table: "tblSellFactorHistory",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "OffSellFactorOnCircular",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(8,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnSellFactor",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPrice",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPrice",
                schema: "dbo",
                table: "tblSellFactor",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "MainSellPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "BuyPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceiptHistory",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "MainSellPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CarryPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "BuyPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AllPrice",
                schema: "dbo",
                table: "tblProductModelStoreHouseReceipt",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "VisitorPoorsant",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(8,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "SellPrice",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnCircular",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Off",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                type: "decimal(8,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "VisitorPoorsant",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                type: "decimal(8,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "SellPrice",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "OffOnCircular",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                type: "decimal(8,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Off",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                type: "decimal(8,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblProductModelSellFactor",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelSellFactor_tblBaseInfo_OffTypeId",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                column: "OffTypeId",
                principalSchema: "dbo",
                principalTable: "tblBaseInfo",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelSellFactor_tblBaseInfo_OffTypeOnCircularId",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                column: "OffTypeOnCircularId",
                principalSchema: "dbo",
                principalTable: "tblBaseInfo",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelSellFactor_tblBaseInfo_VisitorPoorsantTypeId",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                column: "VisitorPoorsantTypeId",
                principalSchema: "dbo",
                principalTable: "tblBaseInfo",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelSellFactor_tblProductModelStock_ProductModelStockId",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                column: "ProductModelStockId",
                principalSchema: "dbo",
                principalTable: "tblProductModelStock",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelSellFactor_tblSellFactor_SellFactorId",
                schema: "dbo",
                table: "tblProductModelSellFactor",
                column: "SellFactorId",
                principalSchema: "dbo",
                principalTable: "tblSellFactor",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelSellFactorHistory_tblProductModelSellFactor_ProductModelStockSellFactorId",
                schema: "dbo",
                table: "tblProductModelSellFactorHistory",
                column: "ProductModelStockSellFactorId",
                principalSchema: "dbo",
                principalTable: "tblProductModelSellFactor",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModelStockSellFactorReturn_tblProductModelSellFactor_ProductModelStockSellFactorId",
                schema: "dbo",
                table: "tblProductModelStockSellFactorReturn",
                column: "ProductModelStockSellFactorId",
                principalSchema: "dbo",
                principalTable: "tblProductModelSellFactor",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblSellFactorHistoryProductModelStockSellFactorReview_tblProductModelSellFactor_ProductModelStockSellFactorId",
                schema: "dbo",
                table: "tblSellFactorHistoryProductModelStockSellFactorReview",
                column: "ProductModelStockSellFactorId",
                principalSchema: "dbo",
                principalTable: "tblProductModelSellFactor",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
