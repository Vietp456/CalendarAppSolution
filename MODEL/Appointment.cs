using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OOAD_CALENDAR.MODEL
{
    [Table("Appointment")]
    public class Appointment
    {
        [Key]
        public Guid appointmentId { get; set; } = Guid.NewGuid();

        [Column("Name")]
        [Required]
        [MaxLength(200)]
        public string name { get; set; }

        public string location { get; set; }
        public string description { get; set; }
        [Required]
        public DateTime startTime { get; set; }
        [Required]
        public DateTime endTime { get; set; }

        public int? alertTime { get; set; }
        public Guid calendarId { get; set; }
        [ForeignKey("calendarId")]
        public virtual Calendar calendar { get; set; }



        public virtual ICollection<Reminder> reminders { get; set; }
    }
}
