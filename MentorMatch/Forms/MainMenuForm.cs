using MentorMatch.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace MentorMatch.Forms
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnadminlogin_Click_1(object sender, EventArgs e)
        {
            AdminLoginForm admin =
        new AdminLoginForm();

            admin.Show();

            this.Hide();
        }

        private void btnstudentlogin_Click_1(object sender, EventArgs e)
        {
            new StudentLoginForm().Show();
            this.Hide();
        }

        private void btnstudentregistration_Click_1(object sender, EventArgs e)
        {
            new StudentRegisterForm().Show();
            this.Hide();
        }

        private void btnmentorlogin_Click(object sender, EventArgs e)
        {
            new MentorLoginForm().Show();
            this.Hide();
        }

        private void btnmentorregistration_Click(object sender, EventArgs e)
        {
            new MentorRegisterForm().Show();
            this.Hide();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void btnTestDB_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper db = new DatabaseHelper();

                SqlConnection con = db.GetConnection();

                con.Open();

                MessageBox.Show("Database Connected!");

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    
}
