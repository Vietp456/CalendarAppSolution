using OOAD_CALENDAR.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAD_CALENDAR.BLL
{
    public class CalendarEventDTO
    {
        public Guid EventId { get; set; }
        public string Title { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Location { get; set; }
        public bool IsGroupMeeting { get; set; }
    }

    public class CalendarBLL
    {
        private AppointmentDAL _appointmentDAL = new AppointmentDAL();
        private GroupMeetingDAL _groupMeetingDAL = new GroupMeetingDAL();
        private CalendarDAL _calendarDAL = new CalendarDAL();

        public Guid GetCalendarIdByUserId(Guid userId)
        {
            return _calendarDAL.GetCalendarByUserId(userId)?.calendarId ?? Guid.Empty;
        }

        public List<CalendarEventDTO> GetEventForUser(Guid calendarId, Guid userId)
        {
            var events = new List<CalendarEventDTO>();

            var appointments = _appointmentDAL.GetAppointmentsByCalendarId(calendarId);
            events.AddRange(appointments.Select(a => new CalendarEventDTO
            {
                EventId = a.appointmentId,
                Title = a.name,
                StartTime = a.startTime,
                EndTime = a.endTime,
                Location = a.location,
                IsGroupMeeting = false
            }));

            var groupMeetings = _groupMeetingDAL.GetGroupMeetingsByUserId(userId);
            events.AddRange(groupMeetings.Select(gm => new CalendarEventDTO
            {
                EventId = gm.groupMeetingId,
                Title = gm.name,
                StartTime = gm.startTime,
                EndTime = gm.endTime,
                Location = gm.location,
                IsGroupMeeting = true
            }));

            return events.OrderBy(e => e.StartTime).ToList();
        }

        public List<CalendarEventDTO> GetEventsForUserByWeek(Guid calendarId, Guid userId, DateTime weekStart)
        {
            DateTime weekEnd = weekStart.AddDays(7);
            return GetEventsInRange(calendarId, userId, weekStart, weekEnd);
        }

        public List<CalendarEventDTO> GetEventsForUserByMonth(Guid calendarId, Guid userId, int year, int month)
        {
            DateTime startDate = new DateTime(year, month, 1);
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);
            return GetEventsInRange(calendarId, userId, startDate, endDate);
        }

        // Hàm dùng chung cho BLL
        private List<CalendarEventDTO> GetEventsInRange(Guid calendarId, Guid userId, DateTime start, DateTime end)
        {
            var events = new List<CalendarEventDTO>();
            var appts = _appointmentDAL.GetAppointmentsByDateRange(calendarId, start, end);
            events.AddRange(appts.Select(a => new CalendarEventDTO { EventId = a.appointmentId, Title = a.name, StartTime = a.startTime, EndTime = a.endTime, Location = a.location, IsGroupMeeting = false }));

            var groupMeetings = _groupMeetingDAL.GetGroupMeetingsByDateRange(userId, start, end);
            events.AddRange(groupMeetings.Select(gm => new CalendarEventDTO { EventId = gm.groupMeetingId, Title = gm.name, StartTime = gm.startTime, EndTime = gm.endTime, Location = gm.location, IsGroupMeeting = true }));

            return events.OrderBy(e => e.StartTime).ToList();
        }
    }
}
