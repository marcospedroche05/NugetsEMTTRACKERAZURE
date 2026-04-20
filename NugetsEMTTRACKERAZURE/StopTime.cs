using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NugetsEMTTRACKERAZURE
{
    [Table("STOP_TIMES")]
    public class StopTime
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("TRIP_ID")]
        public string TripId { get; set; } // Relación con TRIPS

        [Column("ARRIVAL_TIME")]
        public string ArrivalTime { get; set; } // Formato "HH:mm:ss"

        [Column("STOP_ID")]
        public string StopId { get; set; } // El código de la estación (ej: 10206)

        [Column("STOP_SEQUENCE")]
        public int StopSequence { get; set; } // El orden de la parada (1, 2, 3...)
    }
}
