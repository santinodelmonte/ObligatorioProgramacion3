using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio2Prog3.Models
{
    [Table("AsistenteTaller")]
    public class AsistenteTaller
    {
        public int AsistenteId { get; set; }
        [ForeignKey("AsistenteId")]
        public Asistente Asistente { get; set; }

        public int TallerId { get; set; }
        [ForeignKey("TallerId")]
        public Taller Taller { get; set; }

        [Range(0, 100)]
        public int Calificacion { get; set; }


        public AsistenteTaller()
        {
        }
    }
}
