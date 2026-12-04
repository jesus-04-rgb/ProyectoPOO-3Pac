using System.ComponentModel.DataAnnotations;

namespace Donors777.API.Dtos.CentrosDonacion
{
    // Datos que se piden para registrar un centro de donacion
    public class CreateCentroDonacionDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(100, ErrorMessage = "El nombre no puede tener mas de 100 caracteres")]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "La direccion es obligatoria")]
        [MaxLength(200, ErrorMessage = "La direccion no puede tener mas de 200 caracteres")]
        public string? Direccion { get; set; }

        [Required(ErrorMessage = "La ciudad es obligatoria")]
        [MaxLength(50, ErrorMessage = "La ciudad no puede tener mas de 50 caracteres")]
        public string? Ciudad { get; set; }

        [Required(ErrorMessage = "El telefono es obligatorio")]
        [RegularExpression(@"^\d{4}-?\d{4}$", ErrorMessage = "Telefono invalido (ej: 2232-2322)")]
        public string? Telefono { get; set; }

        [MaxLength(100, ErrorMessage = "El horario no puede tener mas de 100 caracteres")]
        public string? HorarioAtencion { get; set; }
    }
}
