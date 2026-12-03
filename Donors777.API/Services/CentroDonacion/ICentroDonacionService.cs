using Donors777.API.Dtos.CentrosDonacion;
using Donors777.API.Dtos.Common;

namespace Donors777.API.Services.CentrosDonacion
{
    public interface ICentroDonacionService
    {
        Task<ResponseDto<PageDto<ResponseCentroDonacionDto>>> GetPageAsync(
            string searchTerm = "", int page = 1, int pageSize = 10);
        Task<ResponseDto<ResponseCentroDonacionDto>> GetOneByIdAsync(int id);
        Task<ResponseDto<ResponseCentroDonacionDto>> CreateAsync(CreateCentroDonacionDto dto);
        Task<ResponseDto<ResponseCentroDonacionDto>> EditAsync(int id, UpdateCentroDonacionDto dto);
        Task<ResponseDto<ResponseCentroDonacionDto>> DeleteAsync(int id);
    }
}