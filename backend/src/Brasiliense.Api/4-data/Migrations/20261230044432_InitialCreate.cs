using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Brasiliense.Api._4data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TABELA_CIDADE",
                columns: table => new
                {
                    CODIGO_CIDADE = table.Column<int>(type: "int", nullable: false),
                    NOME_CIDADE = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    ESTADO = table.Column<string>(type: "char(2)", maxLength: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TABELA_CIDADE", x => x.CODIGO_CIDADE);
                });

            migrationBuilder.CreateTable(
                name: "TABELA_EDIFICIO",
                columns: table => new
                {
                    CODIGO_EDIFICIO = table.Column<int>(type: "int", nullable: false),
                    NOME_EDIFICIO = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    ANDARES = table.Column<int>(type: "int", nullable: false),
                    CODIGO_CIDADE = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TABELA_EDIFICIO", x => x.CODIGO_EDIFICIO);
                    table.ForeignKey(
                        name: "FK_TABELA_EDIFICIO_TABELA_CIDADE_CODIGO_CIDADE",
                        column: x => x.CODIGO_CIDADE,
                        principalTable: "TABELA_CIDADE",
                        principalColumn: "CODIGO_CIDADE",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "TABELA_APARTAMENTO",
                columns: table => new
                {
                    CODIGO_APARTAMENTO = table.Column<int>(type: "int", nullable: false),
                    CODIGO_EDIFICIO = table.Column<int>(type: "int", nullable: false),
                    METRAGEM = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ANDAR = table.Column<int>(type: "int", nullable: false),
                    NUMERO_QUARTOS = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TABELA_APARTAMENTO", x => x.CODIGO_APARTAMENTO);
                    table.ForeignKey(
                        name: "FK_TABELA_APARTAMENTO_TABELA_EDIFICIO_CODIGO_EDIFICIO",
                        column: x => x.CODIGO_EDIFICIO,
                        principalTable: "TABELA_EDIFICIO",
                        principalColumn: "CODIGO_EDIFICIO",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "TABELA_PAGAMENTOS_CONDOMINIO",
                columns: table => new
                {
                    CODIGO_PAGAMENTO = table.Column<int>(type: "int", nullable: false),
                    CODIGO_APARTAMENTO = table.Column<int>(type: "int", nullable: false),
                    DATA_PAGAMENTO = table.Column<DateTime>(type: "datetime", nullable: false),
                    VALOR_PAGAMENTO = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TABELA_PAGAMENTOS_CONDOMINIO", x => x.CODIGO_PAGAMENTO);
                    table.ForeignKey(
                        name: "FK_TABELA_PAGAMENTOS_CONDOMINIO_TABELA_APARTAMENTO_CODIGO_APARTAMENTO",
                        column: x => x.CODIGO_APARTAMENTO,
                        principalTable: "TABELA_APARTAMENTO",
                        principalColumn: "CODIGO_APARTAMENTO",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TABELA_APARTAMENTO_CODIGO_EDIFICIO",
                table: "TABELA_APARTAMENTO",
                column: "CODIGO_EDIFICIO");

            migrationBuilder.CreateIndex(
                name: "IX_TABELA_EDIFICIO_CODIGO_CIDADE",
                table: "TABELA_EDIFICIO",
                column: "CODIGO_CIDADE");

            migrationBuilder.CreateIndex(
                name: "IX_TABELA_PAGAMENTOS_CONDOMINIO_CODIGO_APARTAMENTO",
                table: "TABELA_PAGAMENTOS_CONDOMINIO",
                column: "CODIGO_APARTAMENTO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TABELA_PAGAMENTOS_CONDOMINIO");

            migrationBuilder.DropTable(
                name: "TABELA_APARTAMENTO");

            migrationBuilder.DropTable(
                name: "TABELA_EDIFICIO");

            migrationBuilder.DropTable(
                name: "TABELA_CIDADE");
        }
    }
}
