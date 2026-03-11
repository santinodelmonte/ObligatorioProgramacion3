using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Obligatorio2Prog3.Models
{
    [Table("Coordinador")]
    public class Coordinador
    {
        [Key]
        public int CoordinadorId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Phone]
        public string Telefono { get; set; }
    }
}
