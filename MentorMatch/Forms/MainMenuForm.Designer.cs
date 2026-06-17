namespace MentorMatch.Forms
{
    partial class MainMenuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenuForm));
            label1 = new Label();
            label3 = new Label();
            btnmentorregistration = new Button();
            btnadminlogin = new Button();
            btnstudentregistration = new Button();
            btnmentorlogin = new Button();
            btnstudentlogin = new Button();
            btnexit = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(98, 38);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(468, 62);
            label1.TabIndex = 0;
            label1.Text = "Welcome to Mentor";
            label1.Click += label1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 0, 64);
            label3.Location = new Point(226, 100);
            label3.Name = "label3";
            label3.Size = new Size(310, 25);
            label3.TabIndex = 2;
            label3.Text = "Please select an option to continue";
            label3.Click += label3_Click;
            // 
            // btnmentorregistration
            // 
            btnmentorregistration.BackColor = Color.White;
            btnmentorregistration.FlatStyle = FlatStyle.Flat;
            btnmentorregistration.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnmentorregistration.ForeColor = Color.FromArgb(0, 0, 64);
            btnmentorregistration.Image = (Image)resources.GetObject("btnmentorregistration.Image");
            btnmentorregistration.Location = new Point(326, 300);
            btnmentorregistration.Name = "btnmentorregistration";
            btnmentorregistration.Size = new Size(142, 138);
            btnmentorregistration.TabIndex = 3;
            btnmentorregistration.Text = "Mentor Registration";
            btnmentorregistration.TextAlign = ContentAlignment.BottomCenter;
            btnmentorregistration.TextImageRelation = TextImageRelation.ImageAboveText;
            btnmentorregistration.UseVisualStyleBackColor = false;
            btnmentorregistration.Click += btnmentorregistration_Click;
            // 
            // btnadminlogin
            // 
            btnadminlogin.BackColor = Color.White;
            btnadminlogin.FlatStyle = FlatStyle.Flat;
            btnadminlogin.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnadminlogin.ForeColor = Color.FromArgb(0, 0, 64);
            btnadminlogin.Image = (Image)resources.GetObject("btnadminlogin.Image");
            btnadminlogin.Location = new Point(137, 140);
            btnadminlogin.Name = "btnadminlogin";
            btnadminlogin.Size = new Size(142, 138);
            btnadminlogin.TabIndex = 4;
            btnadminlogin.Text = "Admin Login";
            btnadminlogin.TextAlign = ContentAlignment.BottomCenter;
            btnadminlogin.TextImageRelation = TextImageRelation.ImageAboveText;
            btnadminlogin.UseVisualStyleBackColor = false;
            btnadminlogin.Click += btnadminlogin_Click_1;
            // 
            // btnstudentregistration
            // 
            btnstudentregistration.BackColor = Color.White;
            btnstudentregistration.FlatStyle = FlatStyle.Flat;
            btnstudentregistration.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnstudentregistration.ForeColor = Color.FromArgb(0, 0, 64);
            btnstudentregistration.Image = (Image)resources.GetObject("btnstudentregistration.Image");
            btnstudentregistration.Location = new Point(511, 140);
            btnstudentregistration.Name = "btnstudentregistration";
            btnstudentregistration.Size = new Size(142, 138);
            btnstudentregistration.TabIndex = 5;
            btnstudentregistration.Text = "Student Registration";
            btnstudentregistration.TextAlign = ContentAlignment.BottomCenter;
            btnstudentregistration.TextImageRelation = TextImageRelation.ImageAboveText;
            btnstudentregistration.UseVisualStyleBackColor = false;
            btnstudentregistration.Click += btnstudentregistration_Click_1;
            // 
            // btnmentorlogin
            // 
            btnmentorlogin.BackColor = Color.White;
            btnmentorlogin.FlatStyle = FlatStyle.Flat;
            btnmentorlogin.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnmentorlogin.ForeColor = Color.FromArgb(0, 0, 64);
            btnmentorlogin.Image = (Image)resources.GetObject("btnmentorlogin.Image");
            btnmentorlogin.Location = new Point(137, 300);
            btnmentorlogin.Name = "btnmentorlogin";
            btnmentorlogin.Size = new Size(142, 138);
            btnmentorlogin.TabIndex = 6;
            btnmentorlogin.Text = "Mentor Login";
            btnmentorlogin.TextAlign = ContentAlignment.BottomCenter;
            btnmentorlogin.TextImageRelation = TextImageRelation.ImageAboveText;
            btnmentorlogin.UseVisualStyleBackColor = false;
            btnmentorlogin.Click += btnmentorlogin_Click;
            // 
            // btnstudentlogin
            // 
            btnstudentlogin.BackColor = Color.White;
            btnstudentlogin.FlatStyle = FlatStyle.Flat;
            btnstudentlogin.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnstudentlogin.ForeColor = Color.FromArgb(0, 0, 64);
            btnstudentlogin.Image = (Image)resources.GetObject("btnstudentlogin.Image");
            btnstudentlogin.Location = new Point(326, 140);
            btnstudentlogin.Name = "btnstudentlogin";
            btnstudentlogin.Size = new Size(142, 138);
            btnstudentlogin.TabIndex = 7;
            btnstudentlogin.Text = "Student Login";
            btnstudentlogin.TextAlign = ContentAlignment.BottomCenter;
            btnstudentlogin.TextImageRelation = TextImageRelation.ImageAboveText;
            btnstudentlogin.UseVisualStyleBackColor = false;
            btnstudentlogin.Click += btnstudentlogin_Click_1;
            // 
            // btnexit
            // 
            btnexit.BackColor = Color.White;
            btnexit.FlatStyle = FlatStyle.Flat;
            btnexit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnexit.ForeColor = Color.FromArgb(0, 0, 64);
            btnexit.Image = (Image)resources.GetObject("btnexit.Image");
            btnexit.Location = new Point(511, 300);
            btnexit.Name = "btnexit";
            btnexit.Size = new Size(142, 138);
            btnexit.TabIndex = 8;
            btnexit.Text = "Exit";
            btnexit.TextAlign = ContentAlignment.BottomCenter;
            btnexit.TextImageRelation = TextImageRelation.ImageAboveText;
            btnexit.UseVisualStyleBackColor = false;
            btnexit.Click += btnexit_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(551, 38);
            label2.Margin = new Padding(0);
            label2.Name = "label2";
            label2.Size = new Size(167, 62);
            label2.TabIndex = 9;
            label2.Text = "Match";
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 246);
            ClientSize = new Size(800, 550);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnexit);
            Controls.Add(btnstudentlogin);
            Controls.Add(btnmentorlogin);
            Controls.Add(btnstudentregistration);
            Controls.Add(btnadminlogin);
            Controls.Add(btnmentorregistration);
            Controls.Add(label3);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MainMenuForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MentorMatch";
            TransparencyKey = Color.FromArgb(255, 250, 232);
            Load += MainMenuForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label3;
        private Button btnmentorregistration;
        private Button btnadminlogin;
        private Button btnstudentregistration;
        private Button btnmentorlogin;
        private Button btnstudentlogin;
        private Button btnexit;
        private Label label2;
    }
}