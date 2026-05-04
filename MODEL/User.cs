using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAD_CALENDAR.MODEL
{
    public class User
    {
        [Key]
        public Guid userId { get; set; } = Guid.NewGuid();
        [Required]
        public string username { get; set; }
        [Required]
        public string password { get; set; }

        public virtual ICollection<Meeting> meetings { get; set; }
    }
}
