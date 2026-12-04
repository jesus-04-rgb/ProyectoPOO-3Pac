using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Donors777.API.Entities
{
    // Campos base que heredan todas las tablas
    public class BaseEntity
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Column("created_date")]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        [Column("updated_date")]
        public DateTime? FechaActualizacion { get; set; }
    }
}