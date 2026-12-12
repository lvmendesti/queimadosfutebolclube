using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qfc.Socios.Migrations
{
    /// <inheritdoc />
    public partial class ProtocoloEmailRecadastramento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "recadastramento_emails",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    recadastramento_id = table.Column<Guid>(type: "uuid", nullable: false),
                    destinatario_criptografado = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    assunto = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    conteudo_html_criptografado = table.Column<string>(type: "text", nullable: false),
                    conteudo_texto_criptografado = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    tentativas = table.Column<int>(type: "integer", nullable: false),
                    criado_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    enviado_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ultimo_erro = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recadastramento_emails", x => x.id);
                    table.ForeignKey(
                        name: "FK_recadastramento_emails_recadastramentos_recadastramento_id",
                        column: x => x.recadastramento_id,
                        principalTable: "recadastramentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "recadastramento_sequencias",
                columns: table => new
                {
                    ano = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ultimo_numero = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recadastramento_sequencias", x => x.ano);
                });

            migrationBuilder.Sql(@"
DO $EF$
BEGIN
    IF EXISTS (
        SELECT 1 FROM recadastramentos
        GROUP BY \"Protocolo\"
        HAVING COUNT(*) > 1
    ) THEN
        RAISE EXCEPTION 'Não é possível ativar a sequência: há protocolos duplicados em recadastramentos.';
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_indexes
        WHERE schemaname = current_schema()
          AND indexname = 'IX_recadastramentos_Protocolo'
    ) THEN
        CREATE UNIQUE INDEX \"IX_recadastramentos_Protocolo\" ON recadastramentos (\"Protocolo\");
    END IF;
END $EF$;

INSERT INTO recadastramento_sequencias (ano, ultimo_numero)
SELECT 2026,
       GREATEST(
           COALESCE(MAX(CASE
               WHEN \"Protocolo\" ~ '^QFC-2026-[0-9]{6}$'
               THEN substring(\"Protocolo\" FROM 10 FOR 6)::integer
               ELSE 0
           END), 0),
           COUNT(*) FILTER (WHERE \"Protocolo\" LIKE 'QFC-2026-%')::integer
       )
FROM recadastramentos
ON CONFLICT (ano) DO NOTHING;");

            migrationBuilder.CreateIndex(
                name: "IX_recadastramento_emails_recadastramento_id",
                table: "recadastramento_emails",
                column: "recadastramento_id");

            migrationBuilder.CreateIndex(
                name: "IX_recadastramento_emails_status_criado_em",
                table: "recadastramento_emails",
                columns: new[] { "status", "criado_em" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "recadastramento_emails");

            migrationBuilder.DropTable(
                name: "recadastramento_sequencias");
        }
    }
}
