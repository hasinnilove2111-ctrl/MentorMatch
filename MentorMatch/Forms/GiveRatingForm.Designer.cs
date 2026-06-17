namespace MentorMatch.Forms
{
    partial class GiveRatingForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GiveRatingForm));
            pictureBox2 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            lblTitle = new Label();
            label1 = new Label();
            label4 = new Label();
            panel1 = new Panel();
            cmbMentors = new ComboBox();
            label5 = new Label();
            panel2 = new Panel();
            cmbRating = new ComboBox();
            label6 = new Label();
            txtFeedback = new TextBox();
            btnSubmit = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(670, 42);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(307, 183);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 53;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(292, 84);
            label2.Name = "label2";
            label2.Size = new Size(339, 25);
            label2.TabIndex = 52;
            label2.Text = "Junior-Senior Academic Buddy System";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(255, 128, 0);
            label3.Location = new Point(468, 22);
            label3.Name = "label3";
            label3.Size = new Size(166, 62);
            label3.TabIndex = 51;
            label3.Text = "Match";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(292, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 50;
            lblTitle.Text = "Mentor";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(12, 175);
            label1.Name = "label1";
            label1.Size = new Size(273, 50);
            label1.TabIndex = 49;
            label1.Text = "Give Feedback";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 0, 64);
            label4.Location = new Point(21, 267);
            label4.Name = "label4";
            label4.Size = new Size(145, 28);
            label4.TabIndex = 54;
            label4.Text = "Select Mentor";
            // 
            // panel1
            // 
            panel1.Controls.Add(cmbMentors);
            panel1.Location = new Point(28, 298);
            panel1.Name = "panel1";
            panel1.Size = new Size(234, 39);
            panel1.TabIndex = 55;
            // 
            // cmbMentors
            // 
            cmbMentors.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMentors.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbMentors.FormattingEnabled = true;
            cmbMentors.Location = new Point(3, 3);
            cmbMentors.Name = "cmbMentors";
            cmbMentors.Size = new Size(225, 31);
            cmbMentors.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(0, 0, 64);
            label5.Location = new Point(323, 267);
            label5.Name = "label5";
            label5.Size = new Size(137, 28);
            label5.TabIndex = 56;
            label5.Text = "Select Rating";
            // 
            // panel2
            // 
            panel2.Controls.Add(cmbRating);
            panel2.Location = new Point(323, 298);
            panel2.Name = "panel2";
            panel2.Size = new Size(234, 39);
            panel2.TabIndex = 57;
            // 
            // cmbRating
            // 
            cmbRating.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRating.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbRating.FormattingEnabled = true;
            cmbRating.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
            cmbRating.Location = new Point(3, 3);
            cmbRating.Name = "cmbRating";
            cmbRating.Size = new Size(225, 31);
            cmbRating.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(0, 0, 64);
            label6.Location = new Point(620, 267);
            label6.Name = "label6";
            label6.Size = new Size(100, 28);
            label6.TabIndex = 58;
            label6.Text = "Feedback";
            // 
            // txtFeedback
            // 
            txtFeedback.Location = new Point(620, 298);
            txtFeedback.Multiline = true;
            txtFeedback.Name = "txtFeedback";
            txtFeedback.PlaceholderText = "Write your feedback here!";
            txtFeedback.Size = new Size(231, 34);
            txtFeedback.TabIndex = 59;
            txtFeedback.TextChanged += txtFeedback_TextChanged;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(255, 128, 0);
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(121, 360);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(610, 40);
            btnSubmit.TabIndex = 60;
            btnSubmit.Text = "Submit Feedback";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(255, 250, 246);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(326, 475);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(198, 32);
            btnBack.TabIndex = 61;
            btnBack.Text = "← Go to previous page";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // GiveRatingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(982, 553);
            Controls.Add(btnBack);
            Controls.Add(btnSubmit);
            Controls.Add(txtFeedback);
            Controls.Add(label6);
            Controls.Add(panel2);
            Controls.Add(label5);
            Controls.Add(panel1);
            Controls.Add(label4);
            Controls.Add(pictureBox2);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(lblTitle);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "GiveRatingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GiveRatingForm";
            Load += GiveRatingForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox2;
        private Label label2;
        private Label label3;
        private Label lblTitle;
        private Label label1;
        private Label label4;
        private Panel panel1;
        private ComboBox cmbMentors;
        private Label label5;
        private Panel panel2;
        private ComboBox cmbRating;
        private Label label6;
        private TextBox txtFeedback;
        private Button btnSubmit;
        private Button btnBack;
    }
}