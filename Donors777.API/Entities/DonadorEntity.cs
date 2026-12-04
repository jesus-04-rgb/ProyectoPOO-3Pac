using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Donors777.API.Entities
{
    // Tabla de donadores en  base de datos
    public class DonadorEntity : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        [Column("first_name")]
        public string? Nombre { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("last_name")]
        public string? Apellido { get; set; }

        [Required]
        [MaxLength(20)]
        public string? DNI { get; set; }

        [Required]
        [MaxLength(5)]
        [Column("blood_type")]
        public string? TipoSangre { get; set; }

        [MaxLength(10)]
        [Column("gender")]
        public string? Genero { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("phone")]
        public string? Telefono { get; set; }

        [MaxLength(100)]
        [Column("email")]
        public string? Correo { get; set; }

        [Column("birth_date")]
        public DateTime FechaNacimiento { get; set; }
        [Column("last_donation_date")]
        public DateTime? FechaUltimaDonacion { get; set; }

        // Por defecto entra disponible para donar
        [Column("is_available")]
        public bool Disponible { get; set; } = true;
    }
}