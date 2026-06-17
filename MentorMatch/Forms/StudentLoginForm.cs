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
    public partial class StudentLoginForm : Form
    {
        public StudentLoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();
                string flagQuery = @"

                SELECT COUNT(*)

                FROM FlaggedAccounts

                WHERE UserType='Student'
                AND UserID=@id

                ";

                SqlCommand flagCmd =
                    new SqlCommand(
                        flagQuery, con);

                flagCmd.Parameters
                .AddWithValue(
                    "@id",
                    txtStudentID.Text);

                int flagged =
                    (int)flagCmd.ExecuteScalar();

                if (flagged > 0)
                {
                    MessageBox.Show(
                        "Your account has been flagged by admin!");

                    con.Close();

                    return;
                }

                string query =
                "SELECT * FROM Students " +
                "WHERE StudentID=@id " +
                "AND Password=@pass";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    txtStudentID.Text);

                cmd.Parameters.AddWithValue(
                    "@pass",
                    txtPassword.Text);

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    MessageBox.Show(
                      "Student Login Successful!"
                     );
                    StudentDashboardForm dashboard =
                        new StudentDashboardForm(
                            txtStudentID.Text);

                    dashboard.Show();

                    this.Hide();
                    // dashboard later
                }
                else
                {
                    MessageBox.Show(
                        "Invalid ID or Password!"
                    );
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            new MainMenuForm().Show();
            this.Hide();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
