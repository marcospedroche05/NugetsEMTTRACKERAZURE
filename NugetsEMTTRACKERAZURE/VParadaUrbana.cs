using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NugetsEMTTRACKERAZURE
{
    [Table("V_Paradas_Emt")]
    public class VParadaUrbana
    {
        [Key]
        [Column("IDPARADA")]
        public int IdParada { get; set; }
        [Column("CODIGO")]
        public int Codigo { get; set; }
        [Column("NOMBRE")]
        public string Nombre { get; set; }

        public List<LineaBusEmt> Lineas { get; set; }

        public VParadaUrbana()
        {
            this.Lineas = new List<LineaBusEmt>();
        }
    }
}
