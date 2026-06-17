namespace MentorMatch.Forms
{
    partial class EditMentorProfileForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditMentorProfileForm));
            pictureBox2 = new PictureBox();
            label6 = new Label();
            label7 = new Label();
            btnregister = new Button();
            backbutton = new Button();
            txtName = new TextBox();
            label5 = new Label();
            panel5 = new Panel();
            txtConfirmPassword = new TextBox();
            txtDepartment = new TextBox();
            lblTitle = new Label();
            label12 = new Label();
            txtSubjects = new TextBox();
            panel4 = new Panel();
            txtNewPassword = new TextBox();
            panel3 = new Panel();
            label10 = new Label();
            label3 = new Label();
            panel2 = new Panel();
            label4 = new Label();
            label11 = new Label();
            panelAdminID = new Panel();
            label1 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            txtAvailability = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panelAdminID.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(662, 19);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(307, 183);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 74;
            pictureBox2.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Navy;
            label6.Location = new Point(294, 81);
            label6.Name = "label6";
            label6.Size = new Size(339, 25);
            label6.TabIndex = 73;
            label6.Text = "Junior-Senior Academic Buddy System";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(255, 128, 0);
            label7.Location = new Point(470, 19);
            label7.Name = "label7";
            label7.Size = new Size(166, 62);
            label7.TabIndex = 72;
            label7.Text = "Match";
            // 
            // btnregister
            // 
            btnregister.BackColor = Color.FromArgb(255, 128, 0);
            btnregister.FlatStyle = FlatStyle.Flat;
            btnregister.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnregister.ForeColor = Color.White;
            btnregister.Location = new Point(18, 445);
            btnregister.Name = "btnregister";
            btnregister.Size = new Size(901, 32);
            btnregister.TabIndex = 70;
            btnregister.Text = "Save New Info";
            btnregister.UseVisualStyleBackColor = false;
            btnregister.Click += btnregister_Click;
            // 
            // backbutton
            // 
            backbutton.BackColor = Color.FromArgb(255, 250, 246);
            backbutton.FlatStyle = FlatStyle.Flat;
            backbutton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            backbutton.Location = new Point(330, 501);
            backbutton.Name = "backbutton";
            backbutton.Size = new Size(282, 32);
            backbutton.TabIndex = 69;
            backbutton.Text = "← Go to previous page";
            backbutton.UseVisualStyleBackColor = false;
            backbutton.Click += backbutton_Click;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.None;
            txtName.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.ForeColor = Color.Gray;
            txtName.Location = new Point(13, 17);
            txtName.Name = "txtName";
            txtName.PlaceholderText = " Enter full name";
            txtName.Size = new Size(219, 24);
            txtName.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(0, 0, 64);
            label5.Location = new Point(662, 348);
            label5.Name = "label5";
            label5.Size = new Size(208, 25);
            label5.TabIndex = 68;
            label5.Text = "Confirm New Password";
            // 
            // panel5
            // 
            panel5.Controls.Add(txtConfirmPassword);
            panel5.Location = new Point(662, 376);
            panel5.Name = "panel5";
            panel5.Size = new Size(257, 53);
            panel5.TabIndex = 67;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderStyle = BorderStyle.None;
            txtConfirmPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPassword.ForeColor = Color.Gray;
            txtConfirmPassword.Location = new Point(13, 12);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PlaceholderText = "🔒 Confirm password";
            txtConfirmPassword.Size = new Size(219, 24);
            txtConfirmPassword.TabIndex = 13;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // txtDepartment
            // 
            txtDepartment.BorderStyle = BorderStyle.None;
            txtDepartment.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDepartment.ForeColor = Color.Gray;
            txtDepartment.Location = new Point(13, 17);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.PlaceholderText = " Enter department";
            txtDepartment.Size = new Size(219, 24);
            txtDepartment.TabIndex = 13;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(294, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 71;
            lblTitle.Text = "Mentor";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.FromArgb(0, 0, 64);
            label12.Location = new Point(341, 348);
            label12.Name = "label12";
            label12.Size = new Size(135, 25);
            label12.TabIndex = 66;
            label12.Text = "New Password";
            // 
            // txtSubjects
            // 
            txtSubjects.BorderStyle = BorderStyle.None;
            txtSubjects.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSubjects.ForeColor = Color.Gray;
            txtSubjects.Location = new Point(13, 17);
            txtSubjects.Name = "txtSubjects";
            txtSubjects.PlaceholderText = " Enter subject";
            txtSubjects.Size = new Size(219, 24);
            txtSubjects.TabIndex = 13;
            // 
            // panel4
            // 
            panel4.Controls.Add(txtNewPassword);
            panel4.Location = new Point(341, 376);
            panel4.Name = "panel4";
            panel4.Size = new Size(257, 53);
            panel4.TabIndex = 65;
            // 
            // txtNewPassword
            // 
            txtNewPassword.BorderStyle = BorderStyle.None;
            txtNewPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNewPassword.ForeColor = Color.Gray;
            txtNewPassword.Location = new Point(13, 12);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PlaceholderText = "🔒 Enter password";
            txtNewPassword.Size = new Size(219, 24);
            txtNewPassword.TabIndex = 13;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // panel3
            // 
            panel3.Controls.Add(txtSubjects);
            panel3.Location = new Point(341, 279);
            panel3.Name = "panel3";
            panel3.Size = new Size(257, 53);
            panel3.TabIndex = 63;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Gray;
            label10.Location = new Point(318, 210);
            label10.Name = "label10";
            label10.Size = new Size(232, 25);
            label10.TabIndex = 58;
            label10.Text = "Update your informations";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 0, 64);
            label3.Location = new Point(662, 251);
            label3.Name = "label3";
            label3.Size = new Size(115, 25);
            label3.TabIndex = 62;
            label3.Text = "Department";
            // 
            // panel2
            // 
            panel2.Controls.Add(txtDepartment);
            panel2.Location = new Point(662, 279);
            panel2.Name = "panel2";
            panel2.Size = new Size(257, 53);
            panel2.TabIndex = 61;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 0, 64);
            label4.Location = new Point(341, 251);
            label4.Name = "label4";
            label4.Size = new Size(83, 25);
            label4.TabIndex = 64;
            label4.Text = "Subjects";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(0, 0, 64);
            label11.Location = new Point(19, 251);
            label11.Name = "label11";
            label11.Size = new Size(97, 25);
            label11.TabIndex = 60;
            label11.Text = "Full Name";
            // 
            // panelAdminID
            // 
            panelAdminID.Controls.Add(txtName);
            panelAdminID.Location = new Point(19, 279);
            panelAdminID.Name = "panelAdminID";
            panelAdminID.Size = new Size(257, 53);
            panelAdminID.TabIndex = 59;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(307, 160);
            label1.Name = "label1";
            label1.Size = new Size(305, 50);
            label1.TabIndex = 57;
            label1.Text = "Edit Your Profile";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 0, 64);
            label2.Location = new Point(19, 348);
            label2.Name = "label2";
            label2.Size = new Size(108, 25);
            label2.TabIndex = 76;
            label2.Text = "Availability";
            // 
            // panel1
            // 
            panel1.Controls.Add(txtAvailability);
            panel1.Location = new Point(19, 376);
            panel1.Name = "panel1";
            panel1.Size = new Size(257, 53);
            panel1.TabIndex = 75;
            // 
            // txtAvailability
            // 
            txtAvailability.BorderStyle = BorderStyle.None;
            txtAvailability.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAvailability.ForeColor = Color.Gray;
            txtAvailability.Location = new Point(13, 17);
            txtAvailability.Name = "txtAvailability";
            txtAvailability.PlaceholderText = " Enter your available time";
            txtAvailability.Size = new Size(219, 24);
            txtAvailability.TabIndex = 13;
            // 
            // EditMentorProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(982, 553);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(pictureBox2);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(btnregister);
            Controls.Add(backbutton);
            Controls.Add(label5);
            Controls.Add(panel5);
            Controls.Add(lblTitle);
            Controls.Add(label12);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(label10);
            Controls.Add(label3);
            Controls.Add(panel2);
            Controls.Add(label4);
            Controls.Add(label11);
            Controls.Add(panelAdminID);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "EditMentorProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Edit Mentor Profile";
            Load += EditMentorProfileForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panelAdminID.ResumeLayout(false);
            panelAdminID.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox2;
        private Label label6;
        private Label label7;
        private Button btnregister;
        private Button backbutton;
        private TextBox txtName;
        private Label label5;
        private Panel panel5;
        private TextBox txtConfirmPassword;
        private TextBox txtDepartment;
        private Label lblTitle;
        private Label label12;
        private TextBox txtSubjects;
        private Panel panel4;
        private TextBox txtNewPassword;
        private Panel panel3;
        private Label label10;
        private Label label3;
        private Panel panel2;
        private Label label4;
        private Label label11;
        private Panel panelAdminID;
        private Label label1;
        private Label label2;
        private Panel panel1;
        private TextBox txtAvailability;
    }
}