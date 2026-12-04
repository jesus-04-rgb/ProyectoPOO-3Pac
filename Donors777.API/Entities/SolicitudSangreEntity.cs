using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Donors777.API.Entities
{
    [Table("Solicitud_Sangre")]
    public class SolicitudSangreEntity : BaseEntity
    {
        [Required]
        [Column("first_name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Column("last_name")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [Column("blood_type")]
        public string BloodType { get; set; } = string.Empty;

        // Genero del paciente
        [MaxLength(10)]
        [Column("gender")]
        public string? Gender { get; set; }

        [Required]
        [Column("hospital")]
        public string Hospital { get; set; } = string.Empty;

        [Required]
        [Column("contact")]
        public string Contact { get; set; } = string.Empty;

        [Required]
        [Column("city")]
        public string City { get; set; } = string.Empty;

        // aquí toda solicitud nueva comienza activa
        [Column("status")]
        public bool Status { get; set; } = true;

        [Column("donor_id")]
        public Guid? DonadorId { get; set; }

        public virtual DonadorEntity? Donador { get; set; } //aquí se establece la relación con el donador asignado, si existe
    }
}