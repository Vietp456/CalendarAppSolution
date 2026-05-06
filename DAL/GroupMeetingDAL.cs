using OOAD_CALENDAR.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace OOAD_CALENDAR.DAL
{
    public class GroupMeetingDAL
    {
        public void AddGroupMeeting(GroupMeeting newGroupMeeting)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                context.GroupMeetings.Add(newGroupMeeting);
                context.SaveChanges();
            }
        }

        public void RemoveGroupMeeting(GroupMeeting deleteGroupMeeting)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                var groupMeetingToRemove = context.GroupMeetings.Find(deleteGroupMeeting.groupMeetingId);
                if (groupMeetingToRemove != null)
                {
                    context.GroupMeetings.Remove(groupMeetingToRemove);
                    context.SaveChanges();
                }
            }
        }

        public void UpdateGroupMeeting(GroupMeeting updateGroupMeeting)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                var groupMeetingToUpdate = context.GroupMeetings.Find(updateGroupMeeting.groupMeetingId);
                if (groupMeetingToUpdate != null)
                {
                    groupMeetingToUpdate.name = updateGroupMeeting.name;
                    groupMeetingToUpdate.location = updateGroupMeeting.location;
                    groupMeetingToUpdate.description = updateGroupMeeting.description;
                    groupMeetingToUpdate.startTime = updateGroupMeeting.startTime;
                    groupMeetingToUpdate.endTime = updateGroupMeeting.endTime;
                    groupMeetingToUpdate.alertTime = updateGroupMeeting.alertTime;

                    context.SaveChanges();
                }
            }
        }

        public GroupMeeting GetGroupMeetingById(Guid groupMeetingId)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                return context.GroupMeetings
                              .Include(g => g.meetings.Select(m => m.user))
                              .FirstOrDefault(g => g.groupMeetingId == groupMeetingId);
            }
        }

        public List<GroupMeeting> GetGroupMeetingsByUserId(Guid userId)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                return context.GroupMeetings 
                      .Include(g => g.meetings.Select(m => m.user))
                      .Where(g => g.meetings.Any(m => m.userId == userId))
                      .OrderBy(g => g.startTime)
                      .ToList();
            }
        }

        public List<GroupMeeting> GetAllGroupMeetings()
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                return context.GroupMeetings.ToList();
            }
        }
        public GroupMeeting FindGroupMeetingMatch(string name, DateTime startTime, DateTime endTime)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                var normalizedName = (name ?? string.Empty).Trim().ToLower();
                return context.GroupMeetings.FirstOrDefault(g =>
                g.name.ToLower() == normalizedName && g.startTime == startTime && g.endTime == endTime);
            }
        }

        public void RemoveUserFromOverlappingGroupMeetings(Guid userId, DateTime startTime, DateTime endTime)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                var meetingsToRemove = context.Meetings
                    .Include(m => m.groupMeeting)
                    .Where(m => m.userId == userId &&
                                !(m.groupMeeting.endTime <= startTime || m.groupMeeting.startTime >= endTime))
                    .ToList();

                if (meetingsToRemove.Count > 0)
                {
                    context.Meetings.RemoveRange(meetingsToRemove);
                    context.SaveChanges();
                }
            }
        }

        public void AddUserToGroupMeeting(Guid groupMeetingId, Guid userId)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                if (!context.Meetings.Any(m => m.groupMeetingId == groupMeetingId && m.userId == userId))
                {
                    var meeting = new Meeting
                    {
                        meetingId = Guid.NewGuid(),
                        groupMeetingId = groupMeetingId,
                        userId = userId
                    };
                    context.Meetings.Add(meeting);
                    context.SaveChanges();
                }
            }
        }

        public void RemoveUserFromGroupMeeting(Guid groupMeetingId, Guid userId)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                var meeting = context.Meetings.FirstOrDefault(m => m.groupMeetingId == groupMeetingId && m.userId == userId);
                if (meeting != null)
                {
                    context.Meetings.Remove(meeting);
                    context.SaveChanges();
                }
            }
        }

        

        public List<GroupMeeting> GetGroupMeetingsByDateRange(Guid userId, DateTime startDate, DateTime endDate)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                return context.GroupMeetings
                              .Where(g => g.meetings.Any(m => m.userId == userId) && g.startTime >= startDate && g.endTime <= endDate)
                              .ToList();
            }
        }

        public bool HasTimeConflict(Guid userId, DateTime startTime, DateTime endTime, Guid? excludeGmId = null)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                if (startTime >= endTime) return true;

                return context.GroupMeetings.Any(g =>
                       (excludeGmId == null || g.groupMeetingId != excludeGmId) &&
                       g.meetings.Any(m => m.userId == userId) &&
                       !(g.endTime <= startTime || g.startTime >= endTime));
            }
        }
    }
}