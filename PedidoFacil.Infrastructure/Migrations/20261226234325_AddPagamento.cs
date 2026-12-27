using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PedidoFacil.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPagamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MotivoCancelamento",
                table: "pedido",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PagoEm",
                table: "pedido",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SessaoPagamentoId",
                table: "pedido",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatusPagamento",
                table: "pedido",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TransacaoPagamentoId",
                table: "pedido",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MotivoCancelamento",
                table: "pedido");

            migrationBuilder.DropColumn(
                name: "PagoEm",
                table: "pedido");

            migrationBuilder.DropColumn(
                name: "SessaoPagamentoId",
                table: "pedido");

            migrationBuilder.DropColumn(
                name: "StatusPagamento",
                table: "pedido");

            migrationBuilder.DropColumn(
                name: "TransacaoPagamentoId",
                table: "pedido");
        }
    }
}
