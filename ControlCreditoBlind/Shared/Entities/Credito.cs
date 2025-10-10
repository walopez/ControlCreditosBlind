using System.ComponentModel.DataAnnotations;

namespace Shared.Entities
{
    public class Credito
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo {0} no puede ser nulo o vacío.")]
        public int NumeroDocumento { get; set; }

        [MaxLength(100, ErrorMessage = "La longitud del campo {0} no puede ser mayor de {1} ")]
        [Required(ErrorMessage = "El campo {0} no puede ser nulo o vacío.")]
        public string Concepto { get; set; }

        [Required(ErrorMessage = "El campo {0} no puede ser nulo o vacío.")]
        public DateTime Fecha { get; set; }

        [Range(minimum: 1, maximum: 100000, ErrorMessage = "El alor del campo {0} debe estar entre {1} y {2} ")]
        [Required(ErrorMessage = "El campo {0} no puede ser nulo o vacío.")]
        public decimal Monto { get; set; }

        public virtual Empleado Empleado { get; set; }
        public virtual Establecimiento Establecimiento { get; set; }
    }
}