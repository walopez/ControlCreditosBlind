using System.ComponentModel.DataAnnotations;

namespace Shared.Entities
{
    public class Establecimiento
    {
        public int Id { get; set; }

        [Display(Name = "Dependencia")]
        [MaxLength(100, ErrorMessage = "La longitud del campo {0} no puede ser mayor de {1} ")]
        [Required(ErrorMessage = "El campo {0} no puede ser nulo o vacío.")]
        public string Nombre  { get; set; }

        public ICollection<Credito> Creditos { get; set; }
        public ICollection<Abono> abonos { get; set; }
    }
}