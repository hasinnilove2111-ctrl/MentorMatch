using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace MentorMatch.Forms
{
    public partial class AdminDashboardForm : Form
    {
        public AdminDashboardForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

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
            card2.BackColor = Color.White;
        }

        private void card3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            new ApproveMentorsForm().Show();
            this.Hide();
        }



        private void card3_MouseEnter(object sender, EventArgs e)
        {
            card3.BackColor =
                 Color.DarkOrange;
        }

        private void card3_MouseLeave(object sender, EventArgs e)
        {
            card3.BackColor = Color.White;
        }

        private void card4_MouseEnter(object sender, EventArgs e)
        {
            card4.BackColor =
           Color.DarkOrange;
        }

        private void card4_MouseLeave(object sender, EventArgs e)
        {
            card4.BackColor = Color.White;
        }

        private void card5_MouseEnter(object sender, EventArgs e)
        {
            card5.BackColor =
                  Color.DarkOrange;
        }

        private void card5_MouseLeave(object sender, EventArgs e)
        {
            card5.BackColor = Color.White;
        }

        private void card6_MouseEnter(object sender, EventArgs e)
        {
            card6.BackColor =
               Color.DarkOrange;
        }

        private void card6_MouseLeave(object sender, EventArgs e)
        {
            card6.BackColor = Color.White;
        }



        private void card2_Click(object sender, EventArgs e)
        {
            new ViewStudentsForm().Show();
        }

        private void panelLeft_Paint(object sender, PaintEventArgs e)
        {

        }

        private void card2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void card1_MouseEnter(object sender, EventArgs e)
        {
            card1.BackColor =
             Color.DarkOrange;
        }

        private void label8_Click(object sender, EventArgs e)
        {
            new ViewMentorsForm()
                 .Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            new ViewStudentsForm()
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

        private void label9_Click(object sender, EventArgs e)
        {
            new ActivePairsForm().Show();
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            new StatisticsForm().Show();
            this.Hide();
        }

        private void label11_Click(object sender, EventArgs e)
        {
            new FlagAccountsForm().Show();
            this.Hide();
        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void card1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {

        }
    }
}
