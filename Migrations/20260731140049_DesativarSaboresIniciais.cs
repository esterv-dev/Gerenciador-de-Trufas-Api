using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api_de_Trufas.Migrations
{
    /// <inheritdoc />
    public partial class DesativarSaboresIniciais : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Trufas",
                keyColumn: "Id",
                keyValue: 1,
                column: "Ativa",
                value: false);

            migrationBuilder.UpdateData(
                table: "Trufas",
                keyColumn: "Id",
                keyValue: 2,
                column: "Ativa",
                value: false);

            migrationBuilder.UpdateData(
                table: "Trufas",
                keyColumn: "Id",
                keyValue: 3,
                column: "Ativa",
                value: false);

            migrationBuilder.UpdateData(
                table: "Trufas",
                keyColumn: "Id",
                keyValue: 4,
                column: "Ativa",
                value: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Trufas",
                keyColumn: "Id",
                keyValue: 1,
                column: "Ativa",
                value: true);

            migrationBuilder.UpdateData(
                table: "Trufas",
                keyColumn: "Id",
                keyValue: 2,
                column: "Ativa",
                value: true);

            migrationBuilder.UpdateData(
                table: "Trufas",
                keyColumn: "Id",
                keyValue: 3,
                column: "Ativa",
                value: true);

            migrationBuilder.UpdateData(
                table: "Trufas",
                keyColumn: "Id",
                keyValue: 4,
                column: "Ativa",
                value: true);
        }
    }
}
