using Donors777.API.Constants;
using Donors777.API.Database;
using Donors777.API.Dtos.Common;
using Donors777.API.Dtos.Donadores;
using Donors777.API.Entities;
using Donors777.API.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Donors777.API.Services.Donadores
{
    public class DonadorService : IDonadorService
    {
        private readonly BloodDonationDbContext _context;
        private readonly int PAGE_SIZE;
        private readonly int PAGE_SIZE_LIMIT;

        public DonadorService(BloodDonationDbContext context, IConfiguration configuration)
        {
            _context = context;
            PAGE_SIZE = configuration.GetValue<int>("PageSize");
            PAGE_SIZE_LIMIT = configuration.GetValue<int>("PageSizeLimit");
        }

        // esta es una lista paginada con filtro de busqueda
        public async Task<ResponseDto<PageDto<ResponseDonadorDto>>> GetPageAsync(
            string searchTerm = "", int page = 1, int pageSize = 10)
        {
            page = Math.Abs(page);
            pageSize = Math.Abs(pageSize);

            pageSize = pageSize <= 0 ? PAGE_SIZE : pageSize;
            pageSize = pageSize > PAGE_SIZE_LIMIT ? PAGE_SIZE_LIMIT : pageSize;

            int startIndex = (page - 1) * pageSize;

            IQueryable<DonadorEntity> donadorQuery = _context.Donadores;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                // Si lo que se escribio es un GUID, se busca por Id
                if (Guid.TryParse(searchTerm, out Guid idBuscado))
                {
                    donadorQuery = donadorQuery.Where(d => d.Id == idBuscado);
                }
                else if (searchTerm.Length == 1 && char.IsLetter(searchTerm[0]))
                {
                    // Si se escribio una sola letra, se buscan los donadores disponibles cuyo nombre empieza con esa inicial
                    var inicial = searchTerm.Trim().ToLower().Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u").Replace("ñ", "n").Replace("ü", "u");

                    donadorQuery = donadorQuery
                        .Where(d => d.Disponible && d.Nombre!.ToLower().Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u").Replace("Á", "a").Replace("É", "e").Replace("Í", "i").Replace("Ó", "o").Replace("Ú", "u").Replace("ñ", "n").Replace("Ñ", "n").Replace("ü", "u").StartsWith(inicial));
                }
                else
                {
                    // Si no se busca por nombre, apellido, DNI o tipo de sangre 
                    var termino = searchTerm.Trim().ToLower().Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u").Replace("ñ", "n").Replace("ü", "u");

                    donadorQuery = donadorQuery
                        .Where(d => (d.Nombre + " " + d.Apellido + " " + d.DNI + " " + d.TipoSangre)
                        .ToLower().Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u").Replace("Á", "a").Replace("É", "e").Replace("Í", "i").Replace("Ó", "o").Replace("Ú", "u").Replace("ñ", "n").Replace("Ñ", "n").Replace("ü", "u")
                        .Contains(termino));
                }
            }

            int totalItems = await donadorQuery.CountAsync();

            var donadoresEntity = await donadorQuery
                .OrderBy(d => d.Nombre)
                .Skip(startIndex)
                .Take(pageSize)
                .ToListAsync();

            return new ResponseDto<PageDto<ResponseDonadorDto>>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = totalItems > 0
                    ? ResponseMessageConstant.RECORDS_FOUND
                    : ResponseMessageConstant.DONADORES_NOT_FOUND,
                Data = new PageDto<ResponseDonadorDto>
                {
                    CurrentPage = page == 0 ? 1 : page,
                    PageSize = pageSize,
                    TotalItems = totalItems,
                    TotalPages = (int)Math.Ceiling((double)totalItems / pageSize),
                    HasNextPage = page < (int)Math.Ceiling((double)totalItems / pageSize),
                    HasPreviousPage = page > 1,
                    Items = DonadorMapper.ListEntityToListDto(donadoresEntity)
                }
            };
        }

        // Busca un donador por su Id
        public async Task<ResponseDto<ResponseDonadorDto>> GetOneByIdAsync(Guid id)
        {
            var entity = await _context.Donadores.FirstOrDefaultAsync(d => d.Id == id);

            if (entity is null)
            {
                return new ResponseDto<ResponseDonadorDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.DONADOR_NOT_FOUND
                };
            }

            return new ResponseDto<ResponseDonadorDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = ResponseMessageConstant.DONADOR_FOUND,
                Data = DonadorMapper.EntityToOneDto(entity)
            };
        }

        // Registra un nuevo donador
        public async Task<ResponseDto<ResponseDonadorDto>> CreateAsync(CreateDonadorDto dto)
        {
            // La edad debe estar entre 18 y 65 años
            if (!EdadValida(dto.FechaNacimiento))
            {
                return new ResponseDto<ResponseDonadorDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message = ResponseMessageConstant.DONADOR_INVALID_AGE
                };
            }

            // No se puede repetir el DNI
            bool dniExiste = await _context.Donadores.AnyAsync(d => d.DNI == dto.DNI);

            if (dniExiste)
            {
                return new ResponseDto<ResponseDonadorDto>
                {
                    StatusCode = HttpStatusCode.CONFLICT,
                    Status = false,
                    Message = ResponseMessageConstant.DONADOR_ALREADY_EXISTS
                };
            }

            var entity = DonadorMapper.CreateDtoToEntity(dto);

            _context.Donadores.Add(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<ResponseDonadorDto>
            {
                StatusCode = HttpStatusCode.CREATED,
                Status = true,
                Message = ResponseMessageConstant.CREATED,
                Data = DonadorMapper.EntityToOneDto(entity)
            };
        }

        // Edita un donador existente
        public async Task<ResponseDto<ResponseDonadorDto>> EditAsync(Guid id, UpdateDonadorDto dto)
        {
            var entity = await _context.Donadores.FirstOrDefaultAsync(d => d.Id == id);

            if (entity is null)
            {
                return new ResponseDto<ResponseDonadorDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.DONADOR_NOT_FOUND
                };
            }

            // La edad debe estar entre 18 y 65 años
            if (!EdadValida(dto.FechaNacimiento))
            {
                return new ResponseDto<ResponseDonadorDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message = ResponseMessageConstant.DONADOR_INVALID_AGE
                };
            }

            // No se puede usar un DNI que ya tenga otro donador
            bool dniExiste = await _context.Donadores.AnyAsync(d => d.DNI == dto.DNI && d.Id != id);

            if (dniExiste)
            {
                return new ResponseDto<ResponseDonadorDto>
                {
                    StatusCode = HttpStatusCode.CONFLICT,
                    Status = false,
                    Message = ResponseMessageConstant.DONADOR_ALREADY_EXISTS
                };
            }

            var entityToUpdate = DonadorMapper.EditDtoToEntity(dto, entity);
            entityToUpdate.FechaActualizacion = DateTime.UtcNow;

            _context.Donadores.Update(entityToUpdate);
            await _context.SaveChangesAsync();

            return new ResponseDto<ResponseDonadorDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = ResponseMessageConstant.UPDATED,
                Data = DonadorMapper.EntityToOneDto(entityToUpdate)
            };
        }

        // Elimina un donador por su Id
        public async Task<ResponseDto<ResponseDonadorDto>> DeleteAsync(Guid id)
        {
            var entity = await _context.Donadores.FirstOrDefaultAsync(d => d.Id == id);

            if (entity is null)
            {
                return new ResponseDto<ResponseDonadorDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.DONADOR_NOT_FOUND
                };
            }

            // No se puede eliminar un donador que tiene solicitudes asignadas
            bool tieneSolicitudes = await _context.SolicitudesSangre.AnyAsync(s => s.DonadorId == id);

            if (tieneSolicitudes)
            {
                return new ResponseDto<ResponseDonadorDto>
                {
                    StatusCode = HttpStatusCode.CONFLICT,
                    Status = false,
                    Message = ResponseMessageConstant.DONADOR_HAS_SOLICITUDES
                };
            }

            _context.Donadores.Remove(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<ResponseDonadorDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = ResponseMessageConstant.DELETED,
                Data = DonadorMapper.EntityToOneDto(entity)
            };
        }
    
        // Revisa que la fecha no sea futura y que la edad este entre 18 y 65 años
        private static bool EdadValida(DateTime fechaNacimiento)
        {
            var hoy = DateTime.Today;

            if (fechaNacimiento.Date > hoy)
            {
                return false;
            }

            int edad = hoy.Year - fechaNacimiento.Year;

            if (fechaNacimiento.Date > hoy.AddYears(-edad))
            {
                edad--;
            }

            return edad >= 18 && edad <= 65;
        }
    }
}