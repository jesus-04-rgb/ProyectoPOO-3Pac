using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Donors777.API.Migrations
{
    /// <inheritdoc />
    public partial class AgregarGenero : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "gender",
                table: "Solicitud_Sangre",
                type: "TEXT",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "gender",
                table: "Donadores",
                type: "TEXT",
                maxLength: 10,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "gender",
                table: "Solicitud_Sangre");

            migrationBuilder.DropColumn(
                name: "gender",
                table: "Donadores");
        }
    }
}
