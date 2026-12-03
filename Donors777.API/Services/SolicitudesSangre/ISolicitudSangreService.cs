using Donors777.API.Dtos.Common;
using Donors777.API.Dtos.Donadores;
using Donors777.API.Dtos.SolicitudesSangre;

namespace Donors777.API.Services.SolicitudesSangre
{
    public interface ISolicitudSangreService
    {
        Task<ResponseDto<PageDto<ResponseSolicitudSangreDto>>> GetPageAsync(string searchTerm = "", int page = 1, int pageSize = 10);
        Task<ResponseDto<CreateSolicitudResponseDto>> GetByIdAsync(int id);
        Task<ResponseDto<CreateSolicitudResponseDto>> CreateAsync(CreateSolicitudSangreDto dto);
        Task<ResponseDto<ResponseSolicitudSangreDto>> UpdateAsync(int id, UpdateSolicitudSangreDto dto);
        Task<ResponseDto<bool>> DeleteAsync(int id);
        Task<ResponseDto<List<ResponseDonadorDto>>> GetDonantesDisponiblesAsync(int solicitudId);
        Task<ResponseDto<ResponseSolicitudSangreDto>> AsignarDonadorAsync(int solicitudId, int donadorId);
    }
}
