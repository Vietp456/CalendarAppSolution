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
        public MainForm()
        {
            InitializeComponent();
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
            // 1. Điền giờ vào Cột 0 (từ Hàng 1 đến 24)
            for (int h = 0; h < 24; h++)
            {
                Label lbl = new Label
                {
                    Text = $"{h:D2}:00",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill
                };
                tlpCalendar.Controls.Add(lbl, 0, h + 1);
            }

            // 2. Điền Thứ và Ngày vào Hàng 0 (từ Cột 1 đến 7)
            string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            DateTime startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + (int)DayOfWeek.Monday);

            for (int i = 0; i < 7; i++)
            {
                DateTime currentDay = startOfWeek.AddDays(i);
                Label lbl = new Label
                {
                    Text = $"{days[i]}|{currentDay:dd/MM}",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                };
                tlpCalendar.Controls.Add(lbl, i + 1, 0);
            }
            GenerateCalendarGrid();
        }

        private void GenerateCalendarGrid()
        {


            // 2. Thêm Cột Giờ và Hàng Thứ (Sử dụng đoạn code giải thích ở trên)
            // ... (Code điền giờ và thứ của bạn ở đây) ...

            // 3. Lấp đầy các ô trống bằng Panel để bắt sự kiện Click
            for (int col = 1; col <= 7; col++)
            {
                for (int row = 1; row <= 24; row++)
                {
                    Panel pnl = new Panel
                    {
                        Dock = DockStyle.Fill,
                        Margin = new Padding(0),
                        BorderStyle = BorderStyle.FixedSingle, // Để hiện khung mờ cho dễ nhìn
                        BackColor = Color.White
                    };

                    // Lưu tọa độ vào Tag để dùng khi Click
                    pnl.Tag = new Point(col, row);
                    pnl.Click += Pnl_Click; // Gán sự kiện click

                    // Hiệu ứng đổi màu khi di chuột qua
                    pnl.MouseEnter += (s, e) => { ((Panel)s).BackColor = Color.LightCyan; };
                    pnl.MouseLeave += (s, e) => { ((Panel)s).BackColor = Color.White; };

                    tlpCalendar.Controls.Add(pnl, col, row);
                }
            }
        }

        private void Pnl_Click(object sender, EventArgs e)
        {
            Panel clickedPanel = (Panel)sender;
            Point pos = (Point)clickedPanel.Tag;

            // Mở form tạo cuộc hẹn
            // AppointmentForm f = new AppointmentForm(pos.X, pos.Y);
            // f.ShowDialog();

            MessageBox.Show($"Bạn chọn Thứ {pos.X} - Khung giờ: {pos.Y - 1}:00");
        }
    }
}
