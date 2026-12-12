using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Desenhos.Infrastructure.Migrations
{
    public partial class RegistrarDecisaoRevisao : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DecididaEm",
                table: "Revisoes",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoRejeicao",
                table: "Revisoes",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DecididaEm",
                table: "Revisoes");

            migrationBuilder.DropColumn(
                name: "MotivoRejeicao",
                table: "Revisoes");
        }
    }
}
