namespace MentorMatch.Forms
{
    partial class SplashForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SplashForm));
            pictureBox1 = new PictureBox();
            lblTitle = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            pictureBox2 = new PictureBox();
            label6 = new Label();
            progressBar1 = new ProgressBar();
            lblPercent = new Label();
            splashTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(338, 32);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(154, 77);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 64);
            lblTitle.Location = new Point(245, 112);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 62);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Mentor";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(421, 112);
            label1.Name = "label1";
            label1.Size = new Size(166, 62);
            label1.TabIndex = 2;
            label1.Text = "Match";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(245, 174);
            label2.Name = "label2";
            label2.Size = new Size(339, 25);
            label2.TabIndex = 3;
            label2.Text = "Junior-Senior Academic Buddy System";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(240, 240);
            label3.Name = "label3";
            label3.Size = new Size(196, 25);
            label3.TabIndex = 4;
            label3.Text = "Building connections.";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(240, 283);
            label4.Name = "label4";
            label4.Size = new Size(180, 25);
            label4.TabIndex = 5;
            label4.Text = "Sharing knowledge.";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(240, 325);
            label5.Name = "label5";
            label5.Size = new Size(167, 25);
            label5.TabIndex = 6;
            label5.Text = "Growing together.";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(710, 151);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(423, 329);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Navy;
            label6.Location = new Point(245, 483);
            label6.Name = "label6";
            label6.Size = new Size(250, 23);
            label6.TabIndex = 8;
            label6.Text = "Loading system, please wait...";
            // 
            // progressBar1
            // 
            progressBar1.ForeColor = Color.FromArgb(255, 128, 0);
            progressBar1.Location = new Point(240, 509);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(500, 20);
            progressBar1.TabIndex = 9;
            // 
            // lblPercent
            // 
            lblPercent.AutoSize = true;
            lblPercent.BackColor = Color.Transparent;
            lblPercent.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPercent.ForeColor = Color.Navy;
            lblPercent.Location = new Point(746, 509);
            lblPercent.Name = "lblPercent";
            lblPercent.Size = new Size(31, 20);
            lblPercent.TabIndex = 10;
            lblPercent.Text = "0%";
            lblPercent.Click += lblPercent_Click;
            // 
            // splashTimer
            // 
            splashTimer.Enabled = true;
            splashTimer.Interval = 15;
            splashTimer.Tick += splashTimer_Tick;
            // 
            // SplashForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1192, 653);
            Controls.Add(lblPercent);
            Controls.Add(progressBar1);
            Controls.Add(label6);
            Controls.Add(pictureBox2);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SplashForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MentorMatch";
            Load += SplashForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblTitle;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private PictureBox pictureBox2;
        private Label label6;
        private ProgressBar progressBar1;
        private Label lblPercent;
        private System.Windows.Forms.Timer splashTimer;
    }
}