using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qfc.Socios.Migrations
{
    /// <inheritdoc />
    public partial class HistoricoRecadastramento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "recadastramento_historico",
                columns: table => new
                {
                    Id = table.Column<Guid>(name: "id", type: "uuid", nullable: false),
                    RecadastramentoId = table.Column<Guid>(name: "recadastramento_id", type: "uuid", nullable: false),
                    StatusAnterior = table.Column<int>(name: "status_anterior", type: "integer", nullable: true),
                    StatusNovo = table.Column<int>(name: "status_novo", type: "integer", nullable: false),
                    Observacao = table.Column<string>(name: "observacao", type: "character varying(1000)", maxLength: 1000, nullable: true),
                    AlteradoPor = table.Column<string>(name: "alterado_por", type: "character varying(80)", maxLength: 80, nullable: true),
                    AlteradoEm = table.Column<DateTimeOffset>(name: "alterado_em", type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recadastramento_historico", x => x.Id);
                    table.ForeignKey(
                        name: "FK_recadastramento_historico_recadastramentos_RecadastramentoId",
                        column: x => x.RecadastramentoId,
                        principalTable: "recadastramentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_recadastramento_historico_RecadastramentoId_AlteradoEm",
                table: "recadastramento_historico",
                columns: ["recadastramento_id", "alterado_em"]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "recadastramento_historico");
        }
    }
}
