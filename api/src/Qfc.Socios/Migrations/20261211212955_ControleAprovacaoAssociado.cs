using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qfc.Socios.Migrations
{
    /// <inheritdoc />
    public partial class ControleAprovacaoAssociado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "aprovacao_chave",
                table: "recadastramentos",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "aprovacao_em_andamento",
                table: "recadastramentos",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "aprovacao_numero_titulo_criptografado",
                table: "recadastramentos",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "aprovacao_payload_criptografado",
                table: "recadastramentos",
                type: "character varying(16000)",
                maxLength: 16000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "aprovacao_tipo_titulo_id",
                table: "recadastramentos",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "associado_id",
                table: "recadastramentos",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ultima_falha_aprovacao",
                table: "recadastramentos",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ultima_falha_aprovacao_em",
                table: "recadastramentos",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "aprovacao_chave",
                table: "recadastramentos");

            migrationBuilder.DropColumn(
                name: "aprovacao_em_andamento",
                table: "recadastramentos");

            migrationBuilder.DropColumn(
                name: "aprovacao_numero_titulo_criptografado",
                table: "recadastramentos");

            migrationBuilder.DropColumn(
                name: "aprovacao_payload_criptografado",
                table: "recadastramentos");

            migrationBuilder.DropColumn(
                name: "aprovacao_tipo_titulo_id",
                table: "recadastramentos");

            migrationBuilder.DropColumn(
                name: "associado_id",
                table: "recadastramentos");

            migrationBuilder.DropColumn(
                name: "ultima_falha_aprovacao",
                table: "recadastramentos");

            migrationBuilder.DropColumn(
                name: "ultima_falha_aprovacao_em",
                table: "recadastramentos");
        }
    }
}
