using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class V_1703 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblCustomers",
                schema: "dbo");

            migrationBuilder.AddColumn<byte>(
                name: "Status",
                schema: "dbo",
                table: "tblUserInfo",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCredit",
                schema: "dbo",
                table: "tblUserInfo",
                type: "decimal(28,4)",
                precision: 28,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalDebt",
                schema: "dbo",
                table: "tblUserInfo",
                type: "decimal(28,4)",
                precision: 28,
                scale: 4,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                schema: "dbo",
                table: "tblUserInfo");

            migrationBuilder.DropColumn(
                name: "TotalCredit",
                schema: "dbo",
                table: "tblUserInfo");

            migrationBuilder.DropColumn(
                name: "TotalDebt",
                schema: "dbo",
                table: "tblUserInfo");

            migrationBuilder.CreateTable(
                name: "tblCustomers",
                schema: "dbo",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    InsertDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    RemoveDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    TotalCredit = table.Column<decimal>(type: "decimal(28,4)", precision: 28, scale: 4, nullable: false),
                    TotalDebt = table.Column<decimal>(type: "decimal(28,4)", precision: 28, scale: 4, nullable: false),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdaterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCustomers", x => x.ID);
                    table.ForeignKey(
                        name: "FK_tblCustomers_tblUserInfo_UserId",
                        column: x => x.UserId,
                        principalSchema: "dbo",
                        principalTable: "tblUserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblCustomers_UserId",
                schema: "dbo",
                table: "tblCustomers",
                column: "UserId",
                unique: true);
        }
    }
}
