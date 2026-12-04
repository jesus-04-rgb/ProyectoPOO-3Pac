using Donors777.API.Dtos.SolicitudesSangre;
using Donors777.API.Entities;

namespace Donors777.API.Mappers
{
    public static class SolicitudSangreMapper
    {
        // De lo que envía el usuario a la entidad que se guarda en la base de datos
        public static SolicitudSangreEntity ToEntity(CreateSolicitudSangreDto dto)
        {
            return new SolicitudSangreEntity
            {
                FirstName = dto.FirstName ?? string.Empty,
                LastName = dto.LastName ?? string.Empty,
                BloodType = dto.BloodType ?? string.Empty,
                Gender = dto.Gender,
                Hospital = dto.Hospital ?? string.Empty,
                Contact = dto.Contact ?? string.Empty,
                City = dto.City ?? string.Empty,

                // Toda solicitud nueva comienza activa y sin donador
                Status = true,
                DonadorId = null
            };
        }

        // De la entidad a lo que devuelve la API
        public static ResponseSolicitudSangreDto ToDto(SolicitudSangreEntity entity)
        {
            return new ResponseSolicitudSangreDto
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                BloodType = entity.BloodType,
                Gender = entity.Gender,
                Hospital = entity.Hospital,
                Contact = entity.Contact,
                City = entity.City,
                Status = entity.Status,
                DonadorId = entity.DonadorId,

                // Solo trae el nombre si se cargó el donador 
                DonadorNombre = entity.Donador != null
                    ? $"{entity.Donador.Nombre} {entity.Donador.Apellido}"
                    : null,

                FechaCreacion = entity.FechaCreacion
            };
        }

        // Pasa los cambios del DTO a una entidad que ya existe
        public static void UpdateEntity(UpdateSolicitudSangreDto dto, SolicitudSangreEntity entity)
        {
            entity.FirstName = dto.FirstName ?? string.Empty;
            entity.LastName = dto.LastName ?? string.Empty;
            entity.BloodType = dto.BloodType ?? string.Empty;
            entity.Gender = dto.Gender;
            entity.Hospital = dto.Hospital ?? string.Empty;
            entity.Contact = dto.Contact ?? string.Empty;
            entity.City = dto.City ?? string.Empty;
            entity.Status = dto.Status;
            entity.FechaActualizacion = DateTime.UtcNow;
        }
    }
}
