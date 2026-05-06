namespace OOAD_CALENDAR.GUI
{
    partial class GroupmeetingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btDelete = new System.Windows.Forms.Button();
            this.dtpEndTime = new System.Windows.Forms.DateTimePicker();
            this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
            this.rtbDescription = new System.Windows.Forms.RichTextBox();
            this.tbLocation = new System.Windows.Forms.TextBox();
            this.lbDescription = new System.Windows.Forms.Label();
            this.tbName = new System.Windows.Forms.TextBox();
            this.lbEndTime = new System.Windows.Forms.Label();
            this.lbLocation = new System.Windows.Forms.Label();
            this.lbStartTime = new System.Windows.Forms.Label();
            this.lbName = new System.Windows.Forms.Label();
            this.cbbAddUser = new System.Windows.Forms.ComboBox();
            this.lbAddUser = new System.Windows.Forms.Label();
            this.ListAddedUser = new System.Windows.Forms.ListBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cbReminder = new System.Windows.Forms.ComboBox();
            this.lbReminder = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtHost = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(664, 412);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(98, 26);
            this.btnOK.TabIndex = 10;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(411, 412);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(98, 26);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btDelete
            // 
            this.btDelete.Location = new System.Drawing.Point(541, 412);
            this.btDelete.Name = "btDelete";
            this.btDelete.Size = new System.Drawing.Size(98, 26);
            this.btDelete.TabIndex = 9;
            this.btDelete.Text = "Delete";
            this.btDelete.UseVisualStyleBackColor = true;
            // 
            // dtpEndTime
            // 
            this.dtpEndTime.Location = new System.Drawing.Point(118, 368);
            this.dtpEndTime.Name = "dtpEndTime";
            this.dtpEndTime.Size = new System.Drawing.Size(200, 22);
            this.dtpEndTime.TabIndex = 4;
            // 
            // dtpStartTime
            // 
            this.dtpStartTime.Location = new System.Drawing.Point(118, 327);
            this.dtpStartTime.Name = "dtpStartTime";
            this.dtpStartTime.Size = new System.Drawing.Size(200, 22);
            this.dtpStartTime.TabIndex = 3;
            // 
            // rtbDescription
            // 
            this.rtbDescription.Location = new System.Drawing.Point(42, 203);
            this.rtbDescription.Name = "rtbDescription";
            this.rtbDescription.Size = new System.Drawing.Size(259, 96);
            this.rtbDescription.TabIndex = 2;
            this.rtbDescription.Text = "";
            // 
            // tbLocation
            // 
            this.tbLocation.Location = new System.Drawing.Point(42, 137);
            this.tbLocation.Name = "tbLocation";
            this.tbLocation.Size = new System.Drawing.Size(259, 22);
            this.tbLocation.TabIndex = 1;
            // 
            // lbDescription
            // 
            this.lbDescription.AutoSize = true;
            this.lbDescription.Location = new System.Drawing.Point(39, 175);
            this.lbDescription.Name = "lbDescription";
            this.lbDescription.Size = new System.Drawing.Size(78, 16);
            this.lbDescription.TabIndex = 27;
            this.lbDescription.Text = "Description:";
            // 
            // tbName
            // 
            this.tbName.Location = new System.Drawing.Point(42, 68);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(259, 22);
            this.tbName.TabIndex = 0;
            // 
            // lbEndTime
            // 
            this.lbEndTime.AutoSize = true;
            this.lbEndTime.Location = new System.Drawing.Point(39, 368);
            this.lbEndTime.Name = "lbEndTime";
            this.lbEndTime.Size = new System.Drawing.Size(59, 16);
            this.lbEndTime.TabIndex = 28;
            this.lbEndTime.Text = "End time";
            // 
            // lbLocation
            // 
            this.lbLocation.AutoSize = true;
            this.lbLocation.Location = new System.Drawing.Point(39, 108);
            this.lbLocation.Name = "lbLocation";
            this.lbLocation.Size = new System.Drawing.Size(61, 16);
            this.lbLocation.TabIndex = 29;
            this.lbLocation.Text = "Location:";
            // 
            // lbStartTime
            // 
            this.lbStartTime.AutoSize = true;
            this.lbStartTime.Location = new System.Drawing.Point(39, 327);
            this.lbStartTime.Name = "lbStartTime";
            this.lbStartTime.Size = new System.Drawing.Size(62, 16);
            this.lbStartTime.TabIndex = 30;
            this.lbStartTime.Text = "Start time";
            // 
            // lbName
            // 
            this.lbName.AutoSize = true;
            this.lbName.Location = new System.Drawing.Point(39, 39);
            this.lbName.Name = "lbName";
            this.lbName.Size = new System.Drawing.Size(124, 16);
            this.lbName.TabIndex = 31;
            this.lbName.Text = "Name appointment:";
            // 
            // cbbAddUser
            // 
            this.cbbAddUser.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cbbAddUser.FormattingEnabled = true;
            this.cbbAddUser.Location = new System.Drawing.Point(367, 68);
            this.cbbAddUser.Name = "cbbAddUser";
            this.cbbAddUser.Size = new System.Drawing.Size(144, 24);
            this.cbbAddUser.TabIndex = 5;
            this.cbbAddUser.SelectedIndexChanged += new System.EventHandler(this.CbbAddUser_SelectedIndexChanged);
            this.cbbAddUser.TextUpdate += new System.EventHandler(this.cbbAddUser_TextUpdate);
            // 
            // lbAddUser
            // 
            this.lbAddUser.AutoSize = true;
            this.lbAddUser.Location = new System.Drawing.Point(364, 39);
            this.lbAddUser.Name = "lbAddUser";
            this.lbAddUser.Size = new System.Drawing.Size(64, 16);
            this.lbAddUser.TabIndex = 31;
            this.lbAddUser.Text = "Add user:";
            // 
            // ListAddedUser
            // 
            this.ListAddedUser.FormattingEnabled = true;
            this.ListAddedUser.ItemHeight = 16;
            this.ListAddedUser.Location = new System.Drawing.Point(585, 137);
            this.ListAddedUser.Name = "ListAddedUser";
            this.ListAddedUser.Size = new System.Drawing.Size(186, 244);
            this.ListAddedUser.TabIndex = 7;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::OOAD_CALENDAR.Properties.Resources.YoungPeopleBusinessMeeting_1200x627;
            this.pictureBox1.Location = new System.Drawing.Point(339, 137);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(221, 162);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 34;
            this.pictureBox1.TabStop = false;
            // 
            // cbReminder
            // 
            this.cbReminder.FormattingEnabled = true;
            this.cbReminder.Location = new System.Drawing.Point(424, 345);
            this.cbReminder.Name = "cbReminder";
            this.cbReminder.Size = new System.Drawing.Size(121, 24);
            this.cbReminder.TabIndex = 6;
            // 
            // lbReminder
            // 
            this.lbReminder.AutoSize = true;
            this.lbReminder.Location = new System.Drawing.Point(349, 349);
            this.lbReminder.Name = "lbReminder";
            this.lbReminder.Size = new System.Drawing.Size(69, 16);
            this.lbReminder.TabIndex = 43;
            this.lbReminder.Text = "Reminder:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(585, 107);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 16);
            this.label2.TabIndex = 45;
            this.label2.Text = "Host:";
            // 
            // txtHost
            // 
            this.txtHost.Location = new System.Drawing.Point(629, 105);
            this.txtHost.Name = "txtHost";
            this.txtHost.ReadOnly = true;
            this.txtHost.Size = new System.Drawing.Size(142, 22);
            this.txtHost.TabIndex = 46;
            // 
            // GroupmeetingForm
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtHost);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbReminder);
            this.Controls.Add(this.lbReminder);
            this.Controls.Add(this.ListAddedUser);
            this.Controls.Add(this.cbbAddUser);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btDelete);
            this.Controls.Add(this.dtpEndTime);
            this.Controls.Add(this.dtpStartTime);
            this.Controls.Add(this.rtbDescription);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.tbLocation);
            this.Controls.Add(this.lbDescription);
            this.Controls.Add(this.tbName);
            this.Controls.Add(this.lbEndTime);
            this.Controls.Add(this.lbLocation);
            this.Controls.Add(this.lbStartTime);
            this.Controls.Add(this.lbAddUser);
            this.Controls.Add(this.lbName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "GroupmeetingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GroupmeetingForm";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btDelete;
        private System.Windows.Forms.DateTimePicker dtpEndTime;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private System.Windows.Forms.RichTextBox rtbDescription;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox tbLocation;
        private System.Windows.Forms.Label lbDescription;
        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.Label lbEndTime;
        private System.Windows.Forms.Label lbLocation;
        private System.Windows.Forms.Label lbStartTime;
        private System.Windows.Forms.Label lbName;
        private System.Windows.Forms.ComboBox cbbAddUser;
        private System.Windows.Forms.Label lbAddUser;
        private System.Windows.Forms.ListBox ListAddedUser;
        private System.Windows.Forms.ComboBox cbReminder;
        private System.Windows.Forms.Label lbReminder;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtHost;
    }
}