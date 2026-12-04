using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Donors777.API.Migrations
{
    /// <inheritdoc />
    public partial class RenombrarColumnasNombre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nombre",
                table: "Donadores",
                newName: "first_name");

            migrationBuilder.RenameColumn(
                name: "Apellido",
                table: "Donadores",
                newName: "last_name");

            migrationBuilder.RenameColumn(
                name: "Nombre",
                table: "CentrosDonacion",
                newName: "name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "last_name",
                table: "Donadores",
                newName: "Apellido");

            migrationBuilder.RenameColumn(
                name: "first_name",
                table: "Donadores",
                newName: "Nombre");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "CentrosDonacion",
                newName: "Nombre");
        }
    }
}
