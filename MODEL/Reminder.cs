using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAD_CALENDAR.MODEL
{
    [Table("Reminder")]
    public class Reminder
    {
        [Key]
        public Guid reminderID { get; set; } = Guid.NewGuid();
        public int timeBefore { get; set; }
        public Guid? appointmentId { get; set; }
        [ForeignKey("appointmentId")]
        public virtual Appointment appointment { get; set; }

        public Guid? groupMeetingId { get; set; }
        [ForeignKey("groupMeetingId")]
        public virtual GroupMeeting groupMeeting { get; set; }

    }
}
