using OOAD_CALENDAR.DAL;
using OOAD_CALENDAR.MODEL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace OOAD_CALENDAR.BLL
{
    public class GroupMeetingBLL
    {
        private GroupMeetingDAL _groupMeetingDAL = new GroupMeetingDAL();
        private ConflictDetectionBLL _conflictBLL = new ConflictDetectionBLL();
        private ReminderDAL _reminderDAL = new ReminderDAL();

        public AppointmentResult CreateGroupMeeting(GroupMeeting newGroupMeeting, Guid userId, Guid calendarId, List<Guid> invitedUserIds)
        {
            // Kiểm tra tính hợp lệ của tên cuộc họp
            if (string.IsNullOrEmpty(newGroupMeeting.name))
            {
                return new AppointmentResult
                {
                    Status = AppointmentActionStatus.InvalidInput,
                    Message = "Group meeting name cannot be empty."
                };
            }
            // Kiểm tra tính hợp lệ của thời gian
            if (newGroupMeeting.startTime >= newGroupMeeting.endTime)
            {
                return new AppointmentResult
                {
                    Status = AppointmentActionStatus.InvalidInput,
                    Message = "Start time must be before end time."
                };
            }
            // Kiểm tra xung đột thời gian với các cuộc họp khác
            if (_conflictBLL.HasInternalConflict(calendarId, userId, newGroupMeeting.startTime, newGroupMeeting.endTime))
            {
                return new AppointmentResult
                {
                    Status = AppointmentActionStatus.TimeConflict,
                    Message = "The group meeting time conflicts with another appointment or group meeting."
                };
            }

            newGroupMeeting.groupMeetingId = Guid.NewGuid();
            newGroupMeeting.hostId = userId;
            try
            {
                _groupMeetingDAL.AddGroupMeeting(newGroupMeeting);
                _groupMeetingDAL.AddUserToGroupMeeting(newGroupMeeting.groupMeetingId, userId);

                if (invitedUserIds != null && invitedUserIds.Count > 0)
                {
                    foreach (var guestId in invitedUserIds)
                    {
                        _groupMeetingDAL.AddUserToGroupMeeting(newGroupMeeting.groupMeetingId, guestId);
                    }
                }
                if (newGroupMeeting.alertTime.HasValue) ManageReminder(newGroupMeeting);
            }
            catch (Exception ex)
            {
                return new AppointmentResult { Status = AppointmentActionStatus.InvalidInput, Message = "System Error: " + ex.Message };
            }

            return new AppointmentResult
            {
                Status = AppointmentActionStatus.Success,
                Message = "Group meeting created successfully."
            };
        }

        public AppointmentResult JoinGroupMeeting(Guid groupMeetingId, Guid userId, Guid calendarId)
        {
            var groupMeeting = _groupMeetingDAL.GetGroupMeetingById(groupMeetingId);
            if (groupMeeting == null)
            {
                return new AppointmentResult
                {
                    Status = AppointmentActionStatus.InvalidInput,
                    Message = "Group meeting not found."
                };
            }
            if (_conflictBLL.HasInternalConflict(calendarId, userId, groupMeeting.startTime, groupMeeting.endTime))
            {
                return new AppointmentResult
                {
                    Status = AppointmentActionStatus.TimeConflict,
                    Message = "Joining this group meeting conflicts with another appointment or group meeting."
                };
            }
            _groupMeetingDAL.AddUserToGroupMeeting(groupMeetingId, userId);
            return new AppointmentResult
            {
                Status = AppointmentActionStatus.Success,
                Message = "Joined group meeting successfully."
            };
        }

        public AppointmentResult UpdateGroupMeeting(GroupMeeting updateGroupMeeting, List<Guid> finalUserIds, Guid userId, Guid calendarId)
        {
            if (string.IsNullOrEmpty(updateGroupMeeting.name) || updateGroupMeeting.startTime >= updateGroupMeeting.endTime)
            {
                return new AppointmentResult
                {
                    Status = AppointmentActionStatus.InvalidInput,
                    Message = "Invalid input details."
                };
            }

            var existingGm = _groupMeetingDAL.GetGroupMeetingById(updateGroupMeeting.groupMeetingId);
            if (existingGm == null) return new AppointmentResult { Status = AppointmentActionStatus.InvalidInput, Message = "Not found." };
            updateGroupMeeting.hostId = existingGm.hostId; // Giữ nguyên Host

            // Check conflict 
            if (_conflictBLL.HasInternalConflict(calendarId, userId, updateGroupMeeting.startTime, updateGroupMeeting.endTime, null, updateGroupMeeting.groupMeetingId))
                return new AppointmentResult { Status = AppointmentActionStatus.TimeConflict, Message = "Time conflict." };

            try
            {
                _groupMeetingDAL.UpdateGroupMeeting(updateGroupMeeting);

                // Xử lý Reminder
                _reminderDAL.RemoveRemindersByGroupMeeting(updateGroupMeeting.groupMeetingId);
                if (updateGroupMeeting.alertTime.HasValue) ManageReminder(updateGroupMeeting);

                // Đồng bộ Users
                var oldUserIds = existingGm.meetings.Select(m => m.userId).ToList();

                // Những user bị XÓA (trừ Host)
                var usersToRemove = oldUserIds.Except(finalUserIds).Where(id => id != updateGroupMeeting.hostId).ToList();
                foreach (var id in usersToRemove)
                    _groupMeetingDAL.RemoveUserFromGroupMeeting(updateGroupMeeting.groupMeetingId, id);

                // Những user mới THÊM
                var usersToAdd = finalUserIds.Except(oldUserIds).ToList();
                foreach (var id in usersToAdd)
                    _groupMeetingDAL.AddUserToGroupMeeting(updateGroupMeeting.groupMeetingId, id);
            }
            catch (Exception ex)
            {
                return new AppointmentResult { Status = AppointmentActionStatus.InvalidInput, Message = "System Error: " + ex.Message };
            }

            return new AppointmentResult
            {
                Status = AppointmentActionStatus.Success,
                Message = "Group meeting updated successfully."
            };
        }

        public void RemoveGroupMeeting(Guid groupMeetingId)
        {
            var gm = _groupMeetingDAL.GetGroupMeetingById(groupMeetingId);
            if (gm != null)
            {
                _reminderDAL.RemoveRemindersByGroupMeeting(groupMeetingId);
                _groupMeetingDAL.RemoveGroupMeeting(gm);
            }
        }

        public List<GroupMeeting> GetMyGroupMeetings(Guid userId)
        {
            return _groupMeetingDAL.GetGroupMeetingsByUserId(userId);
        }

        public void ManageReminder(GroupMeeting groupMeeting)
        {
            if (groupMeeting.alertTime.HasValue && groupMeeting.alertTime.Value > 0)
            {
                var reminder = new Reminder
                {
                    reminderID = Guid.NewGuid(),
                    groupMeetingId = groupMeeting.groupMeetingId,
                    timeBefore = groupMeeting.alertTime.Value
                };
                _reminderDAL.AddReminder(reminder);
            }
        }
    }
        
}
