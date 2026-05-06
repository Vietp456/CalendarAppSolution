using OOAD_CALENDAR.BLL;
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
    public partial class MainForm : Form
    {
        private CalendarBLL _calendarBLL = new CalendarBLL();
        private int currentMonth = DateTime.Now.Month;
        private int currentYear = DateTime.Now.Year;

        public MainForm()
        {

            InitializeComponent();
            monthCalendar1.DateChanged += MonthCalendar1_DateChanged;
        }

        private void MonthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            LoadLayout();
        }

        private void ddbShowBy_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadLayout();
        }

        void LoadLayout()
        {
            lblHello.Text = "Xin chào: " + GlobalContext.CurrentUsername;
            tlpCalendar.Controls.Clear();

            for (int h = 0; h < 24; h++)
            {
                Label lbl = new Label { Text = $"{h:D2}:00", TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill };
                tlpCalendar.Controls.Add(lbl, 0, h + 1);
            }

            string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

            DateTime selectedDate = monthCalendar1.SelectionStart.Date;
            int delta = DayOfWeek.Monday - selectedDate.DayOfWeek;
            if (delta > 0) delta -= 7;
            DateTime startOfWeek = selectedDate.AddDays(delta);

            for (int i = 0; i < 7; i++)
            {
                DateTime currentDay = startOfWeek.AddDays(i);
                Label lbl = new Label { Text = $"{days[i]}|{currentDay:dd/MM}", TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
                tlpCalendar.Controls.Add(lbl, i + 1, 0);
            }

            for (int col = 1; col <= 7; col++)
            {
                for (int row = 1; row <= 24; row++)
                {
                    Panel pnl = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, Tag = new Point(col, row) };
                    pnl.Click += Pnl_Click;
                    pnl.MouseEnter += (s, e) => { ((Panel)s).BackColor = Color.LightCyan; };
                    pnl.MouseLeave += (s, e) => { ((Panel)s).BackColor = Color.White; };
                    tlpCalendar.Controls.Add(pnl, col, row);
                }
            }

            LoadEventsToGrid(startOfWeek);
        }

        public void ReloadEvents()
        {
            for (int col = 1; col <= 7; col++)
            {
                for (int row = 1; row <= 24; row++)
                {
                    var panel = tlpCalendar.GetControlFromPosition(col, row) as Panel;
                    if (panel != null)
                    {
                        var eventLabels = panel.Controls.OfType<Label>().ToList();
                        foreach (var lbl in eventLabels)
                        {
                            panel.Controls.Remove(lbl);
                            lbl.Dispose();
                        }
                    }
                }
            }

            DateTime selectedDate = monthCalendar1.SelectionStart.Date;
            int delta = DayOfWeek.Monday - selectedDate.DayOfWeek;
            if (delta > 0) delta -= 7;
            DateTime startOfWeek = selectedDate.AddDays(delta);

            LoadEventsToGrid(startOfWeek);
        }

        private void LoadEventsToGrid(DateTime startOfWeek)
        {
            if (GlobalContext.CurrentCalendarId == Guid.Empty) return;

            DateTime endOfWeek = startOfWeek.AddDays(7);

            Guid userId = GlobalContext.CurrentUserId;
            Guid calId = GlobalContext.CurrentCalendarId;

            var events = _calendarBLL.GetEventsForUserByWeek(calId, userId, startOfWeek);

            foreach (var ev in events)
            {
                // 1. Tính toán cột (Ngày)
                int colIndex = (int)ev.StartTime.DayOfWeek - (int)DayOfWeek.Monday;
                if (colIndex < 0) colIndex += 7;
                colIndex += 1;

                // 2. Tính toán dòng bắt đầu và dòng kết thúc 
                int startRow = ev.StartTime.Hour + 1;
                int durationHours = (int)Math.Ceiling((ev.EndTime - ev.StartTime).TotalHours);
                if (durationHours <= 0) durationHours = 1; // Ít nhất chiếm 1 ô

                int remainingHours = durationHours;
                int currentRow = startRow;
                int currentCol = colIndex;

                while (remainingHours > 0 && currentCol <= 7)
                {
                    int endRowForToday = Math.Min(currentRow + remainingHours, 25);
                    for (int r = currentRow; r < endRowForToday; r++)
                    {
                        var panel = (Panel)tlpCalendar.GetControlFromPosition(currentCol, r);
                        if (panel != null)
                        {
                            Label lblEvent = new Label
                            {
                                Text = (r == startRow && currentCol == colIndex) ? ev.Title : "",
                                BackColor = ev.IsGroupMeeting ? Color.LightBlue : Color.LightGreen,
                                Dock = DockStyle.Fill,
                                TextAlign = ContentAlignment.MiddleCenter,
                                Cursor = Cursors.Hand,
                                Tag = ev
                            };
                            lblEvent.Click += EventLabel_Click;
                            panel.Controls.Add(lblEvent);
                            lblEvent.BringToFront();
                        }
                    }
                    remainingHours -= (endRowForToday - currentRow);
                    currentRow = 1; // Nhảy sang dòng 00:00 của ngày tiếp theo
                    currentCol++;
                }
            }
        }

        private void Pnl_Click(object sender, EventArgs e)
        {
            Panel clickedPanel = (Panel)sender;
            Point pos = (Point)clickedPanel.Tag;

            DateTime selectedDateGrid = monthCalendar1.SelectionStart.Date;
            int delta = DayOfWeek.Monday - selectedDateGrid.DayOfWeek;
            if (delta > 0) delta -= 7;
            DateTime startOfWeek = selectedDateGrid.AddDays(delta);

            DateTime selectedDate = startOfWeek.AddDays(pos.X - 1);
            int selectedHour = pos.Y - 1;
            DateTime exactTime = new DateTime(selectedDate.Year, selectedDate.Month, selectedDate.Day, selectedHour, 0, 0);

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Create Appointment", null, (s, ev) =>
            {
                AppointmentForm f = new AppointmentForm(exactTime);
                if (f.ShowDialog() == DialogResult.OK) LoadLayout();
            });
            menu.Items.Add("Create Group Meeting", null, (s, ev) =>
            {
                GroupmeetingForm f = new GroupmeetingForm(exactTime);
                if (f.ShowDialog() == DialogResult.OK) LoadLayout();
            });
            menu.Show(Cursor.Position);
        }

        private void EventLabel_Click(object sender, EventArgs e)
        {
            Label clickedLabel = (Label)sender;
            var eventInfo = (CalendarEventDTO)clickedLabel.Tag;

            // Truyền ID và Loại sự kiện sang DetailForm
            DetailForm f = new DetailForm(eventInfo.EventId, eventInfo.IsGroupMeeting);
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadLayout(); // Load lại lịch nếu có xóa/sửa
            }
        }
        private void tlpCalendar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCreateApoint_Click(object sender, EventArgs e)
        {
            AppointmentForm f = new AppointmentForm(DateTime.Now);
            if (f.ShowDialog() == DialogResult.OK) LoadLayout();
        }

        private void btnCreateGroup_Click(object sender, EventArgs e)
        {
            GroupmeetingForm f = new GroupmeetingForm(DateTime.Now);
            if (f.ShowDialog() == DialogResult.OK) LoadLayout();
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            monthCalendar1.DateChanged -= MonthCalendar1_DateChanged;

            monthCalendar1.SelectionStart = DateTime.Today;
            monthCalendar1.SelectionEnd = DateTime.Today;

            monthCalendar1.DateChanged += MonthCalendar1_DateChanged;

            LoadLayout();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                
                this.Close();
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
            }

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {

                Application.Exit();
            }
        }

    }
}
