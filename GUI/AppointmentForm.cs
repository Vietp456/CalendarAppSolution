using OOAD_CALENDAR.BLL;
using OOAD_CALENDAR.MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOAD_CALENDAR.GUI
{
    public partial class AppointmentForm : Form
    {
        private AppointmentBLL _appointmentBLL = new AppointmentBLL();
        private GroupMeetingBLL _groupMeetingBLL = new GroupMeetingBLL();

        private bool _isEditMode = false;
        private Guid _editId;
        public AppointmentForm(DateTime selectedTime)
        {
            InitializeComponent();

            SetupUI();

            dtpStartTime.Value = selectedTime;
            dtpEndTime.Value = selectedTime.AddHours(1);
        }

        public AppointmentForm(Appointment apptToEdit)
        {
            InitializeComponent();
            SetupUI();

            _isEditMode = true;
            _editId = apptToEdit.appointmentId;

            this.Text = "Edit Appointment";
            tbName.Text = apptToEdit.name;
            tbLocation.Text = apptToEdit.location;
            rtbDescription.Text = apptToEdit.description;
            dtpStartTime.Value = apptToEdit.startTime;
            dtpEndTime.Value = apptToEdit.endTime;

            if (apptToEdit.alertTime == 15) cbReminder.SelectedIndex = 1;
            else if (apptToEdit.alertTime == 30) cbReminder.SelectedIndex = 2;
            else if (apptToEdit.alertTime == 60) cbReminder.SelectedIndex = 3;
            else if (apptToEdit.alertTime == 1440) cbReminder.SelectedIndex = 4;
            else cbReminder.SelectedIndex = 0;
        }

        private void SetupUI()
        {
            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpEndTime.Format = DateTimePickerFormat.Custom;
            dtpEndTime.CustomFormat = "dd/MM/yyyy HH:mm";
            cbReminder.Items.AddRange(new string[] { "None", "15 minutes", "30 minutes", "1 hour", "1 day" });
            cbReminder.SelectedIndex = 0;
            btDelete.Visible = false;   
        }

        private void AppointmentForm_Load(object sender, EventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            int? alertMinutes = null;
            if (cbReminder.SelectedIndex > 0)
            {
                if (cbReminder.SelectedIndex == 1) alertMinutes = 15;
                else if (cbReminder.SelectedIndex == 2) alertMinutes = 30;
                else if (cbReminder.SelectedIndex == 3) alertMinutes = 60; 
                else if (cbReminder.SelectedIndex == 4) alertMinutes = 1440;
            }


            Appointment newAppt = new Appointment
            {
                name = tbName.Text.Trim(),
                location = tbLocation.Text.Trim(),
                description = rtbDescription.Text.Trim(),
                startTime = dtpStartTime.Value,
                endTime = dtpEndTime.Value,
                calendarId = GlobalContext.CurrentCalendarId, 
                alertTime = alertMinutes
            };

            AppointmentResult result;

            
            if (_isEditMode)
            {
                newAppt.appointmentId = _editId;
                result = _appointmentBLL.UpdateAppointment(newAppt, GlobalContext.CurrentUserId);
            }
            else
            {
                newAppt.calendarId = GlobalContext.CurrentCalendarId;
                result = _appointmentBLL.ProcessAddAppointment(newAppt, false, GlobalContext.CurrentUserId);
            }

            if (result.Status == AppointmentActionStatus.ExactGroupMeetingMatch)
            {
                var prompt = MessageBox.Show(result.Message, "Join Group Meeting", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (prompt == DialogResult.Yes && result.IntendedGroupMeeting != null)
                {
                    var joinResult = _groupMeetingBLL.JoinGroupMeeting(result.IntendedGroupMeeting.groupMeetingId, GlobalContext.CurrentUserId, GlobalContext.CurrentCalendarId);
                    if (joinResult.Status == AppointmentActionStatus.Success)
                    {
                        MessageBox.Show(joinResult.Message);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(joinResult.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                return;
            }

            if (result.Status == AppointmentActionStatus.TimeConflict)
            {
                var prompt = MessageBox.Show(result.Message, "Time Conflict", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (prompt == DialogResult.Yes)
                {
                    var replaceResult = _appointmentBLL.ProcessAddAppointment(newAppt, true, GlobalContext.CurrentUserId);
                    if (replaceResult.Status == AppointmentActionStatus.Success)
                    {
                        MessageBox.Show(replaceResult.Message);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(replaceResult.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                return;
            }

            if (result.Status == AppointmentActionStatus.Success)
            {
                MessageBox.Show(result.Message);
                this.DialogResult = DialogResult.OK; 
                this.Close();
            }
            else
            {
                MessageBox.Show(result.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
