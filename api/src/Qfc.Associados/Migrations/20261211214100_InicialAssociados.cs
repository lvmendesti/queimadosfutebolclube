using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qfc.Associados.Migrations
{
    /// <inheritdoc />
    public partial class InicialAssociados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tipos_titulo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tipos_titulo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "associados",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TipoTituloId = table.Column<Guid>(type: "uuid", nullable: false),
                    NumeroTitulo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    NomeCriptografado = table.Column<string>(type: "text", nullable: false),
                    NomeHmac = table.Column<string>(type: "text", nullable: false),
                    CpfCriptografado = table.Column<string>(type: "text", nullable: false),
                    CpfHmac = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    DataNascimentoCriptografada = table.Column<string>(type: "text", nullable: false),
                    EmailCriptografado = table.Column<string>(type: "text", nullable: true),
                    EmailHmac = table.Column<string>(type: "text", nullable: true),
                    TelefoneCriptografado = table.Column<string>(type: "text", nullable: false),
                    TelefoneHmac = table.Column<string>(type: "text", nullable: false),
                    EnderecoCriptografado = table.Column<string>(type: "text", nullable: false),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_associados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_associados_tipos_titulo_TipoTituloId",
                        column: x => x.TipoTituloId,
                        principalTable: "tipos_titulo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "associado_dependentes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AssociadoId = table.Column<Guid>(type: "uuid", nullable: false),
                    NomeCriptografado = table.Column<string>(type: "text", nullable: false),
                    DataNascimentoCriptografada = table.Column<string>(type: "text", nullable: false),
                    Parentesco = table.Column<string>(type: "text", nullable: false),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_associado_dependentes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_associado_dependentes_associados_AssociadoId",
                        column: x => x.AssociadoId,
                        principalTable: "associados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "associado_recadastramentos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AssociadoId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecadastramentoId = table.Column<Guid>(type: "uuid", nullable: false),
                    AprovadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ResponsavelUsuarioId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_associado_recadastramentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_associado_recadastramentos_associados_AssociadoId",
                        column: x => x.AssociadoId,
                        principalTable: "associados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "email_outbox",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AssociadoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DestinatarioCriptografado = table.Column<string>(type: "text", nullable: false),
                    Assunto = table.Column<string>(type: "text", nullable: false),
                    ConteudoHtmlCriptografado = table.Column<string>(type: "text", nullable: false),
                    ConteudoTextoCriptografado = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Tentativas = table.Column<int>(type: "integer", nullable: false),
                    AgendadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EnviadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UltimoErro = table.Column<string>(type: "text", nullable: true),
                    CriadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_email_outbox", x => x.Id);
                    table.ForeignKey(
                        name: "FK_email_outbox_associados_AssociadoId",
                        column: x => x.AssociadoId,
                        principalTable: "associados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "idempotencias_associados",
                columns: table => new
                {
                    Chave = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RequestHash = table.Column<string>(type: "text", nullable: false),
                    AssociadoId = table.Column<Guid>(type: "uuid", nullable: false),
                    CriadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_idempotencias_associados", x => x.Chave);
                    table.ForeignKey(
                        name: "FK_idempotencias_associados_associados_AssociadoId",
                        column: x => x.AssociadoId,
                        principalTable: "associados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_associado_dependentes_AssociadoId",
                table: "associado_dependentes",
                column: "AssociadoId");

            migrationBuilder.CreateIndex(
                name: "IX_associado_recadastramentos_AssociadoId",
                table: "associado_recadastramentos",
                column: "AssociadoId");

            migrationBuilder.CreateIndex(
                name: "IX_associado_recadastramentos_RecadastramentoId",
                table: "associado_recadastramentos",
                column: "RecadastramentoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_associados_CpfHmac",
                table: "associados",
                column: "CpfHmac",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_associados_TipoTituloId_NumeroTitulo",
                table: "associados",
                columns: new[] { "TipoTituloId", "NumeroTitulo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_email_outbox_AssociadoId",
                table: "email_outbox",
                column: "AssociadoId");

            migrationBuilder.CreateIndex(
                name: "IX_idempotencias_associados_AssociadoId",
                table: "idempotencias_associados",
                column: "AssociadoId");

            migrationBuilder.CreateIndex(
                name: "IX_tipos_titulo_Codigo",
                table: "tipos_titulo",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tipos_titulo_Nome",
                table: "tipos_titulo",
                column: "Nome",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "associado_dependentes");

            migrationBuilder.DropTable(
                name: "associado_recadastramentos");

            migrationBuilder.DropTable(
                name: "email_outbox");

            migrationBuilder.DropTable(
                name: "idempotencias_associados");

            migrationBuilder.DropTable(
                name: "associados");

            migrationBuilder.DropTable(
                name: "tipos_titulo");
        }
    }
}
