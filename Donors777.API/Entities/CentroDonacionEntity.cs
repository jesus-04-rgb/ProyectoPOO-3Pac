using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Donors777.API.Entities
{
    public class CentroDonacionEntity : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        [Column("name")]
        public string? Nombre { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("address")]
        public string? Direccion { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("city")]
        public string? Ciudad { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("phone")]
        public string? Telefono { get; set; }

        [MaxLength(100)]
        [Column("opening_hours")]
        public string? HorarioAtencion { get; set; }

        [Column("is_active")]
        public bool Activo { get; set; } = true;
    }
}
