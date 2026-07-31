using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api_de_Trufas.Migrations
{
    /// <inheritdoc />
    public partial class CarrinhoUnicoPorCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pedidos_ClienteId",
                table: "Pedidos");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_ClienteId_Carrinho",
                table: "Pedidos",
                column: "ClienteId",
                unique: true,
                filter: "[Status] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pedidos_ClienteId_Carrinho",
                table: "Pedidos");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_ClienteId",
                table: "Pedidos",
                column: "ClienteId");
        }
    }
}
