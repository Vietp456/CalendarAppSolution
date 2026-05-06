using OOAD_CALENDAR.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAD_CALENDAR.DAL
{
    public class UserDAL
    {
        public void AddUser(User newUser)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                context.Users.Add(newUser);
                context.SaveChanges();
            }
        }

        public User GetUserByUsername(string username)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                return context.Users.FirstOrDefault(u => u.username == username);
            }
        }

        public List<User> GetListUsersBySearch(string search)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                return context.Users.Where(u => u.username.Contains(search)).ToList();
            }
        }

        public User GetUserById(Guid id)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                return context.Users.FirstOrDefault(u => u.userId == id);
            }
        }

        


       
        public List<User> GetAllUsers()
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                // Lấy toàn bộ danh sách User từ Database
                return context.Users.ToList();
            }
        }
    }

    public class CalendarDAL
    {
        public void CreateCalendarForUser(Guid userID)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                var newCalendar = new Calendar { userId = userID };
                context.Calendars.Add(newCalendar);
                context.SaveChanges();
            }
        }
        public Calendar GetCalendarByUserId(Guid userId)
        {
            using (var context = new OOAD_CALENDAR_DB())
            {
                return context.Calendars.FirstOrDefault(c => c.userId == userId);
            }
        }

        
    }
}
