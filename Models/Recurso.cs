using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio2Prog3.Models
{
    [Table("Recurso")]
    public class Recurso
    {
        [Key]
        public int RecursoId { get; set; }

        [Required]
        [StringLength(50)]
        public string Tipo { get; set; }

        public bool Disponible { get; set; }

        [ValidateNever]
        public List<RecursoSala> RecursoSalas { get; set; }

        public Recurso()
        {
            RecursoSalas = new List<RecursoSala>();
        }
    }
}
