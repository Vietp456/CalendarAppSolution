using OOAD_CALENDAR.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAD_CALENDAR.DAL
{
    public class AppointmentDAL
    {
        public void AddAppointment(Appointment newAppointment)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                context.Appointments.Add(newAppointment);
                context.SaveChanges();
            }
        }

        public void RemoveAppointment(Appointment deleteAppointment)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                var appointmentToRemove = context.Appointments.Find(deleteAppointment.appointmentId);
                if (appointmentToRemove != null)
                {
                    context.Appointments.Remove(appointmentToRemove);
                    context.SaveChanges();
                }
            }
        }

        public void UpdateAppointment(Appointment updateAppointment)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                var appointmentToUpdate = context.Appointments.Find(updateAppointment.appointmentId);
                if (appointmentToUpdate != null)
                {
                    appointmentToUpdate.name = updateAppointment.name;
                    appointmentToUpdate.location = updateAppointment.location;
                    appointmentToUpdate.description = updateAppointment.description;
                    appointmentToUpdate.startTime = updateAppointment.startTime;
                    appointmentToUpdate.endTime = updateAppointment.endTime;
                    appointmentToUpdate.alertTime = updateAppointment.alertTime;
                    context.SaveChanges();
                }
            }
        }

        public Appointment GetAppointmentById(Guid appointmentId)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                return context.Appointments.Find(appointmentId);
            }
        }
        public List<Appointment> GetAppointmentsByCalendarId(Guid calendarId)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                return context.Appointments.Where(a => a.calendarId == calendarId).OrderBy(a => a.startTime).ToList();
            }
        }

        public List<Appointment> GetAllAppointments()
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                return context.Appointments.ToList();
            }

        }

        public void DeleteOverlappingAppointments(Guid calendarId, DateTime startTime, DateTime endTime)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                var overlappingAppointments = context.Appointments
                    .Where(a => a.calendarId == calendarId &&
                                ((a.startTime < endTime && a.endTime > startTime)))
                    .ToList();
                context.Appointments.RemoveRange(overlappingAppointments);
                context.SaveChanges();
            }
        }
        public bool HasTimeConflict(Guid calendarId, DateTime startTime, DateTime endTime, Guid? excludeApptId = null)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                if (startTime >= endTime) return true;

                var timeConflict = context.Appointments
                    .Any(a => a.calendarId == calendarId &&
                              (excludeApptId == null || a.appointmentId != excludeApptId) &&
                              // Biểu thức chặn Overlap CHUẨN XÁC VÀ AN TOÀN HƠN:
                              // Lịch A không kết thúc TRƯỚC HOẶC BẰNG Lịch B bắt đầu 
                              // VÀ Lịch A không bắt đầu SAU HOẶC BẰNG Lịch B kết thúc
                              !(a.endTime <= startTime || a.startTime >= endTime));
                return timeConflict;
            }
        }

        public List<Appointment> GetAppointmentsByDateRange(Guid calendarId, DateTime startDate, DateTime endDate)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                return context.Appointments.Where(a => a.calendarId == calendarId && a.startTime >= startDate && a.endTime <= endDate).ToList();
            }
        }
    }
}
