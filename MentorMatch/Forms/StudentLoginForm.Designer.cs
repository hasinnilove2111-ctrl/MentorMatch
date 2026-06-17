namespace MentorMatch.Forms
{
    partial class StudentLoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentLoginForm));
            btnLogin = new Button();
            label6 = new Label();
            txtStudentID = new TextBox();
            picUser = new PictureBox();
            panelAdminID = new Panel();
            txtPassword = new TextBox();
            backbutton = new Button();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            panel2 = new Panel();
            label8 = new Label();
            label7 = new Label();
            pictureBox2 = new PictureBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            lblTitle = new Label();
            label2 = new Label();
            panelLeft = new Panel();
            picLogo = new PictureBox();
            panel1 = new Panel();
            label14 = new Label();
            ((System.ComponentModel.ISupportInitialize)picUser).BeginInit();
            panelAdminID.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(255, 128, 0);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Location = new Point(142, 530);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(168, 32);
            btnLogin.TabIndex = 20;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(255, 128, 0);
            label6.Location = new Point(785, 44);
            label6.Margin = new Padding(0);
            label6.Name = "label6";
            label6.Size = new Size(167, 62);
            label6.TabIndex = 12;
            label6.Text = "Match";
            // 
            // txtStudentID
            // 
            txtStudentID.BorderStyle = BorderStyle.None;
            txtStudentID.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentID.ForeColor = Color.Gray;
            txtStudentID.Location = new Point(13, 17);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.PlaceholderText = "👤 Enter Student ID";
            txtStudentID.Size = new Size(219, 24);
            txtStudentID.TabIndex = 13;
            // 
            // picUser
            // 
            picUser.Image = (Image)resources.GetObject("picUser.Image");
            picUser.Location = new Point(359, 169);
            picUser.Name = "picUser";
            picUser.Size = new Size(82, 65);
            picUser.TabIndex = 0;
            picUser.TabStop = false;
            // 
            // panelAdminID
            // 
            panelAdminID.Controls.Add(txtStudentID);
            panelAdminID.Location = new Point(106, 341);
            panelAdminID.Name = "panelAdminID";
            panelAdminID.Size = new Size(257, 53);
            panelAdminID.TabIndex = 14;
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
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // backbutton
            // 
            backbutton.BackColor = Color.FromArgb(255, 250, 246);
            backbutton.FlatStyle = FlatStyle.Flat;
            backbutton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            backbutton.Location = new Point(303, 593);
            backbutton.Name = "backbutton";
            backbutton.Size = new Size(198, 32);
            backbutton.TabIndex = 22;
            backbutton.Text = "← Back to Main Menu";
            backbutton.UseVisualStyleBackColor = false;
            backbutton.Click += backbutton_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.Gray;
            label13.Location = new Point(280, 565);
            label13.Name = "label13";
            label13.Size = new Size(253, 25);
            label13.TabIndex = 21;
            label13.Text = "----------------or----------------";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.FromArgb(0, 0, 64);
            label12.Location = new Point(106, 417);
            label12.Name = "label12";
            label12.Size = new Size(92, 25);
            label12.TabIndex = 19;
            label12.Text = "Password";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(0, 0, 64);
            label11.Location = new Point(106, 313);
            label11.Name = "label11";
            label11.Size = new Size(103, 25);
            label11.TabIndex = 18;
            label11.Text = "Student ID";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Gray;
            label10.Location = new Point(263, 270);
            label10.Name = "label10";
            label10.Size = new Size(258, 25);
            label10.TabIndex = 17;
            label10.Text = "Please enter your credentials";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(0, 0, 64);
            label9.Location = new Point(322, 237);
            label9.Name = "label9";
            label9.Size = new Size(165, 31);
            label9.TabIndex = 16;
            label9.Text = "Student Login";
            // 
            // panel2
            // 
            panel2.Controls.Add(txtPassword);
            panel2.Location = new Point(106, 454);
            panel2.Name = "panel2";
            panel2.Size = new Size(257, 53);
            panel2.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(0, 0, 64);
            label8.Location = new Point(284, 114);
            label8.Name = "label8";
            label8.Size = new Size(217, 25);
            label8.TabIndex = 11;
            label8.Text = "Please login to continue";
            // 
            // label7
            // 
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(0, 0, 64);
            label7.Location = new Point(53, 44);
            label7.Margin = new Padding(0);
            label7.Name = "label7";
            label7.Size = new Size(468, 62);
            label7.TabIndex = 10;
            label7.Text = "Welcome to Mentor";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(82, 362);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(256, 242);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(20, 286);
            label5.Name = "label5";
            label5.Size = new Size(167, 25);
            label5.TabIndex = 9;
            label5.Text = "Growing together.";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(20, 244);
            label4.Name = "label4";
            label4.Size = new Size(180, 25);
            label4.TabIndex = 8;
            label4.Text = "Sharing knowledge.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(20, 204);
            label3.Name = "label3";
            label3.Size = new Size(196, 25);
            label3.TabIndex = 7;
            label3.Text = "Building connections.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(198, 78);
            label1.Name = "label1";
            label1.Size = new Size(166, 62);
            label1.TabIndex = 5;
            label1.Text = "Match";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(25, 78);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "Mentor";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(25, 152);
            label2.Name = "label2";
            label2.Size = new Size(339, 25);
            label2.TabIndex = 6;
            label2.Text = "Junior-Senior Academic Buddy System";
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(0, 0, 64);
            panelLeft.Controls.Add(pictureBox2);
            panelLeft.Controls.Add(label5);
            panelLeft.Controls.Add(label4);
            panelLeft.Controls.Add(label3);
            panelLeft.Controls.Add(label1);
            panelLeft.Controls.Add(lblTitle);
            panelLeft.Controls.Add(label2);
            panelLeft.Controls.Add(picLogo);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(423, 653);
            panelLeft.TabIndex = 2;
            // 
            // picLogo
            // 
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(169, 21);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(73, 54);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label14);
            panel1.Controls.Add(backbutton);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(btnLogin);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(picUser);
            panel1.Controls.Add(panelAdminID);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(422, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(760, 653);
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.Transparent;
            label14.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.FromArgb(255, 128, 0);
            label14.Location = new Point(505, 44);
            label14.Name = "label14";
            label14.Size = new Size(166, 62);
            label14.TabIndex = 23;
            label14.Text = "Match";
            // 
            // StudentLoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(1182, 653);
            Controls.Add(panelLeft);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "StudentLoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudentLoginForm";
            ((System.ComponentModel.ISupportInitialize)picUser).EndInit();
            panelAdminID.ResumeLayout(false);
            panelAdminID.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLogin;
        private Label label6;
        private TextBox txtStudentID;
        private PictureBox picUser;
        private Panel panelAdminID;
        private TextBox txtPassword;
        private Button backbutton;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Panel panel2;
        private Label label8;
        private Label label7;
        private PictureBox pictureBox2;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label1;
        private Label lblTitle;
        private Label label2;
        private Panel panelLeft;
        private PictureBox picLogo;
        private Panel panel1;
        private Label label14;
    }
}