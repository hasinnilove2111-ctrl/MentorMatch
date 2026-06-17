using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MentorMatch.Forms
{

    public partial class MentorDashboardForm : Form
    {
        private string loggedInMentorID;
        public MentorDashboardForm(
       string mentorID)
        {
            InitializeComponent();

            loggedInMentorID =
                mentorID;
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void card1_MouseEnter(object sender, EventArgs e)
        {
            card1.BackColor =
                 Color.DarkOrange;
        }

        private void card1_MouseLeave(object sender, EventArgs e)
        {
            card1.BackColor =
                  Color.White;
        }
        private void card2_MouseEnter(object sender, EventArgs e)
        {
            card2.BackColor =
                 Color.DarkOrange;
        }

        private void card2_MouseLeave(object sender, EventArgs e)
        {
            card2.BackColor =
                  Color.White;
        }
        private void card3_MouseEnter(object sender, EventArgs e)
        {
            card3.BackColor =
                 Color.DarkOrange;
        }

        private void card3_MouseLeave(object sender, EventArgs e)
        {
            card3.BackColor =
                  Color.White;
        }
        private void card4_MouseEnter(object sender, EventArgs e)
        {
            card4.BackColor =
                 Color.DarkOrange;
        }

        private void card4_MouseLeave(object sender, EventArgs e)
        {
            card4.BackColor =
                  Color.White;
        }
        private void card5_MouseEnter(object sender, EventArgs e)
        {
            card5.BackColor =
                 Color.DarkOrange;
        }

        private void card5_MouseLeave(object sender, EventArgs e)
        {
            card5.BackColor =
                  Color.White;
        }
        private void card6_MouseEnter(object sender, EventArgs e)
        {
            card6.BackColor =
                 Color.DarkOrange;
        }

        private void card6_MouseLeave(object sender, EventArgs e)
        {
            card6.BackColor =
                  Color.White;
        }

        private void label15_Click(object sender, EventArgs e)
        {
            new IncomingRequestsForm(
                loggedInMentorID).Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            new MyJuniorsForm(
              loggedInMentorID)
                    .Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            new LogSessionForm(
              loggedInMentorID)
                      .Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            new SessionHistoryForm(
            loggedInMentorID)
            .Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            MainMenuForm main =
        new MainMenuForm();

            main.Show();

            this.Close();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            new MentorProfileForm(
            loggedInMentorID)
            .Show();
            this.Hide();
        }

        private void label13_Click(object sender, EventArgs e)
        {
            new MentorRatingsForm(
            loggedInMentorID)
            .Show();
            this.Hide();
        }

        private void MentorDashboardForm_Load(object sender, EventArgs e)
        {

        }
    }
}
