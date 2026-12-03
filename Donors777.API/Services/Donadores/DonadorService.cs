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

        // Lista paginada con filtro de busqueda
        public async Task<ResponseDto<PageDto<ResponseDonadorDto>>> GetPageAsync(
            string searchTerm = "", int page = 1, int pageSize = 10)
        {
            page = Math.Abs(page);
            pageSize = Math.Abs(pageSize);

            pageSize = pageSize <= 0 ? PAGE_SIZE : pageSize;
            pageSize = pageSize > PAGE_SIZE_LIMIT ? PAGE_SIZE_LIMIT : pageSize;

            int startIndex = (page - 1) * pageSize;

            IQueryable<DonadorEntity> donadorQuery = _context.Donadores;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                donadorQuery = donadorQuery
                    .Where(d => (d.Nombre + " " + d.Apellido + " " + d.DNI + " " + d.TipoSangre)
                    .Contains(searchTerm));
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
                Message = ResponseMessageConstant.RECORDS_FOUND,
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
        public async Task<ResponseDto<ResponseDonadorDto>> GetOneByIdAsync(int id)
        {
            var entity = await _context.Donadores.FirstOrDefaultAsync(d => d.Id == id);

            if (entity is null)
            {
                return new ResponseDto<ResponseDonadorDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
                };
            }

            return new ResponseDto<ResponseDonadorDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = ResponseMessageConstant.FOUND,
                Data = DonadorMapper.EntityToOneDto(entity)
            };
        }

        // Registra un nuevo donador
        public async Task<ResponseDto<ResponseDonadorDto>> CreateAsync(CreateDonadorDto dto)
        {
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
        public async Task<ResponseDto<ResponseDonadorDto>> EditAsync(int id, UpdateDonadorDto dto)
        {
            var entity = await _context.Donadores.FirstOrDefaultAsync(d => d.Id == id);

            if (entity is null)
            {
                return new ResponseDto<ResponseDonadorDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
                };
            }

            var entityToUpdate = DonadorMapper.EditDtoToEntity(dto, entity);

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
        public async Task<ResponseDto<ResponseDonadorDto>> DeleteAsync(int id)
        {
            var entity = await _context.Donadores.FirstOrDefaultAsync(d => d.Id == id);

            if (entity is null)
            {
                return new ResponseDto<ResponseDonadorDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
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
    }
}