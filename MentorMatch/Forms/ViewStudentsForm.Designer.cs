namespace MentorMatch.Forms
{
    partial class ViewStudentsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewStudentsForm));
            label3 = new Label();
            dgvStudents = new DataGridView();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            lblTitle = new Label();
            label2 = new Label();
            btnBack = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 0, 64);
            label3.Location = new Point(46, 182);
            label3.Margin = new Padding(0);
            label3.Name = "label3";
            label3.Size = new Size(234, 62);
            label3.TabIndex = 15;
            label3.Text = "All Students";
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(46, 247);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.Size = new Size(850, 202);
            dgvStudents.TabIndex = 16;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(434, 35);
            label1.Name = "label1";
            label1.Size = new Size(166, 62);
            label1.TabIndex = 25;
            label1.Text = "Match";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(645, 35);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(307, 183);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 23;
            pictureBox2.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(258, 35);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 24;
            lblTitle.Text = "Mentor";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(258, 97);
            label2.Name = "label2";
            label2.Size = new Size(339, 25);
            label2.TabIndex = 26;
            label2.Text = "Junior-Senior Academic Buddy System";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(255, 250, 246);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(370, 510);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(198, 32);
            btnBack.TabIndex = 65;
            btnBack.Text = "← Go to previous page";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Black;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.FromArgb(255, 250, 246);
            btnDelete.Location = new Point(226, 467);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(480, 37);
            btnDelete.TabIndex = 64;
            btnDelete.Text = "Delete selected student";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // ViewStudentsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 553);
            Controls.Add(btnBack);
            Controls.Add(btnDelete);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Controls.Add(pictureBox2);
            Controls.Add(dgvStudents);
            Controls.Add(label3);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ViewStudentsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ViewStudentsForm";
            Load += ViewStudentsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private DataGridView dgvStudents;
        private Label label1;
        private PictureBox pictureBox2;
        private Label lblTitle;
        private Label label2;
        private Button btnBack;
        private Button btnDelete;
    }
}