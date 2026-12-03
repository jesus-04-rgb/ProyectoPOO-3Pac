using Donors777.API.Dtos.CentrosDonacion;
using Donors777.API.Dtos.Common;
using Donors777.API.Services.CentrosDonacion;
using Microsoft.AspNetCore.Mvc;

namespace Donors777.API.Controllers
{
    [Route("api/centrosdonacion")]
    [ApiController]
    public class CentrosDonacionController : ControllerBase
    {
        private readonly ICentroDonacionService _centroService;

        public CentrosDonacionController(ICentroDonacionService centroService)
        {
            _centroService = centroService;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseDto<PageDto<ResponseCentroDonacionDto>>>> GetAll(
            string searchTerm = "", int page = 1, int pageSize = 10)
        {
            var response = await _centroService.GetPageAsync(searchTerm, page, pageSize);

            return StatusCode(response.StatusCode, new ResponseDto<PageDto<ResponseCentroDonacionDto>>
            {
                Status = response.Status,
                Message = response.Message,
                Data = response.Data
            });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDto<ResponseCentroDonacionDto>>> GetOne(int id)
        {
            var response = await _centroService.GetOneByIdAsync(id);

            return StatusCode(response.StatusCode, new ResponseDto<ResponseCentroDonacionDto>
            {
                Status = response.Status,
                Message = response.Message,
                Data = response.Data
            });
        }

        [HttpPost]
        public async Task<ActionResult<ResponseDto<ResponseCentroDonacionDto>>> Post([FromBody] CreateCentroDonacionDto dto)
        {
            var response = await _centroService.CreateAsync(dto);

            return StatusCode(response.StatusCode, new ResponseDto<ResponseCentroDonacionDto>
            {
                Status = response.Status,
                Message = response.Message,
                Data = response.Data
            });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseDto<ResponseCentroDonacionDto>>> Put(int id, [FromBody] UpdateCentroDonacionDto dto)
        {
            var response = await _centroService.EditAsync(id, dto);

            return StatusCode(response.StatusCode, new ResponseDto<ResponseCentroDonacionDto>
            {
                Status = response.Status,
                Message = response.Message,
                Data = response.Data
            });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseDto<ResponseCentroDonacionDto>>> Delete(int id)
        {
            var response = await _centroService.DeleteAsync(id);

            return StatusCode(response.StatusCode, new ResponseDto<ResponseCentroDonacionDto>
            {
                Status = response.Status,
                Message = response.Message,
                Data = response.Data
            });
        }
    }
}