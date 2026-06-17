using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MentorMatch.Data;
using System.Data.SqlClient;

namespace MentorMatch.Forms
{
    public partial class AdminLoginForm : Form
    {
        public AdminLoginForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtAdminID_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            new MainMenuForm().Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            try
            {
                DatabaseHelper db = new DatabaseHelper();

                SqlConnection con = db.GetConnection();

                con.Open();

                string query =
                    "SELECT * FROM Admins " +
                    "WHERE AdminId=@id AND Password=@pass";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    txtAdminID.Text
                );

                cmd.Parameters.AddWithValue(
                    "@pass",
                    txtPassword.Text
                );

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    MessageBox.Show(
                        "Login Successful!"
                    );

                    AdminDashboardForm dashboard =
                        new AdminDashboardForm();

                    dashboard.Show();

                    this.Hide();

                }
                else
                {
                    MessageBox.Show(
                        "Invalid Credentials!"
                    );
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }


}
