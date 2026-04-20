using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace NugetsEMTTRACKERAZURE
{
    [Table("LINEAS")]
    public class Linea
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("IDLINEA")]
        public string IdLinea { get; set; }
        [Column("CODIGO")]
        public string Codigo { get; set; }
        [Column("COLOR")]
        public string Color { get; set; }
        [Column("NOMBRE")]
        public string? Nombre { get; set; }
        [Column("TIPO")]
        public string Tipo { get; set; }

        [JsonIgnore]
        public virtual ICollection<Parada> Paradas { get; set; }
    }
}
