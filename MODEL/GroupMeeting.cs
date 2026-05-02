using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAD_CALENDAR.MODEL
{
    public class GroupMeeting : Appointment
    {
        public virtual ICollection<User> attendees { get; set; }
    }
}
