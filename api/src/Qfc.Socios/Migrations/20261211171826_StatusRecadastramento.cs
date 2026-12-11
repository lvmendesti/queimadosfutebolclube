using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qfc.Socios.Migrations
{
    /// <inheritdoc />
    public partial class StatusRecadastramento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "StatusAlteradoEm",
                table: "recadastramentos",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatusObservacao",
                table: "recadastramentos",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StatusAlteradoEm",
                table: "recadastramentos");

            migrationBuilder.DropColumn(
                name: "StatusObservacao",
                table: "recadastramentos");
        }
    }
}
