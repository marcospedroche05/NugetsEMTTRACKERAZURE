using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NugetsEMTTRACKERAZURE
{
    [Table("CALENDAR")]
    public class Calendar
    {
        [Key]
        [Column("SERVICE_ID")]
        public string ServiceId { get; set; }

        [Column("MONDAY")]
        public bool Monday { get; set; }

        [Column("TUESDAY")]
        public bool Tuesday { get; set; }

        [Column("WEDNESDAY")]
        public bool Wednesday { get; set; }

        [Column("THURSDAY")]
        public bool Thursday { get; set; }

        [Column("FRIDAY")]
        public bool Friday { get; set; }

        [Column("SATURDAY")]
        public bool Saturday { get; set; }

        [Column("SUNDAY")]
        public bool Sunday { get; set; }

        [Column("START_DATE")]
        public string StartDate { get; set; }

        [Column("END_DATE")]
        public string EndDate { get; set; }
    }
}
