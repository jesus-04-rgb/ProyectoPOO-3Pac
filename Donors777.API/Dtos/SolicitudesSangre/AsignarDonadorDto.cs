using System.ComponentModel.DataAnnotations;

namespace Donors777.API.Dtos.SolicitudesSangre
{
    // Datos para asignar un donador a una solicitud
    public class AsignarDonadorDto
    {
        [Required(ErrorMessage = "La solicitud es obligatoria")]
        public Guid SolicitudId { get; set; }

        [Required(ErrorMessage = "El donador es obligatorio")]
        public Guid DonadorId { get; set; }
    }
}
