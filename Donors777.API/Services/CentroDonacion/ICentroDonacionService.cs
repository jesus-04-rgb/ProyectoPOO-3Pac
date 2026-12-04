using Donors777.API.Dtos.CentrosDonacion;
using Donors777.API.Dtos.Common;

namespace Donors777.API.Services.CentrosDonacion
{
    public interface ICentroDonacionService
    {
        Task<ResponseDto<PageDto<ResponseCentroDonacionDto>>> GetPageAsync(
            string searchTerm = "", int page = 1, int pageSize = 10);
        Task<ResponseDto<ResponseCentroDonacionDto>> GetOneByIdAsync(Guid id);
        Task<ResponseDto<ResponseCentroDonacionDto>> CreateAsync(CreateCentroDonacionDto dto);
        Task<ResponseDto<ResponseCentroDonacionDto>> EditAsync(Guid id, UpdateCentroDonacionDto dto);
        Task<ResponseDto<ResponseCentroDonacionDto>> DeleteAsync(Guid id);
    }
}