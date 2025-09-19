using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_02_27_1156 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SupplierCircular",
                schema: "dbo",
                table: "tblCirculars",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SupplierCircularIdID",
                schema: "dbo",
                table: "tblCirculars",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblCirculars_SupplierCircularIdID",
                schema: "dbo",
                table: "tblCirculars",
                column: "SupplierCircularIdID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCirculars_tblSupplierCircular_SupplierCircularIdID",
                schema: "dbo",
                table: "tblCirculars",
                column: "SupplierCircularIdID",
                principalSchema: "dbo",
                principalTable: "tblSupplierCircular",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCirculars_tblSupplierCircular_SupplierCircularIdID",
                schema: "dbo",
                table: "tblCirculars");

            migrationBuilder.DropIndex(
                name: "IX_tblCirculars_SupplierCircularIdID",
                schema: "dbo",
                table: "tblCirculars");

            migrationBuilder.DropColumn(
                name: "SupplierCircular",
                schema: "dbo",
                table: "tblCirculars");

            migrationBuilder.DropColumn(
                name: "SupplierCircularIdID",
                schema: "dbo",
                table: "tblCirculars");
        }
    }
}
