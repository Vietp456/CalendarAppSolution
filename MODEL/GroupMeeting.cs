using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAD_CALENDAR.MODEL
{
    [Table("GroupMeeting")]
    public class GroupMeeting
    {
        [Key]
        public Guid groupMeetingId { get; set; } = Guid.NewGuid();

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

        public Guid hostId { get; set; }

        public virtual ICollection<Meeting>  meetings { get; set; }
    }
}
