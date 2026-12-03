using System.ComponentModel.DataAnnotations;

namespace Donors777.API.Dtos.SolicitudesSangre
{
    // Datos para asignar un donador a una solicitud
    public class AsignarDonadorDto
    {
        [Required(ErrorMessage = "La solicitud es obligatoria")]
        [Range(1, int.MaxValue, ErrorMessage = "El id de la solicitud no es valido")]
        public int SolicitudId { get; set; }

        [Required(ErrorMessage = "El donador es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "El id del donador no es valido")]
        public int DonadorId { get; set; }
    }
}
