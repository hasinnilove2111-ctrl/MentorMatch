namespace MentorMatch.Forms
{
    partial class MyProfileForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyProfileForm));
            pictureBox2 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            lblTitle = new Label();
            lblStudentID = new Label();
            btnBack = new Button();
            btnEdit = new Button();
            label1 = new Label();
            lblName = new Label();
            lblDepartment = new Label();
            lblSemester = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(665, 52);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(307, 183);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 45;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(287, 94);
            label2.Name = "label2";
            label2.Size = new Size(339, 25);
            label2.TabIndex = 44;
            label2.Text = "Junior-Senior Academic Buddy System";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(255, 128, 0);
            label3.Location = new Point(463, 32);
            label3.Name = "label3";
            label3.Size = new Size(166, 62);
            label3.TabIndex = 43;
            label3.Text = "Match";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(287, 32);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 42;
            lblTitle.Text = "Mentor";
            // 
            // lblStudentID
            // 
            lblStudentID.AutoSize = true;
            lblStudentID.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentID.ForeColor = Color.FromArgb(0, 0, 64);
            lblStudentID.Location = new Point(38, 253);
            lblStudentID.Name = "lblStudentID";
            lblStudentID.Size = new Size(124, 28);
            lblStudentID.TabIndex = 46;
            lblStudentID.Text = "Student ID :";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(255, 250, 246);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(381, 509);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(198, 32);
            btnBack.TabIndex = 47;
            btnBack.Text = "← Go to previous page";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(255, 128, 0);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.FromArgb(255, 250, 246);
            btnEdit.Location = new Point(330, 445);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(299, 35);
            btnEdit.TabIndex = 48;
            btnEdit.Text = "Edit Profile";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(24, 169);
            label1.Name = "label1";
            label1.Size = new Size(186, 46);
            label1.TabIndex = 49;
            label1.Text = "My Profile";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.FromArgb(0, 0, 64);
            lblName.Location = new Point(38, 302);
            lblName.Name = "lblName";
            lblName.Size = new Size(79, 28);
            lblName.TabIndex = 50;
            lblName.Text = "Name :";
            lblName.Click += label4_Click;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDepartment.ForeColor = Color.FromArgb(0, 0, 64);
            lblDepartment.Location = new Point(38, 346);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(138, 28);
            lblDepartment.TabIndex = 51;
            lblDepartment.Text = "Department :";
            // 
            // lblSemester
            // 
            lblSemester.AutoSize = true;
            lblSemester.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSemester.ForeColor = Color.FromArgb(0, 0, 64);
            lblSemester.Location = new Point(38, 393);
            lblSemester.Name = "lblSemester";
            lblSemester.Size = new Size(110, 28);
            lblSemester.TabIndex = 52;
            lblSemester.Text = "Semester :";
            // 
            // MyProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(982, 553);
            Controls.Add(lblSemester);
            Controls.Add(lblDepartment);
            Controls.Add(lblName);
            Controls.Add(label1);
            Controls.Add(btnEdit);
            Controls.Add(btnBack);
            Controls.Add(lblStudentID);
            Controls.Add(pictureBox2);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MyProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Profile";
            Load += MyProfileForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox2;
        private Label label2;
        private Label label3;
        private Label lblTitle;
        private Label lblStudentID;
        private Button btnBack;
        private Button btnEdit;
        private Label label1;
        private Label lblName;
        private Label lblDepartment;
        private Label lblSemester;
    }
}