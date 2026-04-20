using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NugetsEMTTRACKERAZURE
{
    [Table("TRIPS")]
    public class Trip
    {
        [Key]
        [Column("TRIP_ID")]
        public string TripId { get; set; }
        [Column("ROUTE_ID")]
        public string RouteId { get; set; }
        [Column("SERVICE_ID")]
        public string ServiceId { get; set; }
        [Column("TRIP_HEADSIGN")]
        public string? TripHeadsign { get; set; }
        [Column("DIRECTION_ID")]
        public int DirectionId { get; set; }

    }
}
