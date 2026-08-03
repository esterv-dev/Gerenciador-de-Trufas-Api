using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api_de_Trufas.Migrations
{
    /// <inheritdoc />
    public partial class ControleReservaEstoque : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EstoqueReservado",
                table: "Pedidos",
                type: "bit",
                nullable: false,
                defaultValue: false);

                 migrationBuilder.Sql(
        """
        UPDATE Pedidos
        SET EstoqueReservado = 1
        WHERE Status = 5 OR CriadoPeloAdmin = 1
        """
    );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstoqueReservado",
                table: "Pedidos");
        }
    }
}
