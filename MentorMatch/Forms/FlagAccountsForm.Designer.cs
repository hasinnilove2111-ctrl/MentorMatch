namespace MentorMatch.Forms
{
    partial class FlagAccountsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FlagAccountsForm));
            label1 = new Label();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            lblTitle = new Label();
            cmbUserType = new ComboBox();
            txtUserID = new TextBox();
            txtReason = new RichTextBox();
            btnBack = new Button();
            btnFlag = new Button();
            dgvFlags = new DataGridView();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvFlags).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(12, 128);
            label1.Name = "label1";
            label1.Size = new Size(243, 46);
            label1.TabIndex = 77;
            label1.Text = "Flag Accounts";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(662, 28);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(307, 183);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 76;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(270, 71);
            label2.Name = "label2";
            label2.Size = new Size(339, 25);
            label2.TabIndex = 75;
            label2.Text = "Junior-Senior Academic Buddy System";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(255, 128, 0);
            label3.Location = new Point(446, 9);
            label3.Name = "label3";
            label3.Size = new Size(166, 62);
            label3.TabIndex = 74;
            label3.Text = "Match";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(270, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 73;
            lblTitle.Text = "Mentor";
            // 
            // cmbUserType
            // 
            cmbUserType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUserType.FormattingEnabled = true;
            cmbUserType.Items.AddRange(new object[] { "Student", "Mentor" });
            cmbUserType.Location = new Point(144, 220);
            cmbUserType.Name = "cmbUserType";
            cmbUserType.Size = new Size(151, 28);
            cmbUserType.TabIndex = 78;
            // 
            // txtUserID
            // 
            txtUserID.BorderStyle = BorderStyle.FixedSingle;
            txtUserID.Location = new Point(144, 276);
            txtUserID.Name = "txtUserID";
            txtUserID.PlaceholderText = "Enter the id here";
            txtUserID.Size = new Size(155, 27);
            txtUserID.TabIndex = 79;
            // 
            // txtReason
            // 
            txtReason.BorderStyle = BorderStyle.FixedSingle;
            txtReason.Location = new Point(371, 254);
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(306, 50);
            txtReason.TabIndex = 80;
            txtReason.Text = "";
            txtReason.TextChanged += txtReason_TextChanged;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(255, 250, 246);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(382, 549);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(198, 32);
            btnBack.TabIndex = 81;
            btnBack.Text = "← Go to previous page";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnFlag
            // 
            btnFlag.BackColor = Color.FromArgb(255, 128, 0);
            btnFlag.FlatStyle = FlatStyle.Flat;
            btnFlag.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFlag.ForeColor = Color.FromArgb(255, 250, 246);
            btnFlag.Location = new Point(177, 326);
            btnFlag.Name = "btnFlag";
            btnFlag.Size = new Size(299, 35);
            btnFlag.TabIndex = 82;
            btnFlag.Text = "Flag Account";
            btnFlag.UseVisualStyleBackColor = false;
            btnFlag.Click += btnFlag_Click;
            // 
            // dgvFlags
            // 
            dgvFlags.AllowUserToAddRows = false;
            dgvFlags.AllowUserToDeleteRows = false;
            dgvFlags.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFlags.Location = new Point(39, 416);
            dgvFlags.Name = "dgvFlags";
            dgvFlags.ReadOnly = true;
            dgvFlags.RowHeadersWidth = 51;
            dgvFlags.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFlags.Size = new Size(816, 127);
            dgvFlags.TabIndex = 83;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 0, 64);
            label4.Location = new Point(22, 216);
            label4.Name = "label4";
            label4.Size = new Size(105, 28);
            label4.TabIndex = 84;
            label4.Text = "User Type";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(0, 0, 64);
            label5.Location = new Point(22, 276);
            label5.Name = "label5";
            label5.Size = new Size(81, 28);
            label5.TabIndex = 85;
            label5.Text = "User ID";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(0, 0, 64);
            label6.Location = new Point(371, 216);
            label6.Name = "label6";
            label6.Size = new Size(80, 28);
            label6.TabIndex = 86;
            label6.Text = "Reason";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(0, 0, 64);
            label7.Location = new Point(22, 376);
            label7.Name = "label7";
            label7.Size = new Size(218, 28);
            label7.TabIndex = 87;
            label7.Text = "Flagged Accounts List";
            // 
            // FlagAccountsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(982, 603);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(dgvFlags);
            Controls.Add(btnFlag);
            Controls.Add(btnBack);
            Controls.Add(txtReason);
            Controls.Add(txtUserID);
            Controls.Add(cmbUserType);
            Controls.Add(label1);
            Controls.Add(pictureBox2);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(lblTitle);
            Name = "FlagAccountsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Flag Accounts";
            Load += FlagAccountsForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvFlags).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox2;
        private Label label2;
        private Label label3;
        private Label lblTitle;
        private ComboBox cmbUserType;
        private TextBox txtUserID;
        private RichTextBox txtReason;
        private Button btnBack;
        private Button btnFlag;
        private DataGridView dgvFlags;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}