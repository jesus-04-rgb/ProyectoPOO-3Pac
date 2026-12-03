using Donors777.API.Dtos.Common;
using Donors777.API.Dtos.Donadores;
using Donors777.API.Services.Donadores;
using Microsoft.AspNetCore.Mvc;

namespace Donors777.API.Controllers
{
    [Route("api/donadores")]
    [ApiController]
    public class DonadoresController : ControllerBase
    {
        private readonly IDonadorService _donadorService;

        public DonadoresController(IDonadorService donadorService)
        {
            _donadorService = donadorService;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseDto<PageDto<ResponseDonadorDto>>>> GetAll(
            string searchTerm = "", int page = 1, int pageSize = 10)
        {
            var response = await _donadorService.GetPageAsync(searchTerm, page, pageSize);

            return StatusCode(response.StatusCode, new ResponseDto<PageDto<ResponseDonadorDto>>
            {
                Status = response.Status,
                Message = response.Message,
                Data = response.Data
            });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDto<ResponseDonadorDto>>> GetOne(int id)
        {
            var response = await _donadorService.GetOneByIdAsync(id);

            return StatusCode(response.StatusCode, new ResponseDto<ResponseDonadorDto>
            {
                Status = response.Status,
                Message = response.Message,
                Data = response.Data
            });
        }

        [HttpPost]
        public async Task<ActionResult<ResponseDto<ResponseDonadorDto>>> Post([FromBody] CreateDonadorDto dto)
        {
            var response = await _donadorService.CreateAsync(dto);

            return StatusCode(response.StatusCode, new ResponseDto<ResponseDonadorDto>
            {
                Status = response.Status,
                Message = response.Message,
                Data = response.Data
            });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseDto<ResponseDonadorDto>>> Put(int id, [FromBody] UpdateDonadorDto dto)
        {
            var response = await _donadorService.EditAsync(id, dto);

            return StatusCode(response.StatusCode, new ResponseDto<ResponseDonadorDto>
            {
                Status = response.Status,
                Message = response.Message,
                Data = response.Data
            });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseDto<ResponseDonadorDto>>> Delete(int id)
        {
            var response = await _donadorService.DeleteAsync(id);

            return StatusCode(response.StatusCode, new ResponseDto<ResponseDonadorDto>
            {
                Status = response.Status,
                Message = response.Message,
                Data = response.Data
            });
        }
    }
}