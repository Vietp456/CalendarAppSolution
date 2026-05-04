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
                        appoitmentId = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 200),
                        location = c.String(),
                        description = c.String(),
                        startTime = c.DateTime(nullable: false),
                        endTime = c.DateTime(nullable: false),
                        calendarId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.appoitmentId)
                .ForeignKey("dbo.Calendar", t => t.calendarId, cascadeDelete: true)
                .Index(t => t.calendarId);
            
            CreateTable(
                "dbo.Calendar",
                c => new
                    {
                        calendarId = c.Guid(nullable: false),
                        timeZone = c.String(),
                        userId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.calendarId)
                .ForeignKey("dbo.Users", t => t.userId, cascadeDelete: true)
                .Index(t => t.userId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        userId = c.Guid(nullable: false),
                        name = c.String(nullable: false),
                        password = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.userId);
            
            CreateTable(
                "dbo.Meetings",
                c => new
                    {
                        meetingId = c.Guid(nullable: false),
                        userId = c.Guid(nullable: false),
                        groupMeetingId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.meetingId)
                .ForeignKey("dbo.GroupMeeting", t => t.groupMeetingId, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.userId)
                .Index(t => t.userId)
                .Index(t => t.groupMeetingId);
            
            CreateTable(
                "dbo.GroupMeeting",
                c => new
                    {
                        groupMeetingId = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 200),
                        location = c.String(),
                        description = c.String(),
                        startTime = c.DateTime(nullable: false),
                        endTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.groupMeetingId);
            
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
            DropForeignKey("dbo.Reminder", "appointmentId", "dbo.Appointment");
            DropForeignKey("dbo.Calendar", "userId", "dbo.Users");
            DropForeignKey("dbo.Meetings", "userId", "dbo.Users");
            DropForeignKey("dbo.Meetings", "groupMeetingId", "dbo.GroupMeeting");
            DropForeignKey("dbo.Appointment", "calendarId", "dbo.Calendar");
            DropIndex("dbo.Reminder", new[] { "appointmentId" });
            DropIndex("dbo.Meetings", new[] { "groupMeetingId" });
            DropIndex("dbo.Meetings", new[] { "userId" });
            DropIndex("dbo.Calendar", new[] { "userId" });
            DropIndex("dbo.Appointment", new[] { "calendarId" });
            DropTable("dbo.Reminder");
            DropTable("dbo.GroupMeeting");
            DropTable("dbo.Meetings");
            DropTable("dbo.Users");
            DropTable("dbo.Calendar");
            DropTable("dbo.Appointment");
        }
    }
}
