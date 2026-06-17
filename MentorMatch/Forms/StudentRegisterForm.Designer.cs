namespace MentorMatch.Forms
{
    partial class StudentRegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentRegisterForm));
            label1 = new Label();
            label10 = new Label();
            label11 = new Label();
            panelAdminID = new Panel();
            txtName = new TextBox();
            label2 = new Label();
            panel1 = new Panel();
            txtStudentID = new TextBox();
            label3 = new Label();
            panel2 = new Panel();
            txtDepartment = new TextBox();
            label4 = new Label();
            panel3 = new Panel();
            txtSemester = new TextBox();
            label12 = new Label();
            panel4 = new Panel();
            txtPassword = new TextBox();
            label5 = new Label();
            panel5 = new Panel();
            txtConfirmPassword = new TextBox();
            backbutton = new Button();
            btnregister = new Button();
            label6 = new Label();
            label7 = new Label();
            lblTitle = new Label();
            pictureBox2 = new PictureBox();
            panelAdminID.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(293, 168);
            label1.Name = "label1";
            label1.Size = new Size(379, 50);
            label1.TabIndex = 0;
            label1.Text = "Student Registration";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Gray;
            label10.Location = new Point(345, 218);
            label10.Name = "label10";
            label10.Size = new Size(270, 25);
            label10.TabIndex = 18;
            label10.Text = "Create a new student account ";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(0, 0, 64);
            label11.Location = new Point(31, 259);
            label11.Name = "label11";
            label11.Size = new Size(97, 25);
            label11.TabIndex = 20;
            label11.Text = "Full Name";
            label11.Click += label11_Click;
            // 
            // panelAdminID
            // 
            panelAdminID.Controls.Add(txtName);
            panelAdminID.Location = new Point(31, 287);
            panelAdminID.Name = "panelAdminID";
            panelAdminID.Size = new Size(257, 53);
            panelAdminID.TabIndex = 19;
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 0, 64);
            label2.Location = new Point(353, 259);
            label2.Name = "label2";
            label2.Size = new Size(103, 25);
            label2.TabIndex = 22;
            label2.Text = "Student ID";
            // 
            // panel1
            // 
            panel1.Controls.Add(txtStudentID);
            panel1.Location = new Point(353, 287);
            panel1.Name = "panel1";
            panel1.Size = new Size(257, 53);
            panel1.TabIndex = 21;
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
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 0, 64);
            label3.Location = new Point(30, 356);
            label3.Name = "label3";
            label3.Size = new Size(115, 25);
            label3.TabIndex = 24;
            label3.Text = "Department";
            // 
            // panel2
            // 
            panel2.Controls.Add(txtDepartment);
            panel2.Location = new Point(30, 384);
            panel2.Name = "panel2";
            panel2.Size = new Size(257, 53);
            panel2.TabIndex = 23;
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
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 0, 64);
            label4.Location = new Point(675, 259);
            label4.Name = "label4";
            label4.Size = new Size(90, 25);
            label4.TabIndex = 26;
            label4.Text = "Semester";
            // 
            // panel3
            // 
            panel3.Controls.Add(txtSemester);
            panel3.Location = new Point(675, 287);
            panel3.Name = "panel3";
            panel3.Size = new Size(257, 53);
            panel3.TabIndex = 25;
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
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.FromArgb(0, 0, 64);
            label12.Location = new Point(353, 347);
            label12.Name = "label12";
            label12.Size = new Size(92, 25);
            label12.TabIndex = 28;
            label12.Text = "Password";
            // 
            // panel4
            // 
            panel4.Controls.Add(txtPassword);
            panel4.Location = new Point(353, 384);
            panel4.Name = "panel4";
            panel4.Size = new Size(257, 53);
            panel4.TabIndex = 27;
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
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(0, 0, 64);
            label5.Location = new Point(674, 347);
            label5.Name = "label5";
            label5.Size = new Size(165, 25);
            label5.TabIndex = 30;
            label5.Text = "Confirm Password";
            // 
            // panel5
            // 
            panel5.Controls.Add(txtConfirmPassword);
            panel5.Location = new Point(674, 384);
            panel5.Name = "panel5";
            panel5.Size = new Size(257, 53);
            panel5.TabIndex = 29;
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
            // backbutton
            // 
            backbutton.BackColor = Color.FromArgb(255, 250, 246);
            backbutton.FlatStyle = FlatStyle.Flat;
            backbutton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            backbutton.Location = new Point(342, 509);
            backbutton.Name = "backbutton";
            backbutton.Size = new Size(282, 32);
            backbutton.TabIndex = 31;
            backbutton.Text = "← Back to Main Menu";
            backbutton.UseVisualStyleBackColor = false;
            backbutton.Click += backbutton_Click;
            // 
            // btnregister
            // 
            btnregister.BackColor = Color.FromArgb(255, 128, 0);
            btnregister.FlatStyle = FlatStyle.Flat;
            btnregister.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnregister.ForeColor = Color.White;
            btnregister.Location = new Point(30, 453);
            btnregister.Name = "btnregister";
            btnregister.Size = new Size(901, 32);
            btnregister.TabIndex = 32;
            btnregister.Text = "Register";
            btnregister.UseVisualStyleBackColor = false;
            btnregister.Click += btnregister_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Navy;
            label6.Location = new Point(306, 89);
            label6.Name = "label6";
            label6.Size = new Size(339, 25);
            label6.TabIndex = 35;
            label6.Text = "Junior-Senior Academic Buddy System";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(255, 128, 0);
            label7.Location = new Point(482, 27);
            label7.Name = "label7";
            label7.Size = new Size(166, 62);
            label7.TabIndex = 34;
            label7.Text = "Match";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(306, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 33;
            lblTitle.Text = "Mentor";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(674, 27);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(307, 183);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 36;
            pictureBox2.TabStop = false;
            // 
            // StudentRegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(982, 553);
            Controls.Add(pictureBox2);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(lblTitle);
            Controls.Add(btnregister);
            Controls.Add(backbutton);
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
            Controls.Add(label11);
            Controls.Add(panelAdminID);
            Controls.Add(label10);
            Controls.Add(label1);
            Name = "StudentRegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudentRegisterForm";
            Load += StudentRegisterForm_Load;
            panelAdminID.ResumeLayout(false);
            panelAdminID.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label10;
        private Label label11;
        private Panel panelAdminID;
        private TextBox txtName;
        private Label label2;
        private Panel panel1;
        private Label label3;
        private Panel panel2;
        private TextBox txtDepartment;
        private Label label4;
        private Panel panel3;
        private TextBox txtSemester;
        private Label label12;
        private Panel panel4;
        private TextBox txtPassword;
        private Label label5;
        private Panel panel5;
        private TextBox txtConfirmPassword;
        private Button backbutton;
        private Button btnregister;
        private TextBox txtStudentID;
        private Label label6;
        private Label label7;
        private Label lblTitle;
        private PictureBox pictureBox2;
    }
}