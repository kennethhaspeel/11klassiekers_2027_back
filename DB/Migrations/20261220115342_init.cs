using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace _11klassiekers_2027_back.DB.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "codeaanvragen",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    AchterNaam = table.Column<string>(type: "text", nullable: false),
                    VoorNaam = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    GenormaliseerdEmail = table.Column<string>(type: "text", nullable: false),
                    PloegNaam = table.Column<string>(type: "text", nullable: false),
                    SchiftingUren = table.Column<int>(type: "integer", nullable: false),
                    SchiftingMinuten = table.Column<int>(type: "integer", nullable: false),
                    SchiftingSeconden = table.Column<int>(type: "integer", nullable: false),
                    Verifier = table.Column<byte[]>(type: "bytea", nullable: false),
                    AangemaaktOp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    VerlooptOp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GebruiktOp = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AantalPogingen = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_codeaanvragen", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "deelnemers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AchterNaam = table.Column<string>(type: "text", nullable: false),
                    VoorNaam = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    GenormaliseerdEmail = table.Column<string>(type: "text", nullable: false),
                    PloegNaam = table.Column<string>(type: "text", nullable: false),
                    MetFoto = table.Column<bool>(type: "boolean", nullable: false),
                    Bevestigd = table.Column<bool>(type: "boolean", nullable: false),
                    SchiftingUren = table.Column<int>(type: "integer", nullable: false),
                    SchiftingMinuten = table.Column<int>(type: "integer", nullable: false),
                    SchiftingSeconden = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_deelnemers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ploegen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Naam = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ploegen", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "wedstrijden",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Benaming = table.Column<string>(type: "text", nullable: false),
                    Datum = table.Column<DateOnly>(type: "date", nullable: false),
                    Afgesloten = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wedstrijden", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "fintransacties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DeelnemerId = table.Column<int>(type: "integer", nullable: false),
                    Bedrag = table.Column<int>(type: "integer", nullable: false),
                    Datum = table.Column<DateOnly>(type: "date", nullable: false),
                    FinTransactieType = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fintransacties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_fintransacties_deelnemers_DeelnemerId",
                        column: x => x.DeelnemerId,
                        principalTable: "deelnemers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "renners",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Naam = table.Column<string>(type: "text", nullable: false),
                    FotoUrl = table.Column<string>(type: "text", nullable: false),
                    PloegId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_renners", x => x.Id);
                    table.ForeignKey(
                        name: "FK_renners_ploegen_PloegId",
                        column: x => x.PloegId,
                        principalTable: "ploegen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "selecties",
                columns: table => new
                {
                    DeelnemerId = table.Column<int>(type: "integer", nullable: false),
                    RennerId = table.Column<int>(type: "integer", nullable: false),
                    PloegIn = table.Column<DateOnly>(type: "date", nullable: false),
                    PloegUit = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_selecties", x => new { x.DeelnemerId, x.RennerId });
                    table.ForeignKey(
                        name: "FK_selecties_deelnemers_DeelnemerId",
                        column: x => x.DeelnemerId,
                        principalTable: "deelnemers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_selecties_renners_RennerId",
                        column: x => x.RennerId,
                        principalTable: "renners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "uitslagen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RennerId = table.Column<int>(type: "integer", nullable: false),
                    WedstrijdId = table.Column<int>(type: "integer", nullable: false),
                    Positie = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_uitslagen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_uitslagen_renners_RennerId",
                        column: x => x.RennerId,
                        principalTable: "renners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_uitslagen_wedstrijden_WedstrijdId",
                        column: x => x.WedstrijdId,
                        principalTable: "wedstrijden",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ux_deelnemers_genormaliseerd_email",
                table: "deelnemers",
                column: "GenormaliseerdEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_fintransacties_DeelnemerId",
                table: "fintransacties",
                column: "DeelnemerId");

            migrationBuilder.CreateIndex(
                name: "IX_renners_PloegId",
                table: "renners",
                column: "PloegId");

            migrationBuilder.CreateIndex(
                name: "IX_selecties_RennerId",
                table: "selecties",
                column: "RennerId");

            migrationBuilder.CreateIndex(
                name: "IX_uitslagen_RennerId",
                table: "uitslagen",
                column: "RennerId");

            migrationBuilder.CreateIndex(
                name: "IX_uitslagen_WedstrijdId",
                table: "uitslagen",
                column: "WedstrijdId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "codeaanvragen");

            migrationBuilder.DropTable(
                name: "fintransacties");

            migrationBuilder.DropTable(
                name: "selecties");

            migrationBuilder.DropTable(
                name: "uitslagen");

            migrationBuilder.DropTable(
                name: "deelnemers");

            migrationBuilder.DropTable(
                name: "renners");

            migrationBuilder.DropTable(
                name: "wedstrijden");

            migrationBuilder.DropTable(
                name: "ploegen");
        }
    }
}
