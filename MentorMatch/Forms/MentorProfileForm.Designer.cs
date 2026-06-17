namespace MentorMatch.Forms
{
    partial class MentorProfileForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MentorProfileForm));
            lblSubjects = new Label();
            lblDepartment = new Label();
            lblName = new Label();
            label1 = new Label();
            btnEdit = new Button();
            btnBack = new Button();
            lblMentorID = new Label();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            lblTitle = new Label();
            lblAvailability = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblSubjects
            // 
            lblSubjects.AutoSize = true;
            lblSubjects.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubjects.ForeColor = Color.FromArgb(0, 0, 64);
            lblSubjects.Location = new Point(31, 367);
            lblSubjects.Name = "lblSubjects";
            lblSubjects.Size = new Size(102, 28);
            lblSubjects.TabIndex = 63;
            lblSubjects.Text = "Subjects :";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDepartment.ForeColor = Color.FromArgb(0, 0, 64);
            lblDepartment.Location = new Point(31, 321);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(138, 28);
            lblDepartment.TabIndex = 62;
            lblDepartment.Text = "Department :";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.FromArgb(0, 0, 64);
            lblName.Location = new Point(31, 277);
            lblName.Name = "lblName";
            lblName.Size = new Size(79, 28);
            lblName.TabIndex = 61;
            lblName.Text = "Name :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(17, 159);
            label1.Name = "label1";
            label1.Size = new Size(186, 46);
            label1.TabIndex = 60;
            label1.Text = "My Profile";
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(255, 128, 0);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.FromArgb(255, 250, 246);
            btnEdit.Location = new Point(323, 458);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(299, 35);
            btnEdit.TabIndex = 59;
            btnEdit.Text = "Edit Profile";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(255, 250, 246);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(374, 499);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(198, 32);
            btnBack.TabIndex = 58;
            btnBack.Text = "← Go to previous page";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblMentorID
            // 
            lblMentorID.AutoSize = true;
            lblMentorID.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMentorID.ForeColor = Color.FromArgb(0, 0, 64);
            lblMentorID.Location = new Point(31, 231);
            lblMentorID.Name = "lblMentorID";
            lblMentorID.Size = new Size(120, 28);
            lblMentorID.TabIndex = 57;
            lblMentorID.Text = "Mentor ID :";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(658, 42);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(307, 183);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 56;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(280, 84);
            label2.Name = "label2";
            label2.Size = new Size(339, 25);
            label2.TabIndex = 55;
            label2.Text = "Junior-Senior Academic Buddy System";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(255, 128, 0);
            label3.Location = new Point(456, 22);
            label3.Name = "label3";
            label3.Size = new Size(166, 62);
            label3.TabIndex = 54;
            label3.Text = "Match";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(280, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 53;
            lblTitle.Text = "Mentor";
            // 
            // lblAvailability
            // 
            lblAvailability.AutoSize = true;
            lblAvailability.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailability.ForeColor = Color.FromArgb(0, 0, 64);
            lblAvailability.Location = new Point(31, 414);
            lblAvailability.Name = "lblAvailability";
            lblAvailability.Size = new Size(131, 28);
            lblAvailability.TabIndex = 64;
            lblAvailability.Text = "Availability :";
            // 
            // MentorProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(982, 553);
            Controls.Add(lblAvailability);
            Controls.Add(lblSubjects);
            Controls.Add(lblDepartment);
            Controls.Add(lblName);
            Controls.Add(label1);
            Controls.Add(btnEdit);
            Controls.Add(btnBack);
            Controls.Add(lblMentorID);
            Controls.Add(pictureBox2);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MentorProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mentor Profile";
            Load += MentorProfileForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSubjects;
        private Label lblDepartment;
        private Label lblName;
        private Label label1;
        private Button btnEdit;
        private Button btnBack;
        private Label lblMentorID;
        private PictureBox pictureBox2;
        private Label label2;
        private Label label3;
        private Label lblTitle;
        private Label lblAvailability;
    }
}