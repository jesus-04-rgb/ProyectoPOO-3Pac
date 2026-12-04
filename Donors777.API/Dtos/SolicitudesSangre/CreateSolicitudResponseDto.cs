using Donors777.API.Dtos.Donadores;

namespace Donors777.API.Dtos.SolicitudesSangre
{
    // esto es lo que devuelve la API al crear una solicitud
    // la solicitud creada y los donantes disponibles con tipo de sangre compatible
    public class CreateSolicitudResponseDto
    {
        public ResponseSolicitudSangreDto Solicitud { get; set; } = new();
        public List<ResponseDonadorDto> DonantesDisponibles { get; set; } = new();
    }
}