using Donors777.API.Constants;
using Donors777.API.Database;
using Donors777.API.Dtos.Common;
using Donors777.API.Dtos.Donadores;
using Donors777.API.Dtos.SolicitudesSangre;
using Donors777.API.Entities;
using Donors777.API.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Donors777.API.Services.SolicitudesSangre
{
    public class SolicitudSangreService : ISolicitudSangreService
    {
        private readonly BloodDonationDbContext _context;
        private const int PAGE_SIZE = 10;
        private const int PAGE_SIZE_LIMIT = 100;

        public SolicitudSangreService(BloodDonationDbContext context)
        {
            _context = context;
        }

        // Obtener y buscar solicitudes con paginación
        public async Task<ResponseDto<PageDto<ResponseSolicitudSangreDto>>> GetPageAsync(
            string searchTerm = "",
            int page = 1,
            int pageSize = 10
        )
        {
            page = Math.Abs(page);
            pageSize = Math.Abs(pageSize);

            page = page <= 0 ? 1 : page;
            pageSize = pageSize <= 0 ? PAGE_SIZE : pageSize;
            pageSize = pageSize > PAGE_SIZE_LIMIT ? PAGE_SIZE_LIMIT : pageSize;

            int startIndex = (page - 1) * pageSize;

            IQueryable<SolicitudSangreEntity> solicitudQuery = _context.SolicitudesSangre
                .AsNoTracking()
                .Include(s => s.Donador);

            // Buscar por paciente, sangre, hospital, contacto, ciudad o estado
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower().Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u").Replace("ñ", "n").Replace("ü", "u");

                if (Guid.TryParse(searchTerm, out Guid idBuscado))
                {
                    solicitudQuery = solicitudQuery.Where(s => s.Id == idBuscado);
                }
                else if (searchTerm == "activa" || searchTerm == "true")
                {
                    solicitudQuery = solicitudQuery.Where(s => s.Status);
                }
                else if (searchTerm == "atendida" || searchTerm == "false")
                {
                    solicitudQuery = solicitudQuery.Where(s => !s.Status);
                }
                else
                {
                    solicitudQuery = solicitudQuery.Where(s =>
                        (
                            s.FirstName + " " +
                            s.LastName + " " +
                            s.BloodType + " " +
                            s.Hospital + " " +
                            s.Contact + " " +
                            s.City
                        )
                        .ToLower().Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u").Replace("Á", "a").Replace("É", "e").Replace("Í", "i").Replace("Ó", "o").Replace("Ú", "u").Replace("ñ", "n").Replace("Ñ", "n").Replace("ü", "u")
                        .Contains(searchTerm)
                    );
                }
            }

            int totalRows = await solicitudQuery.CountAsync();

            var solicitudesEntity = await solicitudQuery
                .OrderByDescending(s => s.FechaCreacion)
                .Skip(startIndex)
                .Take(pageSize)
                .ToListAsync();

            var solicitudesDto = solicitudesEntity
                .Select(SolicitudSangreMapper.ToDto)
                .ToList();

            int totalPages = (int)Math.Ceiling(totalRows / (double)pageSize);

            var pageData = new PageDto<ResponseSolicitudSangreDto>
            {
                CurrentPage = page,
                PageSize = pageSize,
                TotalItems = totalRows,
                TotalPages = totalPages,
                HasPreviousPage = page > 1,
                HasNextPage = page < totalPages,
                Items = solicitudesDto
            };

            return new ResponseDto<PageDto<ResponseSolicitudSangreDto>>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = totalRows > 0
                    ? ResponseMessageConstant.RECORDS_FOUND
                    : ResponseMessageConstant.SOLICITUDES_NOT_FOUND,
                Data = pageData
            };
        }

        // aqui se obtiene una sola solicitud por su Id (con el nombre del donador si ya tiene uno asignado)
        public async Task<ResponseDto<ResponseSolicitudSangreDto>> GetByIdAsync(Guid id)
        {
            var solicitud = await _context.SolicitudesSangre
                .AsNoTracking()
                .Include(s => s.Donador)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitud is null)
            {
                return new ResponseDto<ResponseSolicitudSangreDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.SOLICITUD_NOT_FOUND,
                    Data = null
                };
            }

            return new ResponseDto<ResponseSolicitudSangreDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = ResponseMessageConstant.SOLICITUD_FOUND,
                Data = SolicitudSangreMapper.ToDto(solicitud)
            };
        }

        // aqui se crea una solicitud y devuelve los donantes disponibles compatibles
        public async Task<ResponseDto<CreateSolicitudResponseDto>> CreateAsync(CreateSolicitudSangreDto dto)
        {
            var solicitud = SolicitudSangreMapper.ToEntity(dto);

            _context.SolicitudesSangre.Add(solicitud);
            await _context.SaveChangesAsync();

            var donantes = await BuscarDonantesDisponiblesAsync(solicitud.BloodType);

            return new ResponseDto<CreateSolicitudResponseDto>
            {
                StatusCode = HttpStatusCode.CREATED,
                Status = true,
                Message = donantes.Count > 0
                    ? "Solicitud creada. Se encontraron donantes disponibles."
                    : "Solicitud creada, pero no se encontraron donantes disponibles.",
                Data = new CreateSolicitudResponseDto
                {
                    Solicitud = SolicitudSangreMapper.ToDto(solicitud),
                    DonantesDisponibles = donantes.Select(DonadorMapper.EntityToOneDto).ToList()
                }
            };
        }

        // aqui se edita una solicitud existente
        public async Task<ResponseDto<ResponseSolicitudSangreDto>> UpdateAsync(Guid id, UpdateSolicitudSangreDto dto)
        {
            var solicitud = await _context.SolicitudesSangre
                .Include(s => s.Donador)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitud is null)
            {
                return new ResponseDto<ResponseSolicitudSangreDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.SOLICITUD_NOT_FOUND
                };
            }

            SolicitudSangreMapper.UpdateEntity(dto, solicitud);
            await _context.SaveChangesAsync();

            return new ResponseDto<ResponseSolicitudSangreDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = "Solicitud actualizada correctamente.",
                Data = SolicitudSangreMapper.ToDto(solicitud)
            };
        }

        // aqui se elimina una solicitud (si tenía donador, se libera)
        public async Task<ResponseDto<bool>> DeleteAsync(Guid id)
        {
            var solicitud = await _context.SolicitudesSangre.FindAsync(id);

            if (solicitud is null)
            {
                return new ResponseDto<bool>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.SOLICITUD_NOT_FOUND,
                    Data = false
                };
            }

            // Si la solicitud tiene un donador asignado, se libera
            if (solicitud.DonadorId.HasValue)
            {
                var donador = await _context.Donadores
                    .FirstOrDefaultAsync(d => d.Id == solicitud.DonadorId.Value);

                if (donador is not null)
                {
                    donador.Disponible = true;
                    donador.FechaActualizacion = DateTime.UtcNow;
                }
            }

            _context.SolicitudesSangre.Remove(solicitud);
            await _context.SaveChangesAsync();

            return new ResponseDto<bool>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = "Solicitud eliminada correctamente.",
                Data = true
            };
        }

        // aqui se obtienen los donantes disponibles con el mismo tipo de sangre de la solicitud
        public async Task<ResponseDto<List<ResponseDonadorDto>>> GetDonantesDisponiblesAsync(Guid solicitudId)
        {
            var solicitud = await _context.SolicitudesSangre
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == solicitudId);

            if (solicitud is null)
            {
                return new ResponseDto<List<ResponseDonadorDto>>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.SOLICITUD_NOT_FOUND,
                    Data = new List<ResponseDonadorDto>()
                };
            }

            if (!solicitud.Status)
            {
                return new ResponseDto<List<ResponseDonadorDto>>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message = "La solicitud ya fue atendida.",
                    Data = new List<ResponseDonadorDto>()
                };
            }

            var donadores = await BuscarDonantesDisponiblesAsync(solicitud.BloodType);

            return new ResponseDto<List<ResponseDonadorDto>>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = donadores.Count > 0
                    ? "Se encontraron donadores disponibles."
                    : "No hay donadores disponibles.",
                Data = donadores.Select(DonadorMapper.EntityToOneDto).ToList()
            };
        }

        // aqui se asigna un donador a una solicitud
        public async Task<ResponseDto<ResponseSolicitudSangreDto>> AsignarDonadorAsync(Guid solicitudId, Guid donadorId)
        {
            var solicitud = await _context.SolicitudesSangre
                .FirstOrDefaultAsync(s => s.Id == solicitudId);

            if (solicitud is null)
            {
                return new ResponseDto<ResponseSolicitudSangreDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.SOLICITUD_NOT_FOUND
                };
            }

            if (!solicitud.Status)
            {
                return new ResponseDto<ResponseSolicitudSangreDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message = ResponseMessageConstant.DONADOR_ALREADY_ASSIGNED
                };
            }

            var donador = await _context.Donadores
                .FirstOrDefaultAsync(d => d.Id == donadorId);

            if (donador is null)
            {
                return new ResponseDto<ResponseSolicitudSangreDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = "Donador no encontrado."
                };
            }

            if (!donador.Disponible)
            {
                return new ResponseDto<ResponseSolicitudSangreDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message = ResponseMessageConstant.DONADOR_NOT_AVAILABLE
                };
            }

            var tipoSolicitud = solicitud.BloodType.Trim().ToUpper();
            var tipoDonador = (donador.TipoSangre ?? string.Empty).Trim().ToUpper();

            if (tipoSolicitud != tipoDonador)
            {
                return new ResponseDto<ResponseSolicitudSangreDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message = ResponseMessageConstant.BLOOD_TYPE_INCOMPATIBLE
                };
            }

            solicitud.DonadorId = donador.Id;
            solicitud.Donador = donador;
            solicitud.Status = false;
            solicitud.FechaActualizacion = DateTime.UtcNow;

            donador.Disponible = false;
            donador.FechaActualizacion = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new ResponseDto<ResponseSolicitudSangreDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = ResponseMessageConstant.DONADOR_ASSIGNED,
                Data = SolicitudSangreMapper.ToDto(solicitud)
            };
        }

        // Busca donadores disponibles con el mismo tipo de sangre, ordenados por nombre
        private async Task<List<DonadorEntity>> BuscarDonantesDisponiblesAsync(string bloodType)
        {
            var tipoSangre = bloodType.Trim().ToUpper();

            return await _context.Donadores
                .AsNoTracking()
                .Where(d => d.Disponible && d.TipoSangre!.ToUpper() == tipoSangre)
                .OrderBy(d => d.Nombre)
                .ThenBy(d => d.Apellido)
                .ToListAsync();
        }
    }
}
