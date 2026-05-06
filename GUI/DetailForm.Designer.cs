namespace OOAD_CALENDAR.GUI
{
    partial class DetailForm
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
            this.ListAddedUser = new System.Windows.Forms.ListBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cbReminder = new System.Windows.Forms.ComboBox();
            this.lbReminder = new System.Windows.Forms.Label();
            this.btDelete = new System.Windows.Forms.Button();
            this.btEdit = new System.Windows.Forms.Button();
            this.txtHost = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(599, 380);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(98, 26);
            this.btnOK.TabIndex = 8;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // dtpEndTime
            // 
            this.dtpEndTime.Enabled = false;
            this.dtpEndTime.Location = new System.Drawing.Point(117, 380);
            this.dtpEndTime.Name = "dtpEndTime";
            this.dtpEndTime.Size = new System.Drawing.Size(200, 22);
            this.dtpEndTime.TabIndex = 5;
            // 
            // dtpStartTime
            // 
            this.dtpStartTime.Enabled = false;
            this.dtpStartTime.Location = new System.Drawing.Point(117, 339);
            this.dtpStartTime.Name = "dtpStartTime";
            this.dtpStartTime.Size = new System.Drawing.Size(200, 22);
            this.dtpStartTime.TabIndex = 4;
            // 
            // rtbDescription
            // 
            this.rtbDescription.Enabled = false;
            this.rtbDescription.Location = new System.Drawing.Point(41, 215);
            this.rtbDescription.Name = "rtbDescription";
            this.rtbDescription.Size = new System.Drawing.Size(259, 76);
            this.rtbDescription.TabIndex = 2;
            this.rtbDescription.Text = "";
            // 
            // tbLocation
            // 
            this.tbLocation.Enabled = false;
            this.tbLocation.Location = new System.Drawing.Point(41, 149);
            this.tbLocation.Name = "tbLocation";
            this.tbLocation.Size = new System.Drawing.Size(259, 22);
            this.tbLocation.TabIndex = 1;
            // 
            // lbDescription
            // 
            this.lbDescription.AutoSize = true;
            this.lbDescription.Location = new System.Drawing.Point(38, 187);
            this.lbDescription.Name = "lbDescription";
            this.lbDescription.Size = new System.Drawing.Size(78, 16);
            this.lbDescription.TabIndex = 27;
            this.lbDescription.Text = "Description:";
            // 
            // tbName
            // 
            this.tbName.Enabled = false;
            this.tbName.Location = new System.Drawing.Point(41, 80);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(259, 22);
            this.tbName.TabIndex = 0;
            // 
            // lbEndTime
            // 
            this.lbEndTime.AutoSize = true;
            this.lbEndTime.Location = new System.Drawing.Point(38, 380);
            this.lbEndTime.Name = "lbEndTime";
            this.lbEndTime.Size = new System.Drawing.Size(59, 16);
            this.lbEndTime.TabIndex = 28;
            this.lbEndTime.Text = "End time";
            // 
            // lbLocation
            // 
            this.lbLocation.AutoSize = true;
            this.lbLocation.Location = new System.Drawing.Point(38, 120);
            this.lbLocation.Name = "lbLocation";
            this.lbLocation.Size = new System.Drawing.Size(61, 16);
            this.lbLocation.TabIndex = 29;
            this.lbLocation.Text = "Location:";
            // 
            // lbStartTime
            // 
            this.lbStartTime.AutoSize = true;
            this.lbStartTime.Location = new System.Drawing.Point(38, 339);
            this.lbStartTime.Name = "lbStartTime";
            this.lbStartTime.Size = new System.Drawing.Size(62, 16);
            this.lbStartTime.TabIndex = 30;
            this.lbStartTime.Text = "Start time";
            // 
            // lbName
            // 
            this.lbName.AutoSize = true;
            this.lbName.Location = new System.Drawing.Point(38, 51);
            this.lbName.Name = "lbName";
            this.lbName.Size = new System.Drawing.Size(124, 16);
            this.lbName.TabIndex = 31;
            this.lbName.Text = "Name appointment:";
            // 
            // ListAddedUser
            // 
            this.ListAddedUser.Enabled = false;
            this.ListAddedUser.FormattingEnabled = true;
            this.ListAddedUser.ItemHeight = 16;
            this.ListAddedUser.Location = new System.Drawing.Point(339, 94);
            this.ListAddedUser.Name = "ListAddedUser";
            this.ListAddedUser.Size = new System.Drawing.Size(144, 308);
            this.ListAddedUser.TabIndex = 43;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::OOAD_CALENDAR.Properties.Resources.a1;
            this.pictureBox1.Location = new System.Drawing.Point(535, 107);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(223, 204);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 34;
            this.pictureBox1.TabStop = false;
            // 
            // cbReminder
            // 
            this.cbReminder.FormattingEnabled = true;
            this.cbReminder.Location = new System.Drawing.Point(113, 301);
            this.cbReminder.Name = "cbReminder";
            this.cbReminder.Size = new System.Drawing.Size(121, 24);
            this.cbReminder.TabIndex = 3;
            // 
            // lbReminder
            // 
            this.lbReminder.AutoSize = true;
            this.lbReminder.Location = new System.Drawing.Point(38, 305);
            this.lbReminder.Name = "lbReminder";
            this.lbReminder.Size = new System.Drawing.Size(69, 16);
            this.lbReminder.TabIndex = 45;
            this.lbReminder.Text = "Reminder:";
            // 
            // btDelete
            // 
            this.btDelete.Location = new System.Drawing.Point(535, 338);
            this.btDelete.Name = "btDelete";
            this.btDelete.Size = new System.Drawing.Size(75, 23);
            this.btDelete.TabIndex = 6;
            this.btDelete.Text = "Delete";
            this.btDelete.UseVisualStyleBackColor = true;
            this.btDelete.Click += new System.EventHandler(this.btDelete_Click);
            // 
            // btEdit
            // 
            this.btEdit.Location = new System.Drawing.Point(683, 338);
            this.btEdit.Name = "btEdit";
            this.btEdit.Size = new System.Drawing.Size(75, 23);
            this.btEdit.TabIndex = 7;
            this.btEdit.Text = "Edit";
            this.btEdit.UseVisualStyleBackColor = true;
            this.btEdit.Click += new System.EventHandler(this.btEdit_Click);
            // 
            // txtHost
            // 
            this.txtHost.Location = new System.Drawing.Point(363, 48);
            this.txtHost.Name = "txtHost";
            this.txtHost.ReadOnly = true;
            this.txtHost.Size = new System.Drawing.Size(142, 22);
            this.txtHost.TabIndex = 48;
            this.txtHost.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(319, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 16);
            this.label2.TabIndex = 47;
            this.label2.Text = "Host:";
            this.label2.Visible = false;
            // 
            // DetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtHost);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btEdit);
            this.Controls.Add(this.btDelete);
            this.Controls.Add(this.cbReminder);
            this.Controls.Add(this.lbReminder);
            this.Controls.Add(this.ListAddedUser);
            this.Controls.Add(this.btnOK);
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
            this.Controls.Add(this.lbName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "DetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DetailForm";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnOK;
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
        private System.Windows.Forms.ListBox ListAddedUser;
        private System.Windows.Forms.ComboBox cbReminder;
        private System.Windows.Forms.Label lbReminder;
        private System.Windows.Forms.Button btDelete;
        private System.Windows.Forms.Button btEdit;
        private System.Windows.Forms.TextBox txtHost;
        private System.Windows.Forms.Label label2;
    }
}