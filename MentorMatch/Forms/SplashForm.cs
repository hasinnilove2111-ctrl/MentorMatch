using MentorMatch.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MentorMatch.Forms
{
    public partial class SplashForm : Form
    {
        public SplashForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void splashTimer_Tick(
            object sender,
            EventArgs e)
        { 
            progressBar1.Value += 1;

            lblPercent.Text =
                progressBar1.Value + "%";

            if (progressBar1.Value >= 100)
            {
                splashTimer.Stop();

                MainMenuForm menu =
                    new MainMenuForm();

                menu.Show();

                this.Hide();
            }
        }

        private void SplashForm_Load(object sender, EventArgs e)
        {
            splashTimer.Start();
        }

        private void lblPercent_Click(object sender, EventArgs e)
        {

        }
    }
}
