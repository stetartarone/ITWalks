using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ITWalksApi.Migrations
{
    /// <inheritdoc />
    public partial class SeminaDatiperdifficolta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficoltas",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("7438e700-fc1a-44c8-94f1-7b33f5eee267"), "Media" },
                    { new Guid("ae3e9a19-981d-4706-be50-3287ca7404a0"), "Difficile" },
                    { new Guid("b18539ba-4c78-4ea4-939a-8440dd529cf5"), "Facile" }
                });

            migrationBuilder.InsertData(
                table: "Regiones",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("2a518405-eb86-46d5-8a57-53c1104cd82b"), "IT-03", "Liguria", "https://example.com/liguria.jpg" },
                    { new Guid("4f9a99ac-df1b-4dc8-92ab-f473e5b0d91b"), "IT-02", "Lombardia", "https://example.com/lombardia.jpg" },
                    { new Guid("a7810d82-4ab5-4481-b64f-c7b36daf4eff"), "IT-01", "Piemonte", "https://example.com/piemonte.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficoltas",
                keyColumn: "Id",
                keyValue: new Guid("7438e700-fc1a-44c8-94f1-7b33f5eee267"));

            migrationBuilder.DeleteData(
                table: "Difficoltas",
                keyColumn: "Id",
                keyValue: new Guid("ae3e9a19-981d-4706-be50-3287ca7404a0"));

            migrationBuilder.DeleteData(
                table: "Difficoltas",
                keyColumn: "Id",
                keyValue: new Guid("b18539ba-4c78-4ea4-939a-8440dd529cf5"));

            migrationBuilder.DeleteData(
                table: "Regiones",
                keyColumn: "Id",
                keyValue: new Guid("2a518405-eb86-46d5-8a57-53c1104cd82b"));

            migrationBuilder.DeleteData(
                table: "Regiones",
                keyColumn: "Id",
                keyValue: new Guid("4f9a99ac-df1b-4dc8-92ab-f473e5b0d91b"));

            migrationBuilder.DeleteData(
                table: "Regiones",
                keyColumn: "Id",
                keyValue: new Guid("a7810d82-4ab5-4481-b64f-c7b36daf4eff"));
        }
    }
}
