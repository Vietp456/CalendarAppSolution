using OOAD_CALENDAR.DAL;
using OOAD_CALENDAR.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAD_CALENDAR.BLL
{
    public enum AppointmentActionStatus
    {
        Success,
        InvalidInput,
        ExactGroupMeetingMatch,
        TimeConflict
    }
    public class AppointmentResult
    {
        public AppointmentActionStatus Status { get; set; }
        public string Message { get; set; }
        public GroupMeeting IntendedGroupMeeting { get; set; }
    }

    public class AppointmentBLL
    {
        private AppointmentDAL _appointmentDAL = new AppointmentDAL();
        private ReminderDAL _reminderDAL = new ReminderDAL();
        private ConflictDetectionBLL _conflictBLL = new ConflictDetectionBLL();
        private GroupMeetingDAL _groupMeetingDAL = new GroupMeetingDAL();
        public AppointmentResult ProcessAddAppointment(Appointment newAppointment, bool isReplace = false, Guid? currentUserId = null)
        {
            //kiem tra ten hop le
            if (string.IsNullOrEmpty(newAppointment.name))
            {
                return new AppointmentResult
                {
                    Status = AppointmentActionStatus.InvalidInput,
                    Message = "Appointment name cannot be empty."
                };
            }
            //kiem tra thoi gian hop le
            if (newAppointment.startTime >= newAppointment.endTime)
            {
                return new AppointmentResult
                {
                    Status = AppointmentActionStatus.InvalidInput,
                    Message = "Start time must be before end time."
                };
            }
            //kiem tra trung thoi gian voi cuoc hop nhom khac(cung ten)
            var exactMatch = _conflictBLL.FindExactGroupMeetingMatch(newAppointment.name, newAppointment.startTime, newAppointment.endTime);
            if (exactMatch != null)
            {
                return new AppointmentResult
                {
                    Status = AppointmentActionStatus.ExactGroupMeetingMatch,
                    Message = $"An exact group meeting match was found: '{exactMatch.name}' from {exactMatch.startTime} to {exactMatch.endTime}. Do you want to convert this appointment to a group meeting?",
                    IntendedGroupMeeting = exactMatch
                };
            }
            //kiem tra trung thoi gian voi cuoc hop nhom khac(khac ten)
            if (!isReplace)
            {
                Guid userId = currentUserId ?? Guid.Empty;
                // Gọi HasInternalConflict để tự động check cả 2 bảng Lịch Cá nhân & Lịch Nhóm
                if (_conflictBLL.HasInternalConflict(newAppointment.calendarId, userId, newAppointment.startTime, newAppointment.endTime))
                {
                    return new AppointmentResult { Status = AppointmentActionStatus.TimeConflict, Message = "The appointment time conflicts with another appointment or group meeting. Do you want to replace the conflicting event?" };
                }
            }
            else
            {
                _appointmentDAL.DeleteOverlappingAppointments(newAppointment.calendarId, newAppointment.startTime, newAppointment.endTime);
                if (currentUserId.HasValue && currentUserId.Value != Guid.Empty)
                {
                    _groupMeetingDAL.RemoveUserFromOverlappingGroupMeetings(currentUserId.Value, newAppointment.startTime, newAppointment.endTime);
                }
            }
            newAppointment.appointmentId = Guid.NewGuid();
            _appointmentDAL.AddAppointment(newAppointment);
            if (newAppointment.alertTime.HasValue)
            {
                ManageReminder(newAppointment);
            }
            return new AppointmentResult
            {
                Status = AppointmentActionStatus.Success,
                Message = "Appointment added successfully."

            };
           }

        public AppointmentResult UpdateAppointment(Appointment updateAppointment, Guid userId)
        {
            if (string.IsNullOrEmpty(updateAppointment.name) || updateAppointment.startTime >= updateAppointment.endTime)
            {
                return new AppointmentResult { Status = AppointmentActionStatus.InvalidInput, Message = "Invalid appointment details." };
            }

            var oldAppt = _appointmentDAL.GetAppointmentById(updateAppointment.appointmentId);
            if (oldAppt == null) return new AppointmentResult { Status = AppointmentActionStatus.InvalidInput, Message = "Not found." };

            updateAppointment.calendarId = oldAppt.calendarId;

            if (_conflictBLL.HasInternalConflict(updateAppointment.calendarId, userId, updateAppointment.startTime, updateAppointment.endTime, updateAppointment.appointmentId, null))
            {
                return new AppointmentResult { Status = AppointmentActionStatus.TimeConflict, Message = "Time conflicts with another event." };
            }

            _reminderDAL.RemoveRemindersByAppointment(updateAppointment.appointmentId); 
            _appointmentDAL.UpdateAppointment(updateAppointment);

            if (updateAppointment.alertTime.HasValue) ManageReminder(updateAppointment); 

            return new AppointmentResult { Status = AppointmentActionStatus.Success, Message = "Appointment updated successfully." };
        }

        public void DeleteAppointment(Guid appointmentId)
        {
            var appointmentToDelete = _appointmentDAL.GetAppointmentById(appointmentId);
            if(appointmentToDelete != null)
            {
                _reminderDAL.RemoveRemindersByAppointment(appointmentId);
                _appointmentDAL.RemoveAppointment(appointmentToDelete);
            }
        }

        public List<Appointment> GetAppointmentsForCalendar(Guid calendarId)
        {
            return _appointmentDAL.GetAppointmentsByCalendarId(calendarId);
        }

        public Appointment GetAppointmentById(Guid appointmentId)
        {
            return _appointmentDAL.GetAppointmentById(appointmentId);
        }

        public void ManageReminder(Appointment appointment)
        {
            if (appointment.alertTime.HasValue && appointment.alertTime.Value > 0)
            {
                var reminder = new Reminder
                {
                    reminderID = Guid.NewGuid(),
                    appointmentId = appointment.appointmentId,
                    timeBefore = appointment.alertTime.Value 
                };
                _reminderDAL.AddReminder(reminder);
            }
        }


        
    }
}

      
