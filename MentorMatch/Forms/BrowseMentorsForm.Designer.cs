namespace MentorMatch.Forms
{
    partial class BrowseMentorsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BrowseMentorsForm));
            label3 = new Label();
            dgvMentors = new DataGridView();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            lblTitle = new Label();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMentors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 0, 64);
            label3.Location = new Point(28, 159);
            label3.Margin = new Padding(0);
            label3.Name = "label3";
            label3.Size = new Size(315, 62);
            label3.TabIndex = 16;
            label3.Text = "Browse Mentors";
            // 
            // dgvMentors
            // 
            dgvMentors.AllowUserToAddRows = false;
            dgvMentors.AllowUserToDeleteRows = false;
            dgvMentors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMentors.Location = new Point(28, 257);
            dgvMentors.Name = "dgvMentors";
            dgvMentors.ReadOnly = true;
            dgvMentors.RowHeadersWidth = 51;
            dgvMentors.Size = new Size(890, 226);
            dgvMentors.TabIndex = 17;
            dgvMentors.CellContentClick += dgvMentors_CellContentClick;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(643, 38);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(307, 183);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 18;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(256, 100);
            label2.Name = "label2";
            label2.Size = new Size(339, 25);
            label2.TabIndex = 21;
            label2.Text = "Junior-Senior Academic Buddy System";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(432, 38);
            label1.Name = "label1";
            label1.Size = new Size(166, 62);
            label1.TabIndex = 20;
            label1.Text = "Match";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(256, 38);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 19;
            lblTitle.Text = "Mentor";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(255, 250, 246);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(353, 500);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(198, 32);
            btnBack.TabIndex = 48;
            btnBack.Text = "← Go to previous page";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // BrowseMentorsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 553);
            Controls.Add(btnBack);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Controls.Add(pictureBox2);
            Controls.Add(dgvMentors);
            Controls.Add(label3);
            Name = "BrowseMentorsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BrowseMentorsForm";
            Load += BrowseMentorsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMentors).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private DataGridView dgvMentors;
        private PictureBox pictureBox2;
        private Label label2;
        private Label label1;
        private Label lblTitle;
        private Button btnBack;
    }
}