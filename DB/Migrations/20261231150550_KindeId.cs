using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _11klassiekers_2027_back.DB.Migrations
{
    /// <inheritdoc />
    public partial class KindeId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_selecties_renners_RennerId",
                table: "selecties");

            migrationBuilder.AddColumn<string>(
                name: "KindeId",
                table: "deelnemers",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_renners_UciId",
                table: "renners",
                column: "UciId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ploegen_UciId",
                table: "ploegen",
                column: "UciId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_selecties_renners_RennerId",
                table: "selecties",
                column: "RennerId",
                principalTable: "renners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_selecties_renners_RennerId",
                table: "selecties");

            migrationBuilder.DropIndex(
                name: "IX_renners_UciId",
                table: "renners");

            migrationBuilder.DropIndex(
                name: "IX_ploegen_UciId",
                table: "ploegen");

            migrationBuilder.DropColumn(
                name: "KindeId",
                table: "deelnemers");

            migrationBuilder.AddForeignKey(
                name: "FK_selecties_renners_RennerId",
                table: "selecties",
                column: "RennerId",
                principalTable: "renners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
