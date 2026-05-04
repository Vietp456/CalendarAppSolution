using OOAD_CALENDAR.DAL;
using OOAD_CALENDAR.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using System.Transactions;

namespace OOAD_CALENDAR.BLL
{
    public class AuthBLL
    {
        private UserDAL _userDAL = new UserDAL();
        private CalendarDAL _calendarDAL = new CalendarDAL();
        
        public bool Register(string newUsername, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newUsername) || string.IsNullOrWhiteSpace(newPassword))
                return false;

            if (_userDAL.GetUserByUsername(newUsername) != null)
                return false; // Tên đăng nhập đã tồn tại

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);

            //hash password 
            var newUser = new User
            {
                userId = Guid.NewGuid(),
                username = newUsername,
                password = hashedPassword
            };
            try
            {
                _userDAL.AddUser(newUser);
                _calendarDAL.CreateCalendarForUser(newUser.userId);
                return true;
            }
            catch
                {
                    return false; 
                }
            
        }

        public User Login(string username, string password)
        {
            var user = _userDAL.GetUserByUsername(username);

            if(user != null && BCrypt.Net.BCrypt.Verify(password, user.password))
            {
                return user;
            }
            return null;    
        }
    }
}
