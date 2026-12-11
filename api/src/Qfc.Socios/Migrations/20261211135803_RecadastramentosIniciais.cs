using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qfc.Socios.Migrations
{
    /// <inheritdoc />
    public partial class RecadastramentosIniciais : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "recadastramentos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Protocolo = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    RecebidoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    PoliticaPrivacidadeVersao = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ConsentimentoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    IdempotencyKeyHash = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recadastramentos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "recadastramento_dependentes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RecadastramentoId = table.Column<Guid>(type: "uuid", nullable: false),
                    NomeCriptografado = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    Parentesco = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    DataNascimentoCriptografada = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recadastramento_dependentes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_recadastramento_dependentes_recadastramentos_Recadastrament~",
                        column: x => x.RecadastramentoId,
                        principalTable: "recadastramentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "recadastramento_enderecos",
                columns: table => new
                {
                    RecadastramentoId = table.Column<Guid>(type: "uuid", nullable: false),
                    CepCriptografado = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    LogradouroCriptografado = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    NumeroCriptografado = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ComplementoCriptografado = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    BairroCriptografado = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    CidadeCriptografada = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    UfCriptografada = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recadastramento_enderecos", x => x.RecadastramentoId);
                    table.ForeignKey(
                        name: "FK_recadastramento_enderecos_recadastramentos_RecadastramentoId",
                        column: x => x.RecadastramentoId,
                        principalTable: "recadastramentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "recadastramento_titulares",
                columns: table => new
                {
                    RecadastramentoId = table.Column<Guid>(type: "uuid", nullable: false),
                    NomeCriptografado = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    DataNascimentoCriptografada = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    CpfCriptografado = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    CpfIndice = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    EmailCriptografado = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    EmailIndice = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    TelefoneCriptografado = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    TelefoneIndice = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    NumeroTituloCriptografado = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    CategoriaTitulo = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Whatsapp = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recadastramento_titulares", x => x.RecadastramentoId);
                    table.ForeignKey(
                        name: "FK_recadastramento_titulares_recadastramentos_RecadastramentoId",
                        column: x => x.RecadastramentoId,
                        principalTable: "recadastramentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_recadastramento_dependentes_RecadastramentoId",
                table: "recadastramento_dependentes",
                column: "RecadastramentoId");

            migrationBuilder.CreateIndex(
                name: "IX_recadastramento_titulares_CpfIndice",
                table: "recadastramento_titulares",
                column: "CpfIndice");

            migrationBuilder.CreateIndex(
                name: "IX_recadastramento_titulares_EmailIndice",
                table: "recadastramento_titulares",
                column: "EmailIndice");

            migrationBuilder.CreateIndex(
                name: "IX_recadastramento_titulares_TelefoneIndice",
                table: "recadastramento_titulares",
                column: "TelefoneIndice");

            migrationBuilder.CreateIndex(
                name: "IX_recadastramentos_IdempotencyKeyHash",
                table: "recadastramentos",
                column: "IdempotencyKeyHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_recadastramentos_Protocolo",
                table: "recadastramentos",
                column: "Protocolo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "recadastramento_dependentes");

            migrationBuilder.DropTable(
                name: "recadastramento_enderecos");

            migrationBuilder.DropTable(
                name: "recadastramento_titulares");

            migrationBuilder.DropTable(
                name: "recadastramentos");
        }
    }
}
