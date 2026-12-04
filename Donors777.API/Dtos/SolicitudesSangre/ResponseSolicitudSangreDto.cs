namespace Donors777.API.Dtos.SolicitudesSangre
{
    // Lo que devuelve la API cuando se consulta una solicitud
    public class ResponseSolicitudSangreDto
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? BloodType { get; set; }
        public string? Gender { get; set; }
        public string? Hospital { get; set; }
        public string? Contact { get; set; }
        public string? City { get; set; }
        public bool Status { get; set; }
        public Guid? DonadorId { get; set; }
        public string? DonadorNombre { get; set; }   // null si aun no tiene donador
        public DateTime FechaCreacion { get; set; }
    }
}