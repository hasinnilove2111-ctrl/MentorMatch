namespace MentorMatch.Forms
{
    partial class ApproveMentorsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ApproveMentorsForm));
            label1 = new Label();
            dgvMentors = new DataGridView();
            btnApprove = new Button();
            label2 = new Label();
            label3 = new Label();
            lblTitle = new Label();
            pictureBox2 = new PictureBox();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMentors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(12, 164);
            label1.Name = "label1";
            label1.Size = new Size(532, 50);
            label1.TabIndex = 0;
            label1.Text = "Pending Mentor Applications";
            label1.Click += label1_Click;
            // 
            // dgvMentors
            // 
            dgvMentors.AllowUserToAddRows = false;
            dgvMentors.AllowUserToDeleteRows = false;
            dgvMentors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMentors.Location = new Point(65, 229);
            dgvMentors.MultiSelect = false;
            dgvMentors.Name = "dgvMentors";
            dgvMentors.ReadOnly = true;
            dgvMentors.RowHeadersWidth = 51;
            dgvMentors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMentors.Size = new Size(840, 226);
            dgvMentors.TabIndex = 1;
            // 
            // btnApprove
            // 
            btnApprove.BackColor = Color.FromArgb(255, 128, 0);
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnApprove.ForeColor = Color.FromArgb(255, 250, 246);
            btnApprove.Location = new Point(375, 461);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(278, 37);
            btnApprove.TabIndex = 2;
            btnApprove.Text = "Approve Selected Mentor";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(246, 104);
            label2.Name = "label2";
            label2.Size = new Size(339, 25);
            label2.TabIndex = 29;
            label2.Text = "Junior-Senior Academic Buddy System";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(255, 128, 0);
            label3.Location = new Point(422, 42);
            label3.Name = "label3";
            label3.Size = new Size(166, 62);
            label3.TabIndex = 28;
            label3.Text = "Match";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(246, 42);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 27;
            lblTitle.Text = "Mentor";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(663, 31);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(307, 183);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 30;
            pictureBox2.TabStop = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(255, 250, 246);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(422, 509);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(198, 32);
            btnBack.TabIndex = 82;
            btnBack.Text = "← Go to previous page";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // ApproveMentorsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(982, 553);
            Controls.Add(btnBack);
            Controls.Add(pictureBox2);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(lblTitle);
            Controls.Add(btnApprove);
            Controls.Add(dgvMentors);
            Controls.Add(label1);
            Name = "ApproveMentorsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Approve Mentors";
            Load += ApproveMentorsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMentors).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvMentors;
        private Button btnApprove;
        private Label label2;
        private Label label3;
        private Label lblTitle;
        private PictureBox pictureBox2;
        private Button btnBack;
    }
}