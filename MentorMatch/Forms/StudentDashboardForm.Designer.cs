namespace MentorMatch.Forms
{
    partial class StudentDashboardForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentDashboardForm));
            panelLeft = new Panel();
            btnLogout = new Button();
            picLogo = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            lblTitle = new Label();
            label3 = new Label();
            card1 = new Panel();
            label12 = new Label();
            label4 = new Label();
            card4 = new Panel();
            label7 = new Label();
            label8 = new Label();
            card5 = new Panel();
            label11 = new Label();
            label13 = new Label();
            card3 = new Panel();
            label14 = new Label();
            label15 = new Label();
            card6 = new Panel();
            label16 = new Label();
            label17 = new Label();
            card2 = new Panel();
            label5 = new Label();
            label6 = new Label();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            card1.SuspendLayout();
            card4.SuspendLayout();
            card5.SuspendLayout();
            card3.SuspendLayout();
            card6.SuspendLayout();
            card2.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(0, 0, 64);
            panelLeft.Controls.Add(btnLogout);
            panelLeft.Controls.Add(picLogo);
            panelLeft.Controls.Add(label2);
            panelLeft.Controls.Add(label1);
            panelLeft.Controls.Add(lblTitle);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(351, 653);
            panelLeft.TabIndex = 2;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(255, 128, 0);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(123, 439);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(119, 40);
            btnLogout.TabIndex = 21;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // picLogo
            // 
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(152, 26);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(73, 54);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 10;
            picLogo.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(57, 153);
            label2.Name = "label2";
            label2.Size = new Size(285, 54);
            label2.TabIndex = 9;
            label2.Text = "Student Panel";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(190, 69);
            label1.Name = "label1";
            label1.Size = new Size(166, 62);
            label1.TabIndex = 8;
            label1.Text = "Match";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(17, 69);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "Mentor";
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 0, 64);
            label3.Location = new Point(387, 89);
            label3.Margin = new Padding(0);
            label3.Name = "label3";
            label3.Size = new Size(436, 62);
            label3.TabIndex = 15;
            label3.Text = "Student Dashboard";
            label3.Click += label3_Click;
            // 
            // card1
            // 
            card1.BackColor = Color.FromArgb(255, 128, 0);
            card1.BorderStyle = BorderStyle.FixedSingle;
            card1.Controls.Add(label12);
            card1.Controls.Add(label4);
            card1.Location = new Point(377, 203);
            card1.Name = "card1";
            card1.Size = new Size(219, 124);
            card1.TabIndex = 16;
            card1.MouseEnter += card1_MouseEnter;
            card1.MouseLeave += card1_MouseLeave;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(12, 69);
            label12.Name = "label12";
            label12.Size = new Size(187, 23);
            label12.TabIndex = 2;
            label12.Text = "Find academic mentors";
            label12.Click += label12_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(43, 40);
            label4.Name = "label4";
            label4.Size = new Size(124, 20);
            label4.TabIndex = 1;
            label4.Text = "Browse Mentors";
            label4.Click += label4_Click;
            // 
            // card4
            // 
            card4.BackColor = Color.FromArgb(255, 128, 0);
            card4.BorderStyle = BorderStyle.FixedSingle;
            card4.Controls.Add(label7);
            card4.Controls.Add(label8);
            card4.Location = new Point(377, 408);
            card4.Name = "card4";
            card4.Size = new Size(219, 124);
            card4.TabIndex = 17;
            card4.MouseEnter += card4_MouseEnter;
            card4.MouseLeave += card4_MouseLeave;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(12, 69);
            label7.Name = "label7";
            label7.Size = new Size(149, 23);
            label7.TabIndex = 2;
            label7.Text = "View past sessions";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(43, 40);
            label8.Name = "label8";
            label8.Size = new Size(117, 20);
            label8.TabIndex = 1;
            label8.Text = "Session History";
            label8.Click += label8_Click;
            // 
            // card5
            // 
            card5.BackColor = Color.FromArgb(255, 128, 0);
            card5.BorderStyle = BorderStyle.FixedSingle;
            card5.Controls.Add(label11);
            card5.Controls.Add(label13);
            card5.Location = new Point(656, 408);
            card5.Name = "card5";
            card5.Size = new Size(219, 124);
            card5.TabIndex = 19;
            card5.MouseEnter += card5_MouseEnter;
            card5.MouseLeave += card5_MouseLeave;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(12, 69);
            label11.Name = "label11";
            label11.Size = new Size(177, 23);
            label11.TabIndex = 2;
            label11.Text = "Give mentor feedback";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(43, 40);
            label13.Name = "label13";
            label13.Size = new Size(97, 20);
            label13.TabIndex = 1;
            label13.Text = "Rate Mentor";
            label13.Click += label13_Click;
            // 
            // card3
            // 
            card3.BackColor = Color.FromArgb(255, 128, 0);
            card3.BorderStyle = BorderStyle.FixedSingle;
            card3.Controls.Add(label14);
            card3.Controls.Add(label15);
            card3.Location = new Point(932, 203);
            card3.Name = "card3";
            card3.Size = new Size(219, 124);
            card3.TabIndex = 20;
            card3.MouseEnter += card3_MouseEnter;
            card3.MouseLeave += card3_MouseLeave;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(12, 69);
            label14.Name = "label14";
            label14.Size = new Size(161, 23);
            label14.TabIndex = 2;
            label14.Text = "Track request status";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(43, 40);
            label15.Name = "label15";
            label15.Size = new Size(99, 20);
            label15.TabIndex = 1;
            label15.Text = "My Requests";
            label15.Click += label15_Click;
            // 
            // card6
            // 
            card6.BackColor = Color.FromArgb(255, 128, 0);
            card6.BorderStyle = BorderStyle.FixedSingle;
            card6.Controls.Add(label16);
            card6.Controls.Add(label17);
            card6.Location = new Point(932, 408);
            card6.Name = "card6";
            card6.Size = new Size(219, 124);
            card6.TabIndex = 21;
            card6.MouseEnter += card6_MouseEnter;
            card6.MouseLeave += card6_MouseLeave;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.Location = new Point(26, 69);
            label16.Name = "label16";
            label16.Size = new Size(138, 23);
            label16.TabIndex = 2;
            label16.Text = "View your profile";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(52, 40);
            label17.Name = "label17";
            label17.Size = new Size(81, 20);
            label17.TabIndex = 1;
            label17.Text = "My Profile";
            label17.Click += label17_Click;
            // 
            // card2
            // 
            card2.BackColor = Color.FromArgb(255, 128, 0);
            card2.BorderStyle = BorderStyle.FixedSingle;
            card2.Controls.Add(label5);
            card2.Controls.Add(label6);
            card2.Location = new Point(669, 203);
            card2.Name = "card2";
            card2.Size = new Size(219, 124);
            card2.TabIndex = 22;
            card2.Paint += panel1_Paint;
            card2.MouseEnter += card2_MouseEnter;
            card2.MouseLeave += card2_MouseLeave;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 69);
            label5.Name = "label5";
            label5.Size = new Size(172, 23);
            label5.TabIndex = 2;
            label5.Text = "Connect with mentor";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(43, 40);
            label6.Name = "label6";
            label6.Size = new Size(104, 20);
            label6.TabIndex = 1;
            label6.Text = "Send Request";
            label6.Click += label6_Click;
            // 
            // StudentDashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(1182, 653);
            Controls.Add(card2);
            Controls.Add(card6);
            Controls.Add(card3);
            Controls.Add(card5);
            Controls.Add(card4);
            Controls.Add(card1);
            Controls.Add(label3);
            Controls.Add(panelLeft);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "StudentDashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudentDashboardForm";
            Load += StudentDashboardForm_Load;
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            card1.ResumeLayout(false);
            card1.PerformLayout();
            card4.ResumeLayout(false);
            card4.PerformLayout();
            card5.ResumeLayout(false);
            card5.PerformLayout();
            card3.ResumeLayout(false);
            card3.PerformLayout();
            card6.ResumeLayout(false);
            card6.PerformLayout();
            card2.ResumeLayout(false);
            card2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLeft;
        private Button btnLogout;
        private PictureBox picLogo;
        private Label label2;
        private Label label1;
        private Label lblTitle;
        private Label label3;
        private Panel card1;
        private Label label12;
        private Label label4;
        private Panel card4;
        private Label label7;
        private Label label8;
        private Panel card5;
        private Label label11;
        private Label label13;
        private Panel card3;
        private Label label14;
        private Label label15;
        private Panel card6;
        private Label label16;
        private Label label17;
        private Panel card2;
        private Label label5;
        private Label label6;
    }
}