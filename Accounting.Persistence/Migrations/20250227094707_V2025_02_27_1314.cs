using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V2025_02_27_1314 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCirculars_tblSupplierCircular_SupplierCircularIdID",
                schema: "dbo",
                table: "tblCirculars");

            migrationBuilder.DropColumn(
                name: "SupplierCircular",
                schema: "dbo",
                table: "tblCirculars");

            migrationBuilder.RenameColumn(
                name: "SupplierCircularIdID",
                schema: "dbo",
                table: "tblCirculars",
                newName: "SupplierCircularId");

            migrationBuilder.RenameIndex(
                name: "IX_tblCirculars_SupplierCircularIdID",
                schema: "dbo",
                table: "tblCirculars",
                newName: "IX_tblCirculars_SupplierCircularId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCirculars_tblSupplierCircular_SupplierCircularId",
                schema: "dbo",
                table: "tblCirculars",
                column: "SupplierCircularId",
                principalSchema: "dbo",
                principalTable: "tblSupplierCircular",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCirculars_tblSupplierCircular_SupplierCircularId",
                schema: "dbo",
                table: "tblCirculars");

            migrationBuilder.RenameColumn(
                name: "SupplierCircularId",
                schema: "dbo",
                table: "tblCirculars",
                newName: "SupplierCircularIdID");

            migrationBuilder.RenameIndex(
                name: "IX_tblCirculars_SupplierCircularId",
                schema: "dbo",
                table: "tblCirculars",
                newName: "IX_tblCirculars_SupplierCircularIdID");

            migrationBuilder.AddColumn<Guid>(
                name: "SupplierCircular",
                schema: "dbo",
                table: "tblCirculars",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_tblCirculars_tblSupplierCircular_SupplierCircularIdID",
                schema: "dbo",
                table: "tblCirculars",
                column: "SupplierCircularIdID",
                principalSchema: "dbo",
                principalTable: "tblSupplierCircular",
                principalColumn: "ID");
        }
    }
}
