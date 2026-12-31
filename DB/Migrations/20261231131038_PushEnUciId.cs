using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace _11klassiekers_2027_back.DB.Migrations
{
    /// <inheritdoc />
    public partial class PushEnUciId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_uitslagen_renners_RennerId",
                table: "uitslagen");

            migrationBuilder.DropForeignKey(
                name: "FK_uitslagen_wedstrijden_WedstrijdId",
                table: "uitslagen");

            migrationBuilder.DropIndex(
                name: "IX_uitslagen_WedstrijdId",
                table: "uitslagen");

            migrationBuilder.DropPrimaryKey(
                name: "PK_selecties",
                table: "selecties");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "selecties",
                type: "integer",
                nullable: false,
                defaultValue: 0)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<string>(
                name: "UciId",
                table: "renners",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UciId",
                table: "ploegen",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsAdmin",
                table: "deelnemers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_selecties",
                table: "selecties",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "pushabonnementen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DeelnemerId = table.Column<int>(type: "integer", nullable: false),
                    Endpoint = table.Column<string>(type: "text", nullable: false),
                    P256dh = table.Column<string>(type: "text", nullable: false),
                    Auth = table.Column<string>(type: "text", nullable: false),
                    AangemaaktOp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pushabonnementen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_pushabonnementen_deelnemers_DeelnemerId",
                        column: x => x.DeelnemerId,
                        principalTable: "deelnemers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_uitslagen_WedstrijdId_Positie",
                table: "uitslagen",
                columns: new[] { "WedstrijdId", "Positie" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_uitslagen_WedstrijdId_RennerId",
                table: "uitslagen",
                columns: new[] { "WedstrijdId", "RennerId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_selecties_DeelnemerId_RennerId",
                table: "selecties",
                columns: new[] { "DeelnemerId", "RennerId" },
                unique: true,
                filter: "\"PloegUit\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_pushabonnementen_DeelnemerId",
                table: "pushabonnementen",
                column: "DeelnemerId");

            migrationBuilder.CreateIndex(
                name: "IX_pushabonnementen_Endpoint",
                table: "pushabonnementen",
                column: "Endpoint",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_uitslagen_renners_RennerId",
                table: "uitslagen",
                column: "RennerId",
                principalTable: "renners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_uitslagen_wedstrijden_WedstrijdId",
                table: "uitslagen",
                column: "WedstrijdId",
                principalTable: "wedstrijden",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_uitslagen_renners_RennerId",
                table: "uitslagen");

            migrationBuilder.DropForeignKey(
                name: "FK_uitslagen_wedstrijden_WedstrijdId",
                table: "uitslagen");

            migrationBuilder.DropTable(
                name: "pushabonnementen");

            migrationBuilder.DropIndex(
                name: "IX_uitslagen_WedstrijdId_Positie",
                table: "uitslagen");

            migrationBuilder.DropIndex(
                name: "IX_uitslagen_WedstrijdId_RennerId",
                table: "uitslagen");

            migrationBuilder.DropPrimaryKey(
                name: "PK_selecties",
                table: "selecties");

            migrationBuilder.DropIndex(
                name: "IX_selecties_DeelnemerId_RennerId",
                table: "selecties");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "selecties");

            migrationBuilder.DropColumn(
                name: "UciId",
                table: "renners");

            migrationBuilder.DropColumn(
                name: "UciId",
                table: "ploegen");

            migrationBuilder.DropColumn(
                name: "IsAdmin",
                table: "deelnemers");

            migrationBuilder.AddPrimaryKey(
                name: "PK_selecties",
                table: "selecties",
                columns: new[] { "DeelnemerId", "RennerId" });

            migrationBuilder.CreateIndex(
                name: "IX_uitslagen_WedstrijdId",
                table: "uitslagen",
                column: "WedstrijdId");

            migrationBuilder.AddForeignKey(
                name: "FK_uitslagen_renners_RennerId",
                table: "uitslagen",
                column: "RennerId",
                principalTable: "renners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_uitslagen_wedstrijden_WedstrijdId",
                table: "uitslagen",
                column: "WedstrijdId",
                principalTable: "wedstrijden",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
