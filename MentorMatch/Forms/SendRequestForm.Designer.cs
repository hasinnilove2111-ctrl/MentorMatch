namespace MentorMatch.Forms
{
    partial class SendRequestForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SendRequestForm));
            cmbMentors = new ComboBox();
            lblTitle = new Label();
            label1 = new Label();
            label2 = new Label();
            txtMessage = new RichTextBox();
            btnSend = new Button();
            label3 = new Label();
            txtSubject = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            pictureBox2 = new PictureBox();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // cmbMentors
            // 
            cmbMentors.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMentors.FormattingEnabled = true;
            cmbMentors.Location = new Point(10, 267);
            cmbMentors.Name = "cmbMentors";
            cmbMentors.Size = new Size(250, 28);
            cmbMentors.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(-7, 155);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(430, 46);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Send Mentorship Request";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(2, 221);
            label1.Name = "label1";
            label1.Size = new Size(164, 31);
            label1.TabIndex = 2;
            label1.Text = "Select Mentor";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 0, 64);
            label2.Location = new Point(2, 307);
            label2.Name = "label2";
            label2.Size = new Size(106, 31);
            label2.TabIndex = 3;
            label2.Text = "Message";
            // 
            // txtMessage
            // 
            txtMessage.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMessage.Location = new Point(10, 341);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(400, 100);
            txtMessage.TabIndex = 4;
            txtMessage.Text = "";
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(255, 128, 0);
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSend.ForeColor = Color.FromArgb(255, 250, 246);
            btnSend.Location = new Point(188, 458);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(299, 35);
            btnSend.TabIndex = 5;
            btnSend.Text = "Send Request";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 0, 64);
            label3.Location = new Point(417, 221);
            label3.Name = "label3";
            label3.Size = new Size(94, 31);
            label3.TabIndex = 6;
            label3.Text = "Subject";
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(417, 265);
            txtSubject.Name = "txtSubject";
            txtSubject.PlaceholderText = "Enter the subject";
            txtSubject.Size = new Size(216, 27);
            txtSubject.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(268, 91);
            label4.Name = "label4";
            label4.Size = new Size(339, 25);
            label4.TabIndex = 24;
            label4.Text = "Junior-Senior Academic Buddy System";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(255, 128, 0);
            label5.Location = new Point(444, 29);
            label5.Name = "label5";
            label5.Size = new Size(166, 62);
            label5.TabIndex = 23;
            label5.Text = "Match";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(0, 0, 64);
            label6.Location = new Point(268, 29);
            label6.Name = "label6";
            label6.Size = new Size(191, 62);
            label6.TabIndex = 22;
            label6.Text = "Mentor";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(648, 43);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(307, 183);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 25;
            pictureBox2.TabStop = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(255, 250, 246);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(372, 509);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(198, 32);
            btnBack.TabIndex = 49;
            btnBack.Text = "← Go to previous page";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // SendRequestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(982, 553);
            Controls.Add(btnBack);
            Controls.Add(pictureBox2);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(txtSubject);
            Controls.Add(label3);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Controls.Add(cmbMentors);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "SendRequestForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SendRequestForm";
            Load += SendRequestForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbMentors;
        private Label lblTitle;
        private Label label1;
        private Label label2;
        private RichTextBox txtMessage;
        private Button btnSend;
        private Label label3;
        private TextBox txtSubject;
        private Label label4;
        private Label label5;
        private Label label6;
        private PictureBox pictureBox2;
        private Button btnBack;
    }
}