using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V_1524 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HashedJpAllJpData",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JpAllData",
                schema: "dbo",
                table: "tblStoreHouseReceipt",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HashedJpAllJpData",
                schema: "dbo",
                table: "tblStoreHouseReceipt");

            migrationBuilder.DropColumn(
                name: "JpAllData",
                schema: "dbo",
                table: "tblStoreHouseReceipt");
        }
    }
}
