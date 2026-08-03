using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api_de_Trufas.Migrations
{
    /// <inheritdoc />
    public partial class PreservarSaborDoPedido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SaborRegistrado",
                table: "PedidoItens",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

                migrationBuilder.Sql(
    """
    UPDATE PedidoItens
    SET SaborRegistrado = Trufas.Sabor
    FROM PedidoItens
    INNER JOIN Trufas
        ON PedidoItens.TrufaId = Trufas.Id
    """
);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SaborRegistrado",
                table: "PedidoItens");
        }
    }
}
