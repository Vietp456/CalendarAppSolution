namespace OOAD_CALENDAR.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updatedbv1 : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Reminder", "appointmentId", "dbo.Appointment");
            DropIndex("dbo.Reminder", new[] { "appointmentId" });
            DropPrimaryKey("dbo.Appointment");
            AddColumn("dbo.Appointment", "appointmentId", c => c.Guid(nullable: false));
            AddColumn("dbo.Appointment", "alertTime", c => c.Int());
            AddColumn("dbo.Users", "username", c => c.String(nullable: false));
            AddColumn("dbo.GroupMeeting", "alertTime", c => c.Int());
            AddColumn("dbo.Reminder", "groupMeetingId", c => c.Guid());
            AlterColumn("dbo.Reminder", "appointmentId", c => c.Guid());
            AddPrimaryKey("dbo.Appointment", "appointmentId");
            CreateIndex("dbo.Reminder", "appointmentId");
            CreateIndex("dbo.Reminder", "groupMeetingId");
            AddForeignKey("dbo.Reminder", "groupMeetingId", "dbo.GroupMeeting", "groupMeetingId");
            AddForeignKey("dbo.Reminder", "appointmentId", "dbo.Appointment", "appointmentId");
            DropColumn("dbo.Appointment", "appoitmentId");
            DropColumn("dbo.Users", "name");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Users", "name", c => c.String(nullable: false));
            AddColumn("dbo.Appointment", "appoitmentId", c => c.Guid(nullable: false));
            DropForeignKey("dbo.Reminder", "appointmentId", "dbo.Appointment");
            DropForeignKey("dbo.Reminder", "groupMeetingId", "dbo.GroupMeeting");
            DropIndex("dbo.Reminder", new[] { "groupMeetingId" });
            DropIndex("dbo.Reminder", new[] { "appointmentId" });
            DropPrimaryKey("dbo.Appointment");
            AlterColumn("dbo.Reminder", "appointmentId", c => c.Guid(nullable: false));
            DropColumn("dbo.Reminder", "groupMeetingId");
            DropColumn("dbo.GroupMeeting", "alertTime");
            DropColumn("dbo.Users", "username");
            DropColumn("dbo.Appointment", "alertTime");
            DropColumn("dbo.Appointment", "appointmentId");
            AddPrimaryKey("dbo.Appointment", "appoitmentId");
            CreateIndex("dbo.Reminder", "appointmentId");
            AddForeignKey("dbo.Reminder", "appointmentId", "dbo.Appointment", "appoitmentId", cascadeDelete: true);
        }
    }
}
