using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace MentorMatch.Forms
{
    public partial class StudentDashboardForm : Form
    {
        private string loggedInStudentID;
        public StudentDashboardForm(
     string studentID)
        {
            InitializeComponent();

            loggedInStudentID =
                studentID;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {
            new MyProfileForm(
                loggedInStudentID)
                .Show();
            this.Hide();
        }

        private void card1_MouseEnter(object sender, EventArgs e)
        {
            card1.BackColor =
             Color.DarkOrange; ;
        }

        private void card1_MouseLeave(object sender, EventArgs e)
        {
            card1.BackColor =
                   Color.White;
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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

        private void label4_Click(object sender, EventArgs e)
        {
            new BrowseMentorsForm(
            loggedInStudentID)
            .Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void StudentDashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            new SendRequestForm(
             loggedInStudentID)
             .Show();
            this.Hide();
        }

        private void label13_Click(object sender, EventArgs e)
        {
            new GiveRatingForm(
            loggedInStudentID)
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

        private void label15_Click(object sender, EventArgs e)
        {
            new MyRequestsForm(
                loggedInStudentID)
                .Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            new StudentSessionHistoryForm(
            loggedInStudentID)
            .Show();
            this.Hide();
        }
    }
}
