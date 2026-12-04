namespace Donors777.API.Dtos.Donadores
{
    // Lo que devuelve la API cuando se consulta un donador
    public class ResponseDonadorDto
    {
        public Guid Id { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? DNI { get; set; }
        public string? TipoSangre { get; set; }
        public string? Genero { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime? FechaUltimaDonacion { get; set; }
        public bool Disponible { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}