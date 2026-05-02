using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAD_CALENDAR.MODEL
{
    public class Meeting
    {
        [Key]
        public Guid meetingId { get; set; } = Guid.NewGuid();


        public Guid userId { get; set; }
        [ForeignKey("userId")]
        public virtual User user { get; set; }

        public Guid groupMeetingId { get; set; }
        [ForeignKey("groupMeetingId")]
        public virtual GroupMeeting groupMeeting { get; set; }
    }
}
