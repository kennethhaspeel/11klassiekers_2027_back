using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _11klassiekers_2027_back.DB.Migrations
{
    /// <inheritdoc />
    public partial class LoginAanvraagIdKleineLetters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "loginaanvragen",
                newName: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "id",
                table: "loginaanvragen",
                newName: "Id");
        }
    }
}
