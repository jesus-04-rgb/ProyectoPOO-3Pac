using System.ComponentModel.DataAnnotations;

namespace Donors777.API.Entities
{
    // Campos base que heredan todas las tablas
    public class BaseEntity
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
       public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
       public DateTime? FechaActualizacion { get; set; }
    }
}