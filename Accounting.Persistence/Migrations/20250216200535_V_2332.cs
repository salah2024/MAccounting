using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V_2332 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "HashedJpAllJpData",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                newName: "JpHashedAllData");

            migrationBuilder.AddColumn<string>(
                name: "JpAllData",
                schema: "dbo",
                table: "tblSellFactor",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JpHashedAllData",
                schema: "dbo",
                table: "tblSellFactor",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JpAllData",
                schema: "dbo",
                table: "tblDocument",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JpHashedAllData",
                schema: "dbo",
                table: "tblDocument",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JpAllData",
                schema: "dbo",
                table: "tblSellFactor");

            migrationBuilder.DropColumn(
                name: "JpHashedAllData",
                schema: "dbo",
                table: "tblSellFactor");

            migrationBuilder.DropColumn(
                name: "JpAllData",
                schema: "dbo",
                table: "tblDocument");

            migrationBuilder.DropColumn(
                name: "JpHashedAllData",
                schema: "dbo",
                table: "tblDocument");

            migrationBuilder.RenameColumn(
                name: "JpHashedAllData",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                newName: "HashedJpAllJpData");
        }
    }
}
