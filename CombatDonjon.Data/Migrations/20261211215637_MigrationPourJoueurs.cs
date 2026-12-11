using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projet_WinUI_CombatDonjon.Data.Migrations
{
    /// <inheritdoc />
    public partial class MigrationPourJoueurs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClasseJoueurs",
                columns: table => new
                {
                    ClasseNom = table.Column<string>(type: "TEXT", nullable: false),
                    Pv = table.Column<float>(type: "REAL", nullable: false),
                    Attaque = table.Column<float>(type: "REAL", nullable: false),
                    Defense = table.Column<float>(type: "REAL", nullable: false),
                    Esquive = table.Column<float>(type: "REAL", nullable: false),
                    Acc = table.Column<float>(type: "REAL", nullable: false),
                    TypeClasse = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClasseJoueurs", x => x.ClasseNom);
                });

            migrationBuilder.CreateTable(
                name: "Parties",
                columns: table => new
                {
                    PartieId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PartieNom = table.Column<string>(type: "TEXT", nullable: false),
                    DernierLancee = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DonjonId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parties", x => x.PartieId);
                });

            migrationBuilder.CreateTable(
                name: "Donjons",
                columns: table => new
                {
                    DonjonId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donjons", x => x.DonjonId);
                    table.ForeignKey(
                        name: "FK_Donjons_Parties_DonjonId",
                        column: x => x.DonjonId,
                        principalTable: "Parties",
                        principalColumn: "PartieId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Joueurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MaxPv = table.Column<float>(type: "REAL", nullable: false),
                    TypeClasse = table.Column<int>(type: "INTEGER", nullable: false),
                    ClasseNom = table.Column<string>(type: "TEXT", nullable: false),
                    Niveau = table.Column<int>(type: "INTEGER", nullable: false),
                    GodMode = table.Column<bool>(type: "INTEGER", nullable: false),
                    PartieId = table.Column<int>(type: "INTEGER", nullable: false),
                    ClasseJoueurClasseNom = table.Column<string>(type: "TEXT", nullable: true),
                    Nom = table.Column<string>(type: "TEXT", nullable: false),
                    Pv = table.Column<float>(type: "REAL", nullable: false),
                    Attaque = table.Column<float>(type: "REAL", nullable: false),
                    Defense = table.Column<float>(type: "REAL", nullable: false),
                    Esquive = table.Column<float>(type: "REAL", nullable: false),
                    Acc = table.Column<float>(type: "REAL", nullable: false),
                    Xp = table.Column<float>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Joueurs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Joueurs_ClasseJoueurs_ClasseJoueurClasseNom",
                        column: x => x.ClasseJoueurClasseNom,
                        principalTable: "ClasseJoueurs",
                        principalColumn: "ClasseNom");
                    table.ForeignKey(
                        name: "FK_Joueurs_ClasseJoueurs_ClasseNom",
                        column: x => x.ClasseNom,
                        principalTable: "ClasseJoueurs",
                        principalColumn: "ClasseNom",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Joueurs_Parties_PartieId",
                        column: x => x.PartieId,
                        principalTable: "Parties",
                        principalColumn: "PartieId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Joueurs_ClasseJoueurClasseNom",
                table: "Joueurs",
                column: "ClasseJoueurClasseNom");

            migrationBuilder.CreateIndex(
                name: "IX_Joueurs_ClasseNom",
                table: "Joueurs",
                column: "ClasseNom");

            migrationBuilder.CreateIndex(
                name: "IX_Joueurs_PartieId",
                table: "Joueurs",
                column: "PartieId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Donjons");

            migrationBuilder.DropTable(
                name: "Joueurs");

            migrationBuilder.DropTable(
                name: "ClasseJoueurs");

            migrationBuilder.DropTable(
                name: "Parties");
        }
    }
}
