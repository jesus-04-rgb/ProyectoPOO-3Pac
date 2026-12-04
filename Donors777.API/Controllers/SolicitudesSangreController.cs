using Donors777.API.Constants;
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

       
        // nos sirve para encontrar una sola solicitud por su Id
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDto<ResponseSolicitudSangreDto>>> GetById(string id)
        {
            // Si el id no tiene formato de GUID, se responde que la solicitud no existe
            if (!Guid.TryParse(id, out Guid solicitudId))
            {
                return StatusCode(HttpStatusCode.NOT_FOUND, new ResponseDto<ResponseSolicitudSangreDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.SOLICITUD_NOT_FOUND,
                    Data = null
                });
            }

            var response = await _solicitudSangreService.GetByIdAsync(solicitudId);

            return StatusCode(response.StatusCode, response);
        }

    
        // se crea una solicitud y devuelve los donantes disponibles compatibles
        [HttpPost]
        public async Task<ActionResult<ResponseDto<CreateSolicitudResponseDto>>> Create(
            [FromBody] CreateSolicitudSangreDto dto
        )
        {
            var response = await _solicitudSangreService.CreateAsync(dto);

            return StatusCode(response.StatusCode, response);
        }

        
        // aqui edita o modifica una solicitud existente
        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseDto<ResponseSolicitudSangreDto>>> Update(
            Guid id,
            [FromBody] UpdateSolicitudSangreDto dto
        )
        {
            var response = await _solicitudSangreService.UpdateAsync(id, dto);

            return StatusCode(response.StatusCode, response);
        }

       
        // Elimina una solicitud
        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseDto<bool>>> Delete(Guid id)
        {
            var response = await _solicitudSangreService.DeleteAsync(id);

            return StatusCode(response.StatusCode, response);
        }

        // Donantes disponibles con tipo de sangre compatible para la solicitud
        [HttpGet("{id}/donadores-disponibles")]
        public async Task<ActionResult<ResponseDto<List<ResponseDonadorDto>>>> GetDonadoresDisponibles(Guid id)
        {
            var response = await _solicitudSangreService.GetDonantesDisponiblesAsync(id);

            return StatusCode(response.StatusCode, response);
        }

        
        // aqui se asigna un donador a una solicitud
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
