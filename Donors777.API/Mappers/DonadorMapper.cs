using Donors777.API.Dtos.Donadores;
using Donors777.API.Entities;

namespace Donors777.API.Mappers
{
    public static class DonadorMapper
    {
        // Pasa de entidad a DTO para ver un donador
        public static ResponseDonadorDto EntityToOneDto(DonadorEntity entity)
        {
            return new ResponseDonadorDto
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Apellido = entity.Apellido,
                DNI = entity.DNI,
                TipoSangre = entity.TipoSangre,
                Genero = entity.Genero,
                Telefono = entity.Telefono,
                Correo = entity.Correo,
                FechaNacimiento = entity.FechaNacimiento,
                FechaUltimaDonacion = entity.FechaUltimaDonacion,
                Disponible = entity.Disponible,
                FechaCreacion = entity.FechaCreacion
            };
        }

        // Pasa lo que envia el usuario a la entidad para guardarlo
        public static DonadorEntity CreateDtoToEntity(CreateDonadorDto dto)
        {
            return new DonadorEntity
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                DNI = dto.DNI,
                TipoSangre = dto.TipoSangre,
                Genero = dto.Genero,
                Telefono = dto.Telefono,
                Correo = dto.Correo,
                FechaNacimiento = dto.FechaNacimiento,
                Disponible = true
            };
        }
    
        // Pasa los cambios del DTO a una entidad que ya existe
        public static DonadorEntity EditDtoToEntity(UpdateDonadorDto dto, DonadorEntity entity)
        {
            entity.Nombre = dto.Nombre;
            entity.Apellido = dto.Apellido;
            entity.DNI = dto.DNI;
            entity.TipoSangre = dto.TipoSangre;
            entity.Genero = dto.Genero;
            entity.Telefono = dto.Telefono;
            entity.Correo = dto.Correo;
            entity.FechaNacimiento = dto.FechaNacimiento;
            entity.FechaUltimaDonacion = dto.FechaUltimaDonacion;
            entity.Disponible = dto.Disponible;

            return entity;
        }

        // Convierte una lista de entidades a lista de DTOs
        public static List<ResponseDonadorDto> ListEntityToListDto(List<DonadorEntity> entities)
        {
            return entities.Select(entity => new ResponseDonadorDto
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Apellido = entity.Apellido,
                DNI = entity.DNI,
                TipoSangre = entity.TipoSangre,
                Genero = entity.Genero,
                Telefono = entity.Telefono,
                Correo = entity.Correo,
                FechaNacimiento = entity.FechaNacimiento,
                FechaUltimaDonacion = entity.FechaUltimaDonacion,
                Disponible = entity.Disponible,
                FechaCreacion = entity.FechaCreacion
            }).ToList();
        }
    }
}