using OOAD_CALENDAR.DAL;
using OOAD_CALENDAR.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAD_CALENDAR.BLL
{
    public class ConflictDetectionBLL
    {
        private AppointmentDAL _appointmentDAL = new AppointmentDAL();
        private GroupMeetingDAL _groupMeetingDAL = new GroupMeetingDAL();

        public bool HasInternalConflict(Guid calendarId, Guid userId, DateTime startTime, DateTime endTime, Guid? excludeApptId = null, Guid? excludeGmId = null)
        {
            bool hasApptConflict = _appointmentDAL.HasTimeConflict(calendarId, startTime, endTime, excludeApptId);
            bool hasGroupConflict = _groupMeetingDAL.HasTimeConflict(userId, startTime, endTime, excludeGmId);
            return hasApptConflict || hasGroupConflict;
        }
        public GroupMeeting FindExactGroupMeetingMatch(string name, DateTime startTime, DateTime endTime)
        {
            return _groupMeetingDAL.FindGroupMeetingMatch(name, startTime, endTime);
        }
    }
}
