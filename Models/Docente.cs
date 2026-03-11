using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio2Prog3.Models
{
    [Table("Docente")]
    public class Docente
    {
        [Key]
        public int DocenteId { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreCompleto { get; set; }

        [StringLength(50)]
        public string Especialidad { get; set; }

        [Phone]
        public string Telefono { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [ValidateNever]
        public List<Taller> Talleres { get; set; }

        public Docente()
        {
            Talleres = new List<Taller>();
        }
    }
}
