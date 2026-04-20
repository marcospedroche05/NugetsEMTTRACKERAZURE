using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NugetsEMTTRACKERAZURE
{
    [Table("PARADAS")]
    public class Parada
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("IDPARADA")]
        public int IdParada { get; set; }

        [Column("CODIGO")]
        public int? Codigo { get; set; }

        [Column("NOMBRE")]
        public string Nombre { get; set; }

        [Column("TIPO")]
        public string Tipo { get; set; }
        public virtual ICollection<Linea> Lineas { get; set; }
    }
}
