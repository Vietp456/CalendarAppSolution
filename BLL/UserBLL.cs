using OOAD_CALENDAR.DAL;
using OOAD_CALENDAR.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAD_CALENDAR.BLL
{
    public class UserBLL
    {
        private UserDAL _userDAL = new UserDAL();

        // Hàm lấy danh sách User để GUI gọi
        public List<User> GetAllUsers()
        {
            return _userDAL.GetAllUsers();
        }

        public List<User> GetListUsersBySearch(string search) 
        {
            return _userDAL.GetListUsersBySearch(search);
        }
        public User GetUserById(Guid id) {
            return _userDAL.GetUserById(id);

        }
    }
}
