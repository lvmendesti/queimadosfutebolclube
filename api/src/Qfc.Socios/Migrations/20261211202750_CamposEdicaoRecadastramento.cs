using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qfc.Socios.Migrations
{
    /// <inheritdoc />
    public partial class CamposEdicaoRecadastramento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_recadastramento_historico_recadastramentos_RecadastramentoId",
                table: "recadastramento_historico");

            migrationBuilder.RenameColumn(
                name: "Observacao",
                table: "recadastramento_historico",
                newName: "observacao");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "recadastramento_historico",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "StatusNovo",
                table: "recadastramento_historico",
                newName: "status_novo");

            migrationBuilder.RenameColumn(
                name: "StatusAnterior",
                table: "recadastramento_historico",
                newName: "status_anterior");

            migrationBuilder.RenameColumn(
                name: "RecadastramentoId",
                table: "recadastramento_historico",
                newName: "recadastramento_id");

            migrationBuilder.RenameColumn(
                name: "AlteradoPor",
                table: "recadastramento_historico",
                newName: "alterado_por");

            migrationBuilder.RenameColumn(
                name: "AlteradoEm",
                table: "recadastramento_historico",
                newName: "alterado_em");

            migrationBuilder.RenameIndex(
                name: "IX_recadastramento_historico_RecadastramentoId_AlteradoEm",
                table: "recadastramento_historico",
                newName: "IX_recadastramento_historico_recadastramento_id_alterado_em");

            migrationBuilder.AddColumn<string>(
                name: "observacoes_internas_criptografada",
                table: "recadastramentos",
                type: "character varying(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "nome_indice",
                table: "recadastramento_titulares",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "campos_alterados",
                table: "recadastramento_historico",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tipo",
                table: "recadastramento_historico",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_recadastramento_titulares_nome_indice",
                table: "recadastramento_titulares",
                column: "nome_indice");

            migrationBuilder.AddForeignKey(
                name: "FK_recadastramento_historico_recadastramentos_recadastramento_~",
                table: "recadastramento_historico",
                column: "recadastramento_id",
                principalTable: "recadastramentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_recadastramento_historico_recadastramentos_recadastramento_~",
                table: "recadastramento_historico");

            migrationBuilder.DropIndex(
                name: "IX_recadastramento_titulares_nome_indice",
                table: "recadastramento_titulares");

            migrationBuilder.DropColumn(
                name: "observacoes_internas_criptografada",
                table: "recadastramentos");

            migrationBuilder.DropColumn(
                name: "nome_indice",
                table: "recadastramento_titulares");

            migrationBuilder.DropColumn(
                name: "campos_alterados",
                table: "recadastramento_historico");

            migrationBuilder.DropColumn(
                name: "tipo",
                table: "recadastramento_historico");

            migrationBuilder.RenameColumn(
                name: "observacao",
                table: "recadastramento_historico",
                newName: "Observacao");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "recadastramento_historico",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "status_novo",
                table: "recadastramento_historico",
                newName: "StatusNovo");

            migrationBuilder.RenameColumn(
                name: "status_anterior",
                table: "recadastramento_historico",
                newName: "StatusAnterior");

            migrationBuilder.RenameColumn(
                name: "recadastramento_id",
                table: "recadastramento_historico",
                newName: "RecadastramentoId");

            migrationBuilder.RenameColumn(
                name: "alterado_por",
                table: "recadastramento_historico",
                newName: "AlteradoPor");

            migrationBuilder.RenameColumn(
                name: "alterado_em",
                table: "recadastramento_historico",
                newName: "AlteradoEm");

            migrationBuilder.RenameIndex(
                name: "IX_recadastramento_historico_recadastramento_id_alterado_em",
                table: "recadastramento_historico",
                newName: "IX_recadastramento_historico_RecadastramentoId_AlteradoEm");

            migrationBuilder.AddForeignKey(
                name: "FK_recadastramento_historico_recadastramentos_RecadastramentoId",
                table: "recadastramento_historico",
                column: "RecadastramentoId",
                principalTable: "recadastramentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
