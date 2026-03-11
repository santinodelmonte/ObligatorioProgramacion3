using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio2Prog3.Models
{
    [Table("CentroCultural")]
    public class CentroCultural
    {
        [Key]
        public int CentroCulturalId { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(50)]
        public string Ciudad { get; set; }

        [Required]
        [StringLength(100)]
        public string Direccion { get; set; }

        [Phone]
        public string Telefono { get; set; }

        public int CoordinadorId { get; set; }
        [ForeignKey("CoordinadorId")]
        [ValidateNever]
        public Coordinador Coordinador { get; set; }

        [ValidateNever]
        public List<Sala> Salas { get; set; }

        public CentroCultural()
        {
            Salas = new List<Sala>();
        }
    }
}
