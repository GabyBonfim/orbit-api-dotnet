using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Orbit.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarEmailSenhaAstronauta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EMAIL",
                table: "ASTRONAUTA",
                type: "TEXT",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SENHA",
                table: "ASTRONAUTA",
                type: "TEXT",
                maxLength: 120,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EMAIL",
                table: "ASTRONAUTA");

            migrationBuilder.DropColumn(
                name: "SENHA",
                table: "ASTRONAUTA");
        }
    }
}
