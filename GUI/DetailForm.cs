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
    public partial class DetailForm : Form
    {
        private Guid _eventId;
        private bool _isGroupMeeting;
        private bool _canEdit;
        private bool _isModified = false;

        private Appointment _currentAppt;
        private GroupMeeting _currentGroupMeeting;

        private UserBLL _userBLL = new UserBLL();
        private AppointmentBLL _appointmentBLL = new AppointmentBLL();
        private GroupMeetingBLL _groupMeetingBLL = new GroupMeetingBLL();
        public DetailForm(Guid eventId, bool isGroupMeeting)
        {
            InitializeComponent();
            _eventId = eventId;
            _isGroupMeeting = isGroupMeeting;

           
            cbReminder.Items.Clear();
            cbReminder.Items.AddRange(new string[] { "None", "15 minutes", "30 minutes", "1 hour", "1 day" });

            this.Load += DetailForm_Load;
        }

        private void DetailForm_Load(object sender, EventArgs e)
        {
            // Chặn quyền chỉnh sửa của tất cả Control (Chế độ Read-Only)
            tbName.Enabled = false;
            tbLocation.Enabled = false;
            rtbDescription.Enabled = false;
            dtpStartTime.Enabled = false;
            dtpEndTime.Enabled = false;
            cbReminder.Enabled = false;
            ListAddedUser.Enabled = false;

            // Custom format cho thời gian
            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpEndTime.Format = DateTimePickerFormat.Custom;
            dtpEndTime.CustomFormat = "dd/MM/yyyy HH:mm";

            LoadEventDetails();
        }

        private void LoadEventDetails()
        {
            if (!_isGroupMeeting)
            {
                lbName.Text = "Appointment Name:";
                ListAddedUser.Visible = false;

                
                _currentAppt = _appointmentBLL.GetAppointmentById(_eventId);
                if (_currentAppt != null)
                {
                    tbName.Text = _currentAppt.name;
                    tbLocation.Text = _currentAppt.location;
                    rtbDescription.Text = _currentAppt.description;
                    dtpStartTime.Value = _currentAppt.startTime;
                    dtpEndTime.Value = _currentAppt.endTime;
                    SetReminderUI(_currentAppt.alertTime);

                    _canEdit = true;
                }
            }
            else
            {
                lbName.Text = "Group Meeting Name:";
                ListAddedUser.Visible = true;
                
                txtHost.Visible = true;
                label2.Visible = true;

                // Lấy thông tin Group Meeting
                var groupMeetings = _groupMeetingBLL.GetMyGroupMeetings(GlobalContext.CurrentUserId);
                _currentGroupMeeting = groupMeetings.FirstOrDefault(m => m.groupMeetingId == _eventId);

                if (_currentGroupMeeting != null)
                {
                    txtHost.Text= _userBLL.GetUserById(_currentGroupMeeting.hostId).username;
                    tbName.Text = _currentGroupMeeting.name;
                    tbLocation.Text = _currentGroupMeeting.location;
                    rtbDescription.Text = _currentGroupMeeting.description;
                    dtpStartTime.Value = _currentGroupMeeting.startTime;
                    dtpEndTime.Value = _currentGroupMeeting.endTime;
                    SetReminderUI(_currentGroupMeeting.alertTime);

                    ListAddedUser.Items.Clear();
                    if (_currentGroupMeeting.meetings != null)
                    {
                        foreach (var m in _currentGroupMeeting.meetings)
                        {
                            if (m.user != null)
                            {
                                ListAddedUser.Items.Add(m.user.username);
                            }
                        }
                    }

                    _canEdit = (_currentGroupMeeting.hostId == GlobalContext.CurrentUserId);
                }
            }

            
            btEdit.Visible = _canEdit;
            btDelete.Visible = _canEdit;
        }

        private void SetReminderUI(int? timeBefore)
        {
            if (timeBefore == null) cbReminder.SelectedIndex = 0;
            else if (timeBefore == 15) cbReminder.SelectedIndex = 1;
            else if (timeBefore == 30) cbReminder.SelectedIndex = 2;
            else if (timeBefore == 60) cbReminder.SelectedIndex = 3;
            else if (timeBefore == 1440) cbReminder.SelectedIndex = 4;
            else cbReminder.SelectedIndex = 0;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = _isModified ? DialogResult.OK : DialogResult.Cancel;
            this.Close();
        }

        private void btEdit_Click(object sender, EventArgs e)
        {
            DialogResult res;

            if (!_isGroupMeeting)
            {
                AppointmentForm f = new AppointmentForm(_currentAppt);
                res = f.ShowDialog();
            }
            else
            {
                GroupmeetingForm f = new GroupmeetingForm(_currentGroupMeeting);
                res = f.ShowDialog();
            }

            if (res == DialogResult.OK)
            {
                LoadEventDetails();
                _isModified = true;
            }
        }

        private void btDelete_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to delete this event?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                if (!_isGroupMeeting)
                    _appointmentBLL.DeleteAppointment(_eventId);
                else
                    _groupMeetingBLL.RemoveGroupMeeting(_eventId);

                MessageBox.Show("Deleted successfully!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
