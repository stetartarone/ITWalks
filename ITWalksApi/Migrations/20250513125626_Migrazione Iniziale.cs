using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITWalksApi.Migrations
{
    /// <inheritdoc />
    public partial class MigrazioneIniziale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Difficoltas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Difficoltas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Regiones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RegionImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Regiones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Camminatas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LungInKm = table.Column<double>(type: "float", nullable: false),
                    WalkImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DifficoltaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegioneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Camminatas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Camminatas_Difficoltas_DifficoltaId",
                        column: x => x.DifficoltaId,
                        principalTable: "Difficoltas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Camminatas_Regiones_RegioneId",
                        column: x => x.RegioneId,
                        principalTable: "Regiones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Camminatas_DifficoltaId",
                table: "Camminatas",
                column: "DifficoltaId");

            migrationBuilder.CreateIndex(
                name: "IX_Camminatas_RegioneId",
                table: "Camminatas",
                column: "RegioneId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Camminatas");

            migrationBuilder.DropTable(
                name: "Difficoltas");

            migrationBuilder.DropTable(
                name: "Regiones");
        }
    }
}
