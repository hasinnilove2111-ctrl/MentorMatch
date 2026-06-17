namespace MentorMatch.Forms
{
    partial class LogSessionForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogSessionForm));
            label1 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            cmbStudents = new ComboBox();
            label3 = new Label();
            panel2 = new Panel();
            txtTopic = new TextBox();
            label4 = new Label();
            panel3 = new Panel();
            txtDuration = new TextBox();
            label5 = new Label();
            panel4 = new Panel();
            txtDate = new TextBox();
            btnBack = new Button();
            btnSave = new Button();
            label6 = new Label();
            label7 = new Label();
            lblTitle = new Label();
            pictureBox2 = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(12, 125);
            label1.Name = "label1";
            label1.Size = new Size(226, 50);
            label1.TabIndex = 38;
            label1.Text = "Log Session";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 0, 64);
            label2.Location = new Point(25, 205);
            label2.Name = "label2";
            label2.Size = new Size(162, 25);
            label2.TabIndex = 40;
            label2.Text = "Select your junior";
            // 
            // panel1
            // 
            panel1.Controls.Add(cmbStudents);
            panel1.Location = new Point(25, 233);
            panel1.Name = "panel1";
            panel1.Size = new Size(257, 53);
            panel1.TabIndex = 39;
            // 
            // cmbStudents
            // 
            cmbStudents.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudents.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbStudents.FormattingEnabled = true;
            cmbStudents.Location = new Point(13, 13);
            cmbStudents.Name = "cmbStudents";
            cmbStudents.Size = new Size(225, 31);
            cmbStudents.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 0, 64);
            label3.Location = new Point(372, 205);
            label3.Name = "label3";
            label3.Size = new Size(57, 25);
            label3.TabIndex = 42;
            label3.Text = "Topic";
            // 
            // panel2
            // 
            panel2.Controls.Add(txtTopic);
            panel2.Location = new Point(372, 233);
            panel2.Name = "panel2";
            panel2.Size = new Size(257, 53);
            panel2.TabIndex = 41;
            // 
            // txtTopic
            // 
            txtTopic.BorderStyle = BorderStyle.None;
            txtTopic.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTopic.ForeColor = Color.Gray;
            txtTopic.Location = new Point(13, 17);
            txtTopic.Name = "txtTopic";
            txtTopic.PlaceholderText = " Enter the topics";
            txtTopic.Size = new Size(219, 24);
            txtTopic.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 0, 64);
            label4.Location = new Point(25, 320);
            label4.Name = "label4";
            label4.Size = new Size(87, 25);
            label4.TabIndex = 44;
            label4.Text = "Duration";
            // 
            // panel3
            // 
            panel3.Controls.Add(txtDuration);
            panel3.Location = new Point(25, 348);
            panel3.Name = "panel3";
            panel3.Size = new Size(257, 53);
            panel3.TabIndex = 43;
            // 
            // txtDuration
            // 
            txtDuration.BorderStyle = BorderStyle.None;
            txtDuration.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDuration.ForeColor = Color.Gray;
            txtDuration.Location = new Point(13, 17);
            txtDuration.Name = "txtDuration";
            txtDuration.PlaceholderText = " Enter the duration";
            txtDuration.Size = new Size(219, 24);
            txtDuration.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(0, 0, 64);
            label5.Location = new Point(372, 320);
            label5.Name = "label5";
            label5.Size = new Size(52, 25);
            label5.TabIndex = 46;
            label5.Text = "Date";
            // 
            // panel4
            // 
            panel4.Controls.Add(txtDate);
            panel4.Location = new Point(372, 348);
            panel4.Name = "panel4";
            panel4.Size = new Size(263, 53);
            panel4.TabIndex = 45;
            // 
            // txtDate
            // 
            txtDate.BorderStyle = BorderStyle.None;
            txtDate.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDate.ForeColor = Color.Gray;
            txtDate.Location = new Point(13, 17);
            txtDate.Name = "txtDate";
            txtDate.PlaceholderText = " Enter the date(Ex.18-05-2026)";
            txtDate.Size = new Size(241, 24);
            txtDate.TabIndex = 13;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(255, 250, 246);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(385, 509);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(198, 32);
            btnBack.TabIndex = 47;
            btnBack.Text = "← Go to previous page";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(255, 128, 0);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(25, 426);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(610, 40);
            btnSave.TabIndex = 48;
            btnSave.Text = "Save Session";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Navy;
            label6.Location = new Point(267, 83);
            label6.Name = "label6";
            label6.Size = new Size(339, 25);
            label6.TabIndex = 51;
            label6.Text = "Junior-Senior Academic Buddy System";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(255, 128, 0);
            label7.Location = new Point(443, 21);
            label7.Name = "label7";
            label7.Size = new Size(166, 62);
            label7.TabIndex = 50;
            label7.Text = "Match";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(267, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 49;
            lblTitle.Text = "Mentor";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(663, 47);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(307, 183);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 52;
            pictureBox2.TabStop = false;
            // 
            // LogSessionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(982, 553);
            Controls.Add(pictureBox2);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(lblTitle);
            Controls.Add(btnSave);
            Controls.Add(btnBack);
            Controls.Add(label5);
            Controls.Add(panel4);
            Controls.Add(label4);
            Controls.Add(panel3);
            Controls.Add(label3);
            Controls.Add(panel2);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "LogSessionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Log Session";
            Load += LogSessionForm_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Panel panel1;
        private Label label3;
        private Panel panel2;
        private TextBox txtTopic;
        private Label label4;
        private Panel panel3;
        private TextBox txtDuration;
        private Label label5;
        private Panel panel4;
        private TextBox txtDate;
        private Button btnBack;
        private Button btnSave;
        private Label label6;
        private Label label7;
        private Label lblTitle;
        private PictureBox pictureBox2;
        private ComboBox cmbStudents;
    }
}