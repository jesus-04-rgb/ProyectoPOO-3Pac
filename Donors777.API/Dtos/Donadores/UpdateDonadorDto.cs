using System.ComponentModel.DataAnnotations;

namespace Donors777.API.Dtos.Donadores
{
    // Datos para editar un donador que ya existe
    public class UpdateDonadorDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(50)]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [MaxLength(50)]
        public string? Apellido { get; set; }

        [Required(ErrorMessage = "El DNI es obligatorio")]
        [MaxLength(20)]
        [RegularExpression(@"^\d{4}-?\d{4}-?\d{5}$", ErrorMessage = "DNI invalido (ej: 0801-1999-12345)")]
        public string? DNI { get; set; }

        [Required(ErrorMessage = "El tipo de sangre es obligatorio")]
        [RegularExpression("^(A|B|AB|O)[+-]$", ErrorMessage = "Tipo de sangre invalido (ej: O+, A-, AB+)")]
        public string? TipoSangre { get; set; }

        [Required(ErrorMessage = "El genero es obligatorio")]
        [RegularExpression("^(Masculino|Femenino)$", ErrorMessage = "Genero invalido (Masculino o Femenino)")]
        public string? Genero { get; set; }

        [Required(ErrorMessage = "El telefono es obligatorio")]
        [MaxLength(20)]
        [RegularExpression(@"^\d{4}-?\d{4}$", ErrorMessage = "Telefono invalido (ej: 9999-8888)")]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Formato de correo invalido")]
        [MaxLength(100)]
        public string? Correo { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        public DateTime FechaNacimiento { get; set; }

        // Estos si se pueden cambiar al actualizar
        public DateTime? FechaUltimaDonacion { get; set; }
        public bool Disponible { get; set; }
    }
}