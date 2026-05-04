using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAD_CALENDAR.GUI
{
    public static class GlobalContext
    {
        public static Guid CurrentUserId { get; set; }
        public static Guid CurrentCalendarId { get; set; }
        public static string CurrentUsername { get; set; }
    }
}
