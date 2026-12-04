using System.ComponentModel.DataAnnotations;

namespace Donors777.API.Entities
{
    public class CentroDonacionEntity : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string? Nombre { get; set; }

        [Required]
        [MaxLength(200)]
        public string? Direccion { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Ciudad { get; set; }

        [Required]
        [MaxLength(20)]
        public string? Telefono { get; set; }

        [MaxLength(100)]
        public string? HorarioAtencion { get; set; }

        public bool Activo { get; set; } = true;
    }
}
