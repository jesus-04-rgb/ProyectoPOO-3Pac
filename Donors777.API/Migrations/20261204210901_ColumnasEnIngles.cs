using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Donors777.API.Migrations
{
    /// <inheritdoc />
    public partial class ColumnasEnIngles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FechaCreacion",
                table: "Solicitud_Sangre",
                newName: "created_date");

            migrationBuilder.RenameColumn(
                name: "FechaActualizacion",
                table: "Solicitud_Sangre",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "TipoSangre",
                table: "Donadores",
                newName: "blood_type");

            migrationBuilder.RenameColumn(
                name: "Telefono",
                table: "Donadores",
                newName: "phone");

            migrationBuilder.RenameColumn(
                name: "FechaUltimaDonacion",
                table: "Donadores",
                newName: "last_donation_date");

            migrationBuilder.RenameColumn(
                name: "FechaNacimiento",
                table: "Donadores",
                newName: "birth_date");

            migrationBuilder.RenameColumn(
                name: "FechaCreacion",
                table: "Donadores",
                newName: "created_date");

            migrationBuilder.RenameColumn(
                name: "FechaActualizacion",
                table: "Donadores",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "Disponible",
                table: "Donadores",
                newName: "is_available");

            migrationBuilder.RenameColumn(
                name: "Correo",
                table: "Donadores",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "Telefono",
                table: "CentrosDonacion",
                newName: "phone");

            migrationBuilder.RenameColumn(
                name: "HorarioAtencion",
                table: "CentrosDonacion",
                newName: "opening_hours");

            migrationBuilder.RenameColumn(
                name: "FechaCreacion",
                table: "CentrosDonacion",
                newName: "created_date");

            migrationBuilder.RenameColumn(
                name: "FechaActualizacion",
                table: "CentrosDonacion",
                newName: "updated_date");

            migrationBuilder.RenameColumn(
                name: "Direccion",
                table: "CentrosDonacion",
                newName: "address");

            migrationBuilder.RenameColumn(
                name: "Ciudad",
                table: "CentrosDonacion",
                newName: "city");

            migrationBuilder.RenameColumn(
                name: "Activo",
                table: "CentrosDonacion",
                newName: "is_active");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "updated_date",
                table: "Solicitud_Sangre",
                newName: "FechaActualizacion");

            migrationBuilder.RenameColumn(
                name: "created_date",
                table: "Solicitud_Sangre",
                newName: "FechaCreacion");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                table: "Donadores",
                newName: "FechaActualizacion");

            migrationBuilder.RenameColumn(
                name: "phone",
                table: "Donadores",
                newName: "Telefono");

            migrationBuilder.RenameColumn(
                name: "last_donation_date",
                table: "Donadores",
                newName: "FechaUltimaDonacion");

            migrationBuilder.RenameColumn(
                name: "is_available",
                table: "Donadores",
                newName: "Disponible");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "Donadores",
                newName: "Correo");

            migrationBuilder.RenameColumn(
                name: "created_date",
                table: "Donadores",
                newName: "FechaCreacion");

            migrationBuilder.RenameColumn(
                name: "blood_type",
                table: "Donadores",
                newName: "TipoSangre");

            migrationBuilder.RenameColumn(
                name: "birth_date",
                table: "Donadores",
                newName: "FechaNacimiento");

            migrationBuilder.RenameColumn(
                name: "updated_date",
                table: "CentrosDonacion",
                newName: "FechaActualizacion");

            migrationBuilder.RenameColumn(
                name: "phone",
                table: "CentrosDonacion",
                newName: "Telefono");

            migrationBuilder.RenameColumn(
                name: "opening_hours",
                table: "CentrosDonacion",
                newName: "HorarioAtencion");

            migrationBuilder.RenameColumn(
                name: "is_active",
                table: "CentrosDonacion",
                newName: "Activo");

            migrationBuilder.RenameColumn(
                name: "created_date",
                table: "CentrosDonacion",
                newName: "FechaCreacion");

            migrationBuilder.RenameColumn(
                name: "city",
                table: "CentrosDonacion",
                newName: "Ciudad");

            migrationBuilder.RenameColumn(
                name: "address",
                table: "CentrosDonacion",
                newName: "Direccion");
        }
    }
}
