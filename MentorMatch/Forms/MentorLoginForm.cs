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
    public partial class MentorLoginForm : Form
    {
        public MentorLoginForm()
        {
            InitializeComponent();
        }

        private void MentorLoginForm_Load(object sender, EventArgs e)
        {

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

                WHERE UserType='Mentor'
                AND UserID=@id

                ";

                SqlCommand flagCmd =
                    new SqlCommand(
                        flagQuery, con);

                flagCmd.Parameters
                .AddWithValue(
                    "@id",
                    txtMentorID.Text);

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
                "SELECT * FROM Mentors " +
                "WHERE MentorId=@id " +
                "AND Password=@pass " +
                "AND IsApproved=1";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    txtMentorID.Text);

                cmd.Parameters.AddWithValue(
                    "@pass",
                    txtPassword.Text);

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    MessageBox.Show(
                        "Mentor Login Successful!"
                    );

                    new MentorDashboardForm(
                     txtMentorID.Text).Show();

                    this.Hide();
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

        private void txtMentorID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
