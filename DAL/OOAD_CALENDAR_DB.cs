using System;
using System.Data.Entity;
using System.Linq;
using OOAD_CALENDAR.MODEL;

namespace OOAD_CALENDAR
{
    public class OOAD_CALENDAR_DB : DbContext
    {
        // Your context has been configured to use a 'OOAD_CALENDAR_DB' connection string from your application's 
        // configuration file (App.config or Web.config). By default, this connection string targets the 
        // 'OOAD_CALENDAR.OOAD_CALENDAR_DB' database on your LocalDb instance. 
        // 
        // If you wish to target a different database and/or database provider, modify the 'OOAD_CALENDAR_DB' 
        // connection string in the application configuration file.
        public OOAD_CALENDAR_DB()
            : base("name=OOAD_CALENDAR_DB")
        {
            this.Configuration.LazyLoadingEnabled = false;
        }

        // Add a DbSet for each entity type that you want to include in your model. For more information 
        // on configuring and using a Code First model, see http://go.microsoft.com/fwlink/?LinkId=390109.

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Calendar> Calendars { get; set; }
        public virtual DbSet<Appointment> Appointments { get; set; }
        public virtual DbSet<Reminder> Reminders { get; set; }
        public virtual DbSet<GroupMeeting> GroupMeetings { get; set; }

        public virtual DbSet<Meeting> Meetings { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Meeting>()
                .HasRequired(m => m.user)
                .WithMany(u => u.meetings)
                .HasForeignKey(m => m.userId)
                .WillCascadeOnDelete(false);
        }

        
    }

}