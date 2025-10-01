using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinema.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Posti",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Sala = table.Column<string>(type: "TEXT", nullable: false),
                    Fila = table.Column<string>(type: "TEXT", nullable: false),
                    Numero = table.Column<int>(type: "INTEGER", nullable: false),
                    Occupato = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Posti", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Proiezioni",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Titolo = table.Column<string>(type: "TEXT", nullable: false),
                    Durata = table.Column<int>(type: "INTEGER", nullable: false),
                    Genere = table.Column<string>(type: "TEXT", nullable: false),
                    Nazionalita = table.Column<string>(type: "TEXT", nullable: false),
                    Lingua = table.Column<string>(type: "TEXT", nullable: false),
                    Descrizione = table.Column<string>(type: "TEXT", nullable: false),
                    Sala = table.Column<string>(type: "TEXT", nullable: false),
                    DataOraProiezione = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Locandina = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proiezioni", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Biglietti",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Uuid = table.Column<string>(type: "TEXT", nullable: false, defaultValue: "02344cf6-888d-4f9d-bfee-7efba54d35fe"),
                    DataOraAcquisto = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValue: new DateTime(2025, 9, 17, 9, 59, 27, 702, DateTimeKind.Local).AddTicks(1652)),
                    PostoAssegnatoRIF = table.Column<int>(type: "INTEGER", nullable: false),
                    Costo = table.Column<decimal>(type: "TEXT", nullable: false),
                    ProiezioneRIF = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Biglietti", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Biglietti_Posti_PostoAssegnatoRIF",
                        column: x => x.PostoAssegnatoRIF,
                        principalTable: "Posti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Biglietti_Proiezioni_ProiezioneRIF",
                        column: x => x.ProiezioneRIF,
                        principalTable: "Proiezioni",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Biglietti_PostoAssegnatoRIF",
                table: "Biglietti",
                column: "PostoAssegnatoRIF");

            migrationBuilder.CreateIndex(
                name: "IX_Biglietti_ProiezioneRIF",
                table: "Biglietti",
                column: "ProiezioneRIF");

            migrationBuilder.CreateIndex(
                name: "IX_Biglietti_Uuid",
                table: "Biglietti",
                column: "Uuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Posti_Sala_Fila_Numero",
                table: "Posti",
                columns: new[] { "Sala", "Fila", "Numero" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Biglietti");

            migrationBuilder.DropTable(
                name: "Posti");

            migrationBuilder.DropTable(
                name: "Proiezioni");
        }
    }
}
