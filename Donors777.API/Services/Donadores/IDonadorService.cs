using Donors777.API.Dtos.Common;
using Donors777.API.Dtos.Donadores;

namespace Donors777.API.Services.Donadores
{
    public interface IDonadorService
    {
        Task<ResponseDto<PageDto<ResponseDonadorDto>>> GetPageAsync(
            string searchTerm = "", int page = 1, int pageSize = 10);
        Task<ResponseDto<ResponseDonadorDto>> GetOneByIdAsync(Guid id);
        Task<ResponseDto<ResponseDonadorDto>> CreateAsync(CreateDonadorDto dto);
        Task<ResponseDto<ResponseDonadorDto>> EditAsync(Guid id, UpdateDonadorDto dto);
        Task<ResponseDto<ResponseDonadorDto>> DeleteAsync(Guid id);
    }
}