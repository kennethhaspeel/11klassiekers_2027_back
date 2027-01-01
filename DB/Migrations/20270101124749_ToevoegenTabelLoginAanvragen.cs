using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _11klassiekers_2027_back.DB.Migrations
{
    /// <inheritdoc />
    public partial class ToevoegenTabelLoginAanvragen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "loginaanvragen",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DeelnemerId = table.Column<int>(type: "integer", nullable: false),
                    Verifier = table.Column<byte[]>(type: "bytea", nullable: false),
                    AangemaaktOp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    VerlooptOp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GebruiktOp = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AantalPogingen = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_loginaanvragen", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "loginaanvragen");
        }
    }
}
