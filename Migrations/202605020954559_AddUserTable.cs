namespace OOAD_CALENDAR.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUserTable : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.GroupMeeting", "id", "dbo.Appointment");
            DropForeignKey("dbo.Meetings", "groupMeetingId", "dbo.GroupMeeting");
            DropForeignKey("dbo.Reminder", "appointmentId", "dbo.Appointment");
            DropIndex("dbo.GroupMeeting", new[] { "id" });
            DropPrimaryKey("dbo.Appointment");
            DropPrimaryKey("dbo.GroupMeeting");
            AddColumn("dbo.Appointment", "appoitmentId", c => c.Guid(nullable: false));
            AddColumn("dbo.GroupMeeting", "groupMeetingId", c => c.Guid(nullable: false));
            AddColumn("dbo.GroupMeeting", "Name", c => c.String(nullable: false, maxLength: 200));
            AddColumn("dbo.GroupMeeting", "location", c => c.String());
            AddColumn("dbo.GroupMeeting", "description", c => c.String());
            AddColumn("dbo.GroupMeeting", "startTime", c => c.DateTime(nullable: false));
            AddColumn("dbo.GroupMeeting", "endTime", c => c.DateTime(nullable: false));
            AddPrimaryKey("dbo.Appointment", "appoitmentId");
            AddPrimaryKey("dbo.GroupMeeting", "groupMeetingId");
            AddForeignKey("dbo.Meetings", "groupMeetingId", "dbo.GroupMeeting", "groupMeetingId", cascadeDelete: true);
            AddForeignKey("dbo.Reminder", "appointmentId", "dbo.Appointment", "appoitmentId", cascadeDelete: true);
            DropColumn("dbo.Appointment", "id");
            DropColumn("dbo.GroupMeeting", "id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.GroupMeeting", "id", c => c.Guid(nullable: false));
            AddColumn("dbo.Appointment", "id", c => c.Guid(nullable: false));
            DropForeignKey("dbo.Reminder", "appointmentId", "dbo.Appointment");
            DropForeignKey("dbo.Meetings", "groupMeetingId", "dbo.GroupMeeting");
            DropPrimaryKey("dbo.GroupMeeting");
            DropPrimaryKey("dbo.Appointment");
            DropColumn("dbo.GroupMeeting", "endTime");
            DropColumn("dbo.GroupMeeting", "startTime");
            DropColumn("dbo.GroupMeeting", "description");
            DropColumn("dbo.GroupMeeting", "location");
            DropColumn("dbo.GroupMeeting", "Name");
            DropColumn("dbo.GroupMeeting", "groupMeetingId");
            DropColumn("dbo.Appointment", "appoitmentId");
            AddPrimaryKey("dbo.GroupMeeting", "id");
            AddPrimaryKey("dbo.Appointment", "id");
            CreateIndex("dbo.GroupMeeting", "id");
            AddForeignKey("dbo.Reminder", "appointmentId", "dbo.Appointment", "id", cascadeDelete: true);
            AddForeignKey("dbo.Meetings", "groupMeetingId", "dbo.GroupMeeting", "id");
            AddForeignKey("dbo.GroupMeeting", "id", "dbo.Appointment", "id");
        }
    }
}
