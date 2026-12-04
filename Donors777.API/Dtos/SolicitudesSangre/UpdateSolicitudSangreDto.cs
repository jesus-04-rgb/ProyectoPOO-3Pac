using System.ComponentModel.DataAnnotations;

namespace Donors777.API.Dtos.SolicitudesSangre
{
    // Datos para editar una solicitud que ya existe
    public class UpdateSolicitudSangreDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(50)]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [MaxLength(50)]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "El tipo de sangre es obligatorio")]
        [RegularExpression("^(A|B|AB|O)[+-]$", ErrorMessage = "Tipo de sangre invalido (ej: O+, A-, AB+)")]
        public string? BloodType { get; set; }

        [Required(ErrorMessage = "El genero es obligatorio")]
        [RegularExpression("^(Masculino|Femenino)$", ErrorMessage = "Genero invalido (Masculino o Femenino)")]
        public string? Gender { get; set; }

        [Required(ErrorMessage = "El hospital es obligatorio")]
        [MaxLength(100)]
        public string? Hospital { get; set; }

        [Required(ErrorMessage = "El contacto es obligatorio")]
        [MaxLength(50)]
        public string? Contact { get; set; }

        [Required(ErrorMessage = "La ciudad es obligatoria")]
        [MaxLength(50)]
        public string? City { get; set; }

        // true = activa, false = cerrada
        public bool Status { get; set; }
    }
}