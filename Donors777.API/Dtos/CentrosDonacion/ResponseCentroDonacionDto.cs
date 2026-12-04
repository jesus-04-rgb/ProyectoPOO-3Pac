namespace Donors777.API.Dtos.CentrosDonacion
{
    public class ResponseCentroDonacionDto
    {
        public Guid Id { get; set; }
        public string? Nombre { get; set; }
        public string? Direccion { get; set; }
        public string? Ciudad { get; set; }
        public string? Telefono { get; set; }
        public string? HorarioAtencion { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}