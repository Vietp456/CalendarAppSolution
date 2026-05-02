using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OOAD_CALENDAR.MODEL
{
    [Table("Calendar")]
    public class Calendar

    {
        [Key]
        public Guid calendarID { get; set; } = Guid.NewGuid();
        public string timeZone { get; set; } // số phút trước lịch họp

        public virtual Collection<Appointment> Appointments { get; set; }


        public Guid userId { get; set; }
        [ForeignKey("userId")]
        public virtual User user { get; set; }

    }
}
