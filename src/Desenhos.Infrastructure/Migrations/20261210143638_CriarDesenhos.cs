using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Desenhos.Infrastructure.Migrations
{
    public partial class CriarDesenhos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Desenhos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Desenhos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Desenhos_Codigo",
                table: "Desenhos",
                column: "Codigo",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Desenhos");
        }
    }
}
