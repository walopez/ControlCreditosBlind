using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Entities
{
    public class Empleado
    {
        public int Id { get; set; }
        [MaxLength(50,ErrorMessage ="El campo {0} no puede ser mayor de {1}")]
        [Required(ErrorMessage ="Campo {0} es obligatorio")]
        public string Nombres { get; set; }
        [MaxLength(30, ErrorMessage = "El campo {0} no puede ser mayor de {1}")]
        [Required(ErrorMessage = "Campo {0} es obligatorio")]
        public string Apellido1 { get; set; }
        [MaxLength(30, ErrorMessage = "El campo {0} no puede ser mayor de {1}")]
        public string Apellido2 { get; set; }

        public ICollection<Credito > Creditos { get; set; } = new List<Credito>();
    }
}