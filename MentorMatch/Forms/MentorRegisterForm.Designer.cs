namespace MentorMatch.Forms
{
    partial class MentorRegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MentorRegisterForm));
            btnregister = new Button();
            txtConfirmPassword = new TextBox();
            label5 = new Label();
            panel5 = new Panel();
            txtPassword = new TextBox();
            label12 = new Label();
            panel4 = new Panel();
            txtSemester = new TextBox();
            label4 = new Label();
            panel3 = new Panel();
            txtDepartment = new TextBox();
            label3 = new Label();
            panel2 = new Panel();
            txtStudentID = new TextBox();
            label2 = new Label();
            panel1 = new Panel();
            txtName = new TextBox();
            backbutton = new Button();
            label11 = new Label();
            panelAdminID = new Panel();
            label10 = new Label();
            label1 = new Label();
            label6 = new Label();
            panel6 = new Panel();
            txtSubjects = new TextBox();
            label7 = new Label();
            panel7 = new Panel();
            txtAvailability = new TextBox();
            label8 = new Label();
            label9 = new Label();
            lblTitle = new Label();
            pictureBox2 = new PictureBox();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panelAdminID.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnregister
            // 
            btnregister.BackColor = Color.FromArgb(255, 128, 0);
            btnregister.FlatStyle = FlatStyle.Flat;
            btnregister.Location = new Point(13, 471);
            btnregister.Name = "btnregister";
            btnregister.Size = new Size(940, 32);
            btnregister.TabIndex = 48;
            btnregister.Text = "Register";
            btnregister.UseVisualStyleBackColor = false;
            btnregister.Click += btnregister_Click;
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
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(0, 0, 64);
            label5.Location = new Point(345, 367);
            label5.Name = "label5";
            label5.Size = new Size(165, 25);
            label5.TabIndex = 46;
            label5.Text = "Confirm Password";
            // 
            // panel5
            // 
            panel5.Controls.Add(txtConfirmPassword);
            panel5.Location = new Point(345, 401);
            panel5.Name = "panel5";
            panel5.Size = new Size(257, 53);
            panel5.TabIndex = 45;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.Gray;
            txtPassword.Location = new Point(13, 12);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "🔒 Enter password";
            txtPassword.Size = new Size(219, 24);
            txtPassword.TabIndex = 13;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.FromArgb(0, 0, 64);
            label12.Location = new Point(15, 381);
            label12.Name = "label12";
            label12.Size = new Size(92, 25);
            label12.TabIndex = 44;
            label12.Text = "Password";
            // 
            // panel4
            // 
            panel4.Controls.Add(txtPassword);
            panel4.Location = new Point(15, 401);
            panel4.Name = "panel4";
            panel4.Size = new Size(257, 53);
            panel4.TabIndex = 43;
            // 
            // txtSemester
            // 
            txtSemester.BorderStyle = BorderStyle.None;
            txtSemester.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSemester.ForeColor = Color.Gray;
            txtSemester.Location = new Point(13, 17);
            txtSemester.Name = "txtSemester";
            txtSemester.PlaceholderText = " Enter semester";
            txtSemester.Size = new Size(219, 24);
            txtSemester.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 0, 64);
            label4.Location = new Point(345, 283);
            label4.Name = "label4";
            label4.Size = new Size(90, 25);
            label4.TabIndex = 42;
            label4.Text = "Semester";
            // 
            // panel3
            // 
            panel3.Controls.Add(txtSemester);
            panel3.Location = new Point(345, 311);
            panel3.Name = "panel3";
            panel3.Size = new Size(257, 53);
            panel3.TabIndex = 41;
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
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 0, 64);
            label3.Location = new Point(15, 283);
            label3.Name = "label3";
            label3.Size = new Size(115, 25);
            label3.TabIndex = 40;
            label3.Text = "Department";
            // 
            // panel2
            // 
            panel2.Controls.Add(txtDepartment);
            panel2.Location = new Point(15, 311);
            panel2.Name = "panel2";
            panel2.Size = new Size(257, 53);
            panel2.TabIndex = 39;
            // 
            // txtStudentID
            // 
            txtStudentID.BorderStyle = BorderStyle.None;
            txtStudentID.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentID.ForeColor = Color.Gray;
            txtStudentID.Location = new Point(13, 17);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.PlaceholderText = " Enter student ID";
            txtStudentID.Size = new Size(219, 24);
            txtStudentID.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 0, 64);
            label2.Location = new Point(345, 194);
            label2.Name = "label2";
            label2.Size = new Size(103, 25);
            label2.TabIndex = 38;
            label2.Text = "Student ID";
            // 
            // panel1
            // 
            panel1.Controls.Add(txtStudentID);
            panel1.Location = new Point(345, 222);
            panel1.Name = "panel1";
            panel1.Size = new Size(257, 53);
            panel1.TabIndex = 37;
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
            // backbutton
            // 
            backbutton.BackColor = Color.FromArgb(255, 250, 246);
            backbutton.FlatStyle = FlatStyle.Flat;
            backbutton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            backbutton.Location = new Point(345, 518);
            backbutton.Name = "backbutton";
            backbutton.Size = new Size(282, 32);
            backbutton.TabIndex = 47;
            backbutton.Text = "← Back to Main Menu";
            backbutton.UseVisualStyleBackColor = false;
            backbutton.Click += backbutton_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(0, 0, 64);
            label11.Location = new Point(15, 194);
            label11.Name = "label11";
            label11.Size = new Size(97, 25);
            label11.TabIndex = 36;
            label11.Text = "Full Name";
            // 
            // panelAdminID
            // 
            panelAdminID.Controls.Add(txtName);
            panelAdminID.Location = new Point(15, 222);
            panelAdminID.Name = "panelAdminID";
            panelAdminID.Size = new Size(257, 53);
            panelAdminID.TabIndex = 35;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Gray;
            label10.Location = new Point(345, 158);
            label10.Name = "label10";
            label10.Size = new Size(267, 25);
            label10.TabIndex = 34;
            label10.Text = "Create a new mentor account ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(284, 108);
            label1.Name = "label1";
            label1.Size = new Size(373, 50);
            label1.TabIndex = 33;
            label1.Text = "Mentor Registration";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(0, 0, 64);
            label6.Location = new Point(696, 194);
            label6.Name = "label6";
            label6.Size = new Size(83, 25);
            label6.TabIndex = 50;
            label6.Text = "Subjects";
            // 
            // panel6
            // 
            panel6.Controls.Add(txtSubjects);
            panel6.Location = new Point(696, 222);
            panel6.Name = "panel6";
            panel6.Size = new Size(257, 53);
            panel6.TabIndex = 49;
            // 
            // txtSubjects
            // 
            txtSubjects.BorderStyle = BorderStyle.None;
            txtSubjects.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSubjects.ForeColor = Color.Gray;
            txtSubjects.Location = new Point(13, 17);
            txtSubjects.Name = "txtSubjects";
            txtSubjects.PlaceholderText = " Enter which Subjects !";
            txtSubjects.Size = new Size(219, 24);
            txtSubjects.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(0, 0, 64);
            label7.Location = new Point(696, 283);
            label7.Name = "label7";
            label7.Size = new Size(103, 25);
            label7.TabIndex = 52;
            label7.Text = "Availibility";
            // 
            // panel7
            // 
            panel7.Controls.Add(txtAvailability);
            panel7.Location = new Point(696, 311);
            panel7.Name = "panel7";
            panel7.Size = new Size(257, 53);
            panel7.TabIndex = 51;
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
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Navy;
            label8.Location = new Point(304, 71);
            label8.Name = "label8";
            label8.Size = new Size(339, 25);
            label8.TabIndex = 55;
            label8.Text = "Junior-Senior Academic Buddy System";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(255, 128, 0);
            label9.Location = new Point(480, 9);
            label9.Name = "label9";
            label9.Size = new Size(166, 62);
            label9.TabIndex = 54;
            label9.Text = "Match";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(304, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 53;
            lblTitle.Text = "Mentor";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(663, 8);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(307, 183);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 56;
            pictureBox2.TabStop = false;
            // 
            // MentorRegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(982, 553);
            Controls.Add(pictureBox2);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(lblTitle);
            Controls.Add(label7);
            Controls.Add(panel7);
            Controls.Add(label6);
            Controls.Add(panel6);
            Controls.Add(btnregister);
            Controls.Add(label5);
            Controls.Add(panel5);
            Controls.Add(label12);
            Controls.Add(panel4);
            Controls.Add(label4);
            Controls.Add(panel3);
            Controls.Add(label3);
            Controls.Add(panel2);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(backbutton);
            Controls.Add(label11);
            Controls.Add(panelAdminID);
            Controls.Add(label10);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MentorRegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mentor Registration";
            Load += MentorRegisterForm_Load;
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelAdminID.ResumeLayout(false);
            panelAdminID.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnregister;
        private TextBox txtConfirmPassword;
        private Label label5;
        private Panel panel5;
        private TextBox txtPassword;
        private Label label12;
        private Panel panel4;
        private TextBox txtSemester;
        private Label label4;
        private Panel panel3;
        private TextBox txtDepartment;
        private Label label3;
        private Panel panel2;
        private TextBox txtStudentID;
        private Label label2;
        private Panel panel1;
        private TextBox txtName;
        private Button backbutton;
        private Label label11;
        private Panel panelAdminID;
        private Label label10;
        private Label label1;
        private Label label6;
        private Panel panel6;
        private TextBox txtSubjects;
        private Label label7;
        private Panel panel7;
        private TextBox txtAvailability;
        private Label label8;
        private Label label9;
        private Label lblTitle;
        private PictureBox pictureBox2;
    }
}