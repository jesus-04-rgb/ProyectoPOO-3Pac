using Donors777.API.Dtos.Common;
using Donors777.API.Dtos.Donadores;
using Donors777.API.Dtos.SolicitudesSangre;
using Donors777.API.Services.SolicitudesSangre;
using Microsoft.AspNetCore.Mvc;

namespace Donors777.API.Controllers
{
    [ApiController]
    [Route("api/solicitudes-sangre")]
    public class SolicitudesSangreController : ControllerBase
    {
        private readonly ISolicitudSangreService _solicitudSangreService;

        public SolicitudesSangreController(
            ISolicitudSangreService solicitudSangreService
        )
        {
            _solicitudSangreService = solicitudSangreService;
        }


        // esto sirve para obtener y buscar solicitudes con paginacion
        [HttpGet]
        public async Task<ActionResult<ResponseDto<PageDto<ResponseSolicitudSangreDto>>>> GetAll(
            [FromQuery] string searchTerm = "",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10
        )
        {
            var response = await _solicitudSangreService.GetPageAsync(
                searchTerm,
                page,
                pageSize
            );

            return StatusCode(response.StatusCode, response);
        }

        // GET: api/solicitudes-sangre/{id}
        // Obtener una solicitud junto con los donantes disponibles
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ResponseDto<CreateSolicitudResponseDto>>> GetById(Guid id)
        {
            var response = await _solicitudSangreService.GetByIdAsync(id);

            return StatusCode(response.StatusCode, response);
        }

        // POST: api/solicitudes-sangre
        // Crear una solicitud y devolver los donantes disponibles compatibles
        [HttpPost]
        public async Task<ActionResult<ResponseDto<CreateSolicitudResponseDto>>> Create(
            [FromBody] CreateSolicitudSangreDto dto
        )
        {
            var response = await _solicitudSangreService.CreateAsync(dto);

            return StatusCode(response.StatusCode, response);
        }

        // PUT: api/solicitudes-sangre/{id}
        // Editar una solicitud existente
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ResponseDto<ResponseSolicitudSangreDto>>> Update(
            Guid id,
            [FromBody] UpdateSolicitudSangreDto dto
        )
        {
            var response = await _solicitudSangreService.UpdateAsync(id, dto);

            return StatusCode(response.StatusCode, response);
        }

        // DELETE: api/solicitudes-sangre/{id}
        // Eliminar una solicitud
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ResponseDto<bool>>> Delete(Guid id)
        {
            var response = await _solicitudSangreService.DeleteAsync(id);

            return StatusCode(response.StatusCode, response);
        }

        // GET: api/solicitudes-sangre/{id}/donadores-disponibles
        // Donantes disponibles con tipo de sangre compatible para la solicitud
        [HttpGet("{id:guid}/donadores-disponibles")]
        public async Task<ActionResult<ResponseDto<List<ResponseDonadorDto>>>> GetDonadoresDisponibles(Guid id)
        {
            var response = await _solicitudSangreService.GetDonantesDisponiblesAsync(id);

            return StatusCode(response.StatusCode, response);
        }

        // PUT: api/solicitudes-sangre/asignar-donador
        // Asignar un donador a una solicitud
        [HttpPut("asignar-donador")]
        public async Task<ActionResult<ResponseDto<ResponseSolicitudSangreDto>>> AsignarDonador(
            [FromBody] AsignarDonadorDto dto
        )
        {
            var response = await _solicitudSangreService.AsignarDonadorAsync(
                dto.SolicitudId,
                dto.DonadorId
            );

            return StatusCode(response.StatusCode, response);
        }
    }
}
