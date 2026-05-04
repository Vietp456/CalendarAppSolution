using OOAD_CALENDAR.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAD_CALENDAR.DAL
{
    public class ReminderDAL
    {
        public void AddReminder(Reminder newReminder)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                context.Reminders.Add(newReminder);
                context.SaveChanges();
            }
        }

        public List<Reminder> GetRemindersByAppointmentId(Guid appointmentId)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                return context.Reminders.Where(r => r.appointmentId == appointmentId).ToList();
            }
        }
        public void RemoveReminder(Reminder deleteReminder)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                var reminderToRemove = context.Reminders.Find(deleteReminder.reminderID);
                if (reminderToRemove != null)
                {
                    context.Reminders.Remove(reminderToRemove);
                    context.SaveChanges();
                }
            }
        }

        public void RemoveRemindersByAppointment(Guid appointmentId)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                var reminders = context.Reminders.Where(r => r.appointmentId == appointmentId).ToList();
                if (reminders.Count > 0)
                {
                    context.Reminders.RemoveRange(reminders);
                    context.SaveChanges();
                }
            }
        }

        public void RemoveRemindersByGroupMeeting(Guid groupMeetingId)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                var reminders = context.Reminders.Where(r => r.groupMeetingId == groupMeetingId).ToList();
                if (reminders.Count > 0)
                {
                    context.Reminders.RemoveRange(reminders);
                    context.SaveChanges();
                }
            }
        }
    }
}
