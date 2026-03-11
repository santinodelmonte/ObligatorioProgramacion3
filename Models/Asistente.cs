using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio2Prog3.Models
{
    [Table("Asistente")]
    public class Asistente
    {
        [Key]
        public int AsistenteId { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreCompleto { get; set; }

        [Required]
        [StringLength(20)]
        public string Tipo { get; set; } 

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string Telefono { get; set; }
        public int CentroId { get; set; }
        [ForeignKey("CentroId")]
        [ValidateNever]
        public CentroCultural CentroAsociado { get; set; }

        [ValidateNever]
        public List<AsistenteTaller> TalleresInscritos { get; set; }

        public Asistente()
        {
            TalleresInscritos = new List<AsistenteTaller>();
        }

    }
}
