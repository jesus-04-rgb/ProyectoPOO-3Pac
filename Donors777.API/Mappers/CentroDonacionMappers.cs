using Donors777.API.Dtos.CentrosDonacion;
using Donors777.API.Entities;

namespace Donors777.API.Mappers
{
    public static class CentroDonacionMappers
    {

        public static ResponseCentroDonacionDto EntityToOneDto(CentroDonacionEntity entity)
        {
            return new ResponseCentroDonacionDto
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Direccion = entity.Direccion,
                Ciudad = entity.Ciudad,
                Telefono = entity.Telefono,
                HorarioAtencion = entity.HorarioAtencion,
                Activo = entity.Activo,
                FechaCreacion = entity.FechaCreacion
            };
        }

        public static CentroDonacionEntity CreateDtoToEntity(CreateCentroDonacionDto dto)
        {
            return new CentroDonacionEntity
            {
                Nombre = dto.Nombre,
                Direccion = dto.Direccion,
                Ciudad = dto.Ciudad,
                Telefono = dto.Telefono,
                HorarioAtencion = dto.HorarioAtencion,
                Activo = true
            };
        }

        public static CentroDonacionEntity EditDtoToEntity(UpdateCentroDonacionDto dto, CentroDonacionEntity entity)
        {
            entity.Nombre = dto.Nombre;
            entity.Direccion = dto.Direccion;
            entity.Ciudad = dto.Ciudad;
            entity.Telefono = dto.Telefono;
            entity.HorarioAtencion = dto.HorarioAtencion;
            entity.Activo = dto.Activo;

            return entity;
        }

        public static List<ResponseCentroDonacionDto> ListEntityToListDto(List<CentroDonacionEntity> entities)
        {
            return entities.Select(entity => new ResponseCentroDonacionDto
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Direccion = entity.Direccion,
                Ciudad = entity.Ciudad,
                Telefono = entity.Telefono,
                HorarioAtencion = entity.HorarioAtencion,
                Activo = entity.Activo,
                FechaCreacion = entity.FechaCreacion
            }).ToList();
        }
    }
}