using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qfc.Socios.Migrations;

public partial class CamposEdicaoRecadastramento : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_recadastramento_historico_recadastramentos_RecadastramentoId",
            table: "recadastramento_historico");
        migrationBuilder.AddColumn<string>("observacoes_internas_criptografada", "recadastramentos", maxLength: 4000, nullable: true);
        migrationBuilder.AddColumn<string>("nome_indice", "recadastramento_titulares", maxLength: 64, nullable: false, defaultValue: "");
        migrationBuilder.AddColumn<string>("campos_alterados", "recadastramento_historico", maxLength: 1000, nullable: true);
        migrationBuilder.AddColumn<string>("tipo", "recadastramento_historico", maxLength: 32, nullable: false, defaultValue: "");
        migrationBuilder.CreateIndex("IX_recadastramento_titulares_nome_indice", "recadastramento_titulares", "nome_indice");
        migrationBuilder.CreateIndex("IX_recadastramento_historico_recadastramento_id_alterado_em", "recadastramento_historico", ["recadastramento_id", "alterado_em"]);
        migrationBuilder.AddForeignKey(
            name: "FK_historico_recadastramento",
            table: "recadastramento_historico",
            column: "recadastramento_id",
            principalTable: "recadastramentos",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_historico_recadastramento",
            table: "recadastramento_historico");
        migrationBuilder.DropIndex("IX_recadastramento_titulares_nome_indice", "recadastramento_titulares");
        migrationBuilder.DropIndex("IX_recadastramento_historico_recadastramento_id_alterado_em", "recadastramento_historico");
        migrationBuilder.DropColumn("observacoes_internas_criptografada", "recadastramentos");
        migrationBuilder.DropColumn("nome_indice", "recadastramento_titulares");
        migrationBuilder.DropColumn("campos_alterados", "recadastramento_historico");
        migrationBuilder.DropColumn("tipo", "recadastramento_historico");
        migrationBuilder.AddForeignKey(
            name: "FK_recadastramento_historico_recadastramentos_RecadastramentoId",
            table: "recadastramento_historico",
            column: "recadastramento_id",
            principalTable: "recadastramentos",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
