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
    public partial class GroupmeetingForm : Form
    {
        private GroupMeetingBLL _groupMeetingBLL = new GroupMeetingBLL();
        private UserBLL _userBLL = new UserBLL();
        private bool _isEditMode = false;
        private Guid _editId;

        private List<User> _finalUsers = new List<User>();

        public GroupmeetingForm(DateTime selectedTime)
        {
            InitializeComponent();

            SetupUI();

            txtHost.Text = GlobalContext.CurrentUsername;

            dtpStartTime.Value = selectedTime;
            dtpEndTime.Value = selectedTime.AddHours(1);

            this.Load += GroupmeetingForm_Load;
            
            
            //xoa user
            ListAddedUser.DoubleClick += ListAddedUser_DoubleClick;
        }

        public GroupmeetingForm(GroupMeeting meetingToEdit)
        {
            InitializeComponent();
            SetupUI();

            _isEditMode = true;
            _editId = meetingToEdit.groupMeetingId;

            var hostUser = _userBLL.GetAllUsers().FirstOrDefault(u => u.userId == meetingToEdit.hostId);
            txtHost.Text = hostUser != null ? hostUser.username : string.Empty;

            this.Text = "Edit Group Meeting";
            tbName.Text = meetingToEdit.name;
            tbLocation.Text = meetingToEdit.location;
            rtbDescription.Text = meetingToEdit.description;
            dtpStartTime.Value = meetingToEdit.startTime;
            dtpEndTime.Value = meetingToEdit.endTime;

            if (meetingToEdit.alertTime == 15) cbReminder.SelectedIndex = 1;
            else if (meetingToEdit.alertTime == 30) cbReminder.SelectedIndex = 2;
            else if (meetingToEdit.alertTime == 60) cbReminder.SelectedIndex = 3;
            else if (meetingToEdit.alertTime == 1440) cbReminder.SelectedIndex = 4;
            else cbReminder.SelectedIndex = 0;


            if(meetingToEdit.meetings != null)
            {
                foreach (var m in meetingToEdit.meetings)
                {
                    if (m.user != null)
                    {
                        _finalUsers.Add(m.user);
                    }
                }
            }

            this.Load += GroupmeetingForm_Load;
            
            ListAddedUser.DoubleClick += ListAddedUser_DoubleClick;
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

            ListAddedUser.DisplayMember = "username";
            ListAddedUser.ValueMember = "userId";
           
        
           

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // Xử lý Reminder
            int? alertMinutes = null;
            if (cbReminder.SelectedIndex > 0)
            {
                if (cbReminder.SelectedIndex == 1) alertMinutes = 15;
                else if (cbReminder.SelectedIndex == 2) alertMinutes = 30;
                else if (cbReminder.SelectedIndex == 3) alertMinutes = 60;
                else if (cbReminder.SelectedIndex == 4) alertMinutes = 1440;
            }

            // Tạo object GroupMeeting (Bạn điều chỉnh properties cho khớp với Model GroupMeeting thực tế của bạn)
            GroupMeeting newMeeting = new GroupMeeting
            {
                name = tbName.Text.Trim(),
                location = tbLocation.Text.Trim(),
                description = rtbDescription.Text.Trim(),
                startTime = dtpStartTime.Value,
                endTime = dtpEndTime.Value,
                alertTime = alertMinutes
            };

            var idList = _finalUsers.Select(u => u.userId).ToList();
            AppointmentResult result;

            if (_isEditMode)
            {
                newMeeting.groupMeetingId = _editId;
                result = _groupMeetingBLL.UpdateGroupMeeting(newMeeting, idList, GlobalContext.CurrentUserId, GlobalContext.CurrentCalendarId);
            }
            else
            {
                result = _groupMeetingBLL.CreateGroupMeeting(newMeeting, GlobalContext.CurrentUserId, GlobalContext.CurrentCalendarId, idList);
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

        private void GroupmeetingForm_Load(object sender, EventArgs e)
        {
            RefreshUserLists();
        }

        private void RefreshUserLists()
        {
            cbbAddUser.SelectedIndexChanged -= CbbAddUser_SelectedIndexChanged;

            // Combobox = All User - Final Users - Mình (Host)
            var allUsers = _userBLL.GetAllUsers();
            var finalIds = _finalUsers.Select(f => f.userId).ToList();

            var availableUsers = allUsers.Where(u => u.userId != GlobalContext.CurrentUserId && !finalIds.Contains(u.userId)).ToList();

            cbbAddUser.DataSource = null;
            cbbAddUser.DataSource = availableUsers;
            cbbAddUser.DisplayMember = "username";
            cbbAddUser.ValueMember = "userId";
            cbbAddUser.SelectedIndex = -1;

            // ListBox = Final Users
            ListAddedUser.DataSource = null;
            ListAddedUser.DataSource = _finalUsers.ToList();
            ListAddedUser.DisplayMember = "username";
            ListAddedUser.ValueMember = "userId";

            cbbAddUser.SelectedIndexChanged += CbbAddUser_SelectedIndexChanged;
        }
        private void CbbAddUser_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbbAddUser.SelectedItem != null)
            {
                var selectedUser = (User)cbbAddUser.SelectedItem;
                _finalUsers.Add(selectedUser);

                this.BeginInvoke((MethodInvoker)delegate {
                    RefreshUserLists();
                });
            }
        }

        private void ListAddedUser_DoubleClick(object sender, EventArgs e)
        {
            if (ListAddedUser.SelectedItem != null)
            {
                var selectedUser = (User)ListAddedUser.SelectedItem;

                if (selectedUser.userId == GlobalContext.CurrentUserId)
                {
                    MessageBox.Show("You cannot remove yourself!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _finalUsers.RemoveAll(u => u.userId == selectedUser.userId);
                RefreshUserLists();
            }
        }

        private void cbbAddUser_TextUpdate(object sender, EventArgs e)
        {
            RefreshUserLists(cbbAddUser.Text.Trim());
            cbbAddUser.DroppedDown = true;
            Cursor.Current = Cursors.Default;
        }

        private void RefreshUserLists(string searchTerm = "")
        {
            cbbAddUser.SelectedIndexChanged -= CbbAddUser_SelectedIndexChanged;

            int selectionStart = cbbAddUser.SelectionStart;
            var availableUsers = _userBLL.GetListUsersBySearch(searchTerm).Where(u => u.userId != GlobalContext.CurrentUserId && !_finalUsers.Any(f => f.userId == u.userId)).ToList();

            cbbAddUser.DataSource = null;
            cbbAddUser.DataSource = availableUsers;
            cbbAddUser.DisplayMember = "username";
            cbbAddUser.ValueMember = "userId";
            
           
            cbbAddUser.Text = searchTerm;
            
            cbbAddUser.SelectionStart = selectionStart;

        
            var finalIds = _finalUsers.Select(f => f.userId).ToList();
            ListAddedUser.DataSource = null;
            ListAddedUser.DataSource = _finalUsers.ToList();
            ListAddedUser.DisplayMember = "username";
            ListAddedUser.ValueMember = "userId";

            cbbAddUser.SelectedIndexChanged += CbbAddUser_SelectedIndexChanged;
        }
    }
}
