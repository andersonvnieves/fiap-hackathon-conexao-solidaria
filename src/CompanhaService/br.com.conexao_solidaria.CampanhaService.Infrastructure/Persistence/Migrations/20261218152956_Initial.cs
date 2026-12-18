using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace br.com.conexao_solidaria.CampanhaService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Campanhas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TITULO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DESCRICAO = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DATA_INICIO = table.Column<DateOnly>(type: "date", nullable: false),
                    DATA_FIM = table.Column<DateOnly>(type: "date", nullable: false),
                    META_FINANCEIRA = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    STATUS_CAMPANHA = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Campanhas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IntencoesDoacao",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDEMPOTENCY_KEY = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ID_CAMPANHA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ID_DOADOR = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VALOR_DOACAO = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    STATUS_INTENCAO_DOACAO = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TIMESTAMP = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IntencoesDoacao", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IntencoesDoacao_IDEMPOTENCY_KEY",
                table: "IntencoesDoacao",
                column: "IDEMPOTENCY_KEY",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Campanhas");

            migrationBuilder.DropTable(
                name: "IntencoesDoacao");
        }
    }
}
