using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_02_19_1454 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ProfitRate",
                schema: "dbo",
                table: "tblProductModel",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProfitRateTypeId",
                schema: "dbo",
                table: "tblProductModel",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblProductModel_ProfitRateTypeId",
                schema: "dbo",
                table: "tblProductModel",
                column: "ProfitRateTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblProductModel_tblBaseInfo_ProfitRateTypeId",
                schema: "dbo",
                table: "tblProductModel",
                column: "ProfitRateTypeId",
                principalSchema: "dbo",
                principalTable: "tblBaseInfo",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblProductModel_tblBaseInfo_ProfitRateTypeId",
                schema: "dbo",
                table: "tblProductModel");

            migrationBuilder.DropIndex(
                name: "IX_tblProductModel_ProfitRateTypeId",
                schema: "dbo",
                table: "tblProductModel");

            migrationBuilder.DropColumn(
                name: "ProfitRate",
                schema: "dbo",
                table: "tblProductModel");

            migrationBuilder.DropColumn(
                name: "ProfitRateTypeId",
                schema: "dbo",
                table: "tblProductModel");
        }
    }
}
