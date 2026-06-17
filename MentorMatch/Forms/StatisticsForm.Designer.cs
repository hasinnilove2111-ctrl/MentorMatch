namespace MentorMatch.Forms
{
    partial class StatisticsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StatisticsForm));
            label1 = new Label();
            btnBack = new Button();
            lblStudents = new Label();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            lblTitle = new Label();
            lblMentors = new Label();
            lblRequests = new Label();
            lblSessions = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(12, 153);
            label1.Name = "label1";
            label1.Size = new Size(161, 46);
            label1.TabIndex = 72;
            label1.Text = "Statistics";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(255, 250, 246);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(368, 499);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(198, 32);
            btnBack.TabIndex = 70;
            btnBack.Text = "← Go to previous page";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblStudents
            // 
            lblStudents.AutoSize = true;
            lblStudents.BackColor = Color.WhiteSmoke;
            lblStudents.BorderStyle = BorderStyle.FixedSingle;
            lblStudents.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudents.ForeColor = Color.FromArgb(0, 0, 64);
            lblStudents.Location = new Point(26, 239);
            lblStudents.Name = "lblStudents";
            lblStudents.Size = new Size(181, 33);
            lblStudents.TabIndex = 69;
            lblStudents.Text = "Total Students :";
            lblStudents.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(663, 42);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(307, 183);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 68;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(271, 85);
            label2.Name = "label2";
            label2.Size = new Size(339, 25);
            label2.TabIndex = 67;
            label2.Text = "Junior-Senior Academic Buddy System";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(255, 128, 0);
            label3.Location = new Point(447, 23);
            label3.Name = "label3";
            label3.Size = new Size(166, 62);
            label3.TabIndex = 66;
            label3.Text = "Match";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(271, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 65;
            lblTitle.Text = "Mentor";
            // 
            // lblMentors
            // 
            lblMentors.AutoSize = true;
            lblMentors.BackColor = Color.WhiteSmoke;
            lblMentors.BorderStyle = BorderStyle.FixedSingle;
            lblMentors.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMentors.ForeColor = Color.FromArgb(0, 0, 64);
            lblMentors.Location = new Point(26, 295);
            lblMentors.Name = "lblMentors";
            lblMentors.Size = new Size(177, 33);
            lblMentors.TabIndex = 73;
            lblMentors.Text = "Total Mentors :";
            lblMentors.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRequests
            // 
            lblRequests.AutoSize = true;
            lblRequests.BackColor = Color.WhiteSmoke;
            lblRequests.BorderStyle = BorderStyle.FixedSingle;
            lblRequests.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRequests.ForeColor = Color.FromArgb(0, 0, 64);
            lblRequests.Location = new Point(26, 353);
            lblRequests.Name = "lblRequests";
            lblRequests.Size = new Size(182, 33);
            lblRequests.TabIndex = 74;
            lblRequests.Text = "Total Requests :";
            lblRequests.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSessions
            // 
            lblSessions.AutoSize = true;
            lblSessions.BackColor = Color.WhiteSmoke;
            lblSessions.BorderStyle = BorderStyle.FixedSingle;
            lblSessions.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSessions.ForeColor = Color.FromArgb(0, 0, 64);
            lblSessions.Location = new Point(26, 407);
            lblSessions.Name = "lblSessions";
            lblSessions.Size = new Size(177, 33);
            lblSessions.TabIndex = 75;
            lblSessions.Text = "Total Sessions :";
            lblSessions.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // StatisticsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(982, 553);
            Controls.Add(lblSessions);
            Controls.Add(lblRequests);
            Controls.Add(lblMentors);
            Controls.Add(label1);
            Controls.Add(btnBack);
            Controls.Add(lblStudents);
            Controls.Add(pictureBox2);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "StatisticsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Statistics";
            Load += StatisticsForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnBack;
        private Label lblStudents;
        private PictureBox pictureBox2;
        private Label label2;
        private Label label3;
        private Label lblTitle;
        private Label lblMentors;
        private Label lblRequests;
        private Label lblSessions;
    }
}