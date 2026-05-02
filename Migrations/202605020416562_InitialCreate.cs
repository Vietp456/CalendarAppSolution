namespace OOAD_CALENDAR.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Appointment",
                c => new
                    {
                        appointmentID = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 200),
                        location = c.String(),
                        description = c.String(),
                        startTime = c.DateTime(nullable: false),
                        endTime = c.DateTime(nullable: false),
                        calendarID = c.Guid(nullable: false),
                        Discriminator = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => t.appointmentID)
                .ForeignKey("dbo.Calendar", t => t.calendarID, cascadeDelete: true)
                .Index(t => t.calendarID);
            
            CreateTable(
                "dbo.Calendar",
                c => new
                    {
                        calendarID = c.Guid(nullable: false),
                        timeZone = c.String(),
                        userId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.calendarID)
                .ForeignKey("dbo.Users", t => t.userId, cascadeDelete: true)
                .Index(t => t.userId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        userId = c.Guid(nullable: false),
                        name = c.String(nullable: false),
                        password = c.String(nullable: false),
                        GroupMeeting_appointmentID = c.Guid(),
                    })
                .PrimaryKey(t => t.userId)
                .ForeignKey("dbo.Appointment", t => t.GroupMeeting_appointmentID)
                .Index(t => t.GroupMeeting_appointmentID);
            
            CreateTable(
                "dbo.Reminder",
                c => new
                    {
                        reminderID = c.Guid(nullable: false),
                        timeBefore = c.Int(nullable: false),
                        appointmentId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.reminderID)
                .ForeignKey("dbo.Appointment", t => t.appointmentId, cascadeDelete: true)
                .Index(t => t.appointmentId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Users", "GroupMeeting_appointmentID", "dbo.Appointment");
            DropForeignKey("dbo.Reminder", "appointmentId", "dbo.Appointment");
            DropForeignKey("dbo.Calendar", "userId", "dbo.Users");
            DropForeignKey("dbo.Appointment", "calendarID", "dbo.Calendar");
            DropIndex("dbo.Reminder", new[] { "appointmentId" });
            DropIndex("dbo.Users", new[] { "GroupMeeting_appointmentID" });
            DropIndex("dbo.Calendar", new[] { "userId" });
            DropIndex("dbo.Appointment", new[] { "calendarID" });
            DropTable("dbo.Reminder");
            DropTable("dbo.Users");
            DropTable("dbo.Calendar");
            DropTable("dbo.Appointment");
        }
    }
}
