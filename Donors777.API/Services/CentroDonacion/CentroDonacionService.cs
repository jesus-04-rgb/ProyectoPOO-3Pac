using Donors777.API.Constants;
using Donors777.API.Database;
using Donors777.API.Dtos.CentrosDonacion;
using Donors777.API.Dtos.Common;
using Donors777.API.Entities;
using Donors777.API.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Donors777.API.Services.CentrosDonacion
{
    public class CentroDonacionService : ICentroDonacionService
    {
        private readonly BloodDonationDbContext _context;
        private readonly int PAGE_SIZE;
        private readonly int PAGE_SIZE_LIMIT;

        public CentroDonacionService(BloodDonationDbContext context, IConfiguration configuration)
        {
            _context = context;
            PAGE_SIZE = configuration.GetValue<int>("PageSize");
            PAGE_SIZE_LIMIT = configuration.GetValue<int>("PageSizeLimit");
        }


        public async Task<ResponseDto<PageDto<ResponseCentroDonacionDto>>> GetPageAsync(
            string searchTerm = "", int page = 1, int pageSize = 10)
        {
            page = Math.Abs(page);
            pageSize = Math.Abs(pageSize);

            pageSize = pageSize <= 0 ? PAGE_SIZE : pageSize;
            pageSize = pageSize > PAGE_SIZE_LIMIT ? PAGE_SIZE_LIMIT : pageSize;

            int startIndex = (page - 1) * pageSize;

            IQueryable<CentroDonacionEntity> centroQuery = _context.CentrosDonacion;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                // Si lo que se escribio es un GUID, se busca por Id
                if (Guid.TryParse(searchTerm, out Guid idBuscado))
                {
                    centroQuery = centroQuery.Where(c => c.Id == idBuscado);
                }
                else
                {
                    // Si no, se busca por nombre, ciudad o direccion (sin importar mayusculas ni tildes)
                    var termino = searchTerm.Trim().ToLower().Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u").Replace("ñ", "n").Replace("ü", "u");

                    centroQuery = centroQuery
                        .Where(c => (c.Nombre + " " + c.Ciudad + " " + c.Direccion)
                        .ToLower().Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u").Replace("Á", "a").Replace("É", "e").Replace("Í", "i").Replace("Ó", "o").Replace("Ú", "u").Replace("ñ", "n").Replace("Ñ", "n").Replace("ü", "u")
                        .Contains(termino));
                }
            }

            int totalItems = await centroQuery.CountAsync();

            var centrosEntity = await centroQuery
                .OrderBy(c => c.Nombre)
                .Skip(startIndex)
                .Take(pageSize)
                .ToListAsync();

            return new ResponseDto<PageDto<ResponseCentroDonacionDto>>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = totalItems > 0
                    ? ResponseMessageConstant.RECORDS_FOUND
                    : ResponseMessageConstant.CENTROS_NOT_FOUND,
                Data = new PageDto<ResponseCentroDonacionDto>
                {
                    CurrentPage = page == 0 ? 1 : page,
                    PageSize = pageSize,
                    TotalItems = totalItems,
                    TotalPages = (int)Math.Ceiling((double)totalItems / pageSize),
                    HasNextPage = page < (int)Math.Ceiling((double)totalItems / pageSize),
                    HasPreviousPage = page > 1,
                    Items = CentroDonacionMappers.ListEntityToListDto(centrosEntity)
                }
            };
        }


        public async Task<ResponseDto<ResponseCentroDonacionDto>> GetOneByIdAsync(Guid id)
        {
            var entity = await _context.CentrosDonacion.FirstOrDefaultAsync(c => c.Id == id);

            if (entity is null)
            {
                return new ResponseDto<ResponseCentroDonacionDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.CENTRO_NOT_FOUND
                };
            }

            return new ResponseDto<ResponseCentroDonacionDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = ResponseMessageConstant.CENTRO_FOUND,
                Data = CentroDonacionMappers.EntityToOneDto(entity)
            };
        }


        public async Task<ResponseDto<ResponseCentroDonacionDto>> CreateAsync(CreateCentroDonacionDto dto)
        {
            var entity = CentroDonacionMappers.CreateDtoToEntity(dto);

            _context.CentrosDonacion.Add(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<ResponseCentroDonacionDto>
            {
                StatusCode = HttpStatusCode.CREATED,
                Status = true,
                Message = ResponseMessageConstant.CREATED,
                Data = CentroDonacionMappers.EntityToOneDto(entity)
            };
        }


        public async Task<ResponseDto<ResponseCentroDonacionDto>> EditAsync(Guid id, UpdateCentroDonacionDto dto)
        {
            var entity = await _context.CentrosDonacion.FirstOrDefaultAsync(c => c.Id == id);

            if (entity is null)
            {
                return new ResponseDto<ResponseCentroDonacionDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.CENTRO_NOT_FOUND
                };
            }

            var entityToUpdate = CentroDonacionMappers.EditDtoToEntity(dto, entity);

            _context.CentrosDonacion.Update(entityToUpdate);
            await _context.SaveChangesAsync();

            return new ResponseDto<ResponseCentroDonacionDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = ResponseMessageConstant.UPDATED,
                Data = CentroDonacionMappers.EntityToOneDto(entityToUpdate)
            };
        }


        public async Task<ResponseDto<ResponseCentroDonacionDto>> DeleteAsync(Guid id)
        {
            var entity = await _context.CentrosDonacion.FirstOrDefaultAsync(c => c.Id == id);

            if (entity is null)
            {
                return new ResponseDto<ResponseCentroDonacionDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.CENTRO_NOT_FOUND
                };
            }

            _context.CentrosDonacion.Remove(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<ResponseCentroDonacionDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = ResponseMessageConstant.DELETED,
                Data = CentroDonacionMappers.EntityToOneDto(entity)
            };
        }
    }
}