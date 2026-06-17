using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MentorMatch.Data;
using System.Data.SqlClient;
using System.Data;

namespace MentorMatch.Forms
{
    public partial class SendRequestForm : Form
    {
        private string loggedInStudentID;
        public SendRequestForm(
    string studentID)
        {
            InitializeComponent();

            loggedInStudentID =
                studentID;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();

                string query =
                "INSERT INTO MentorshipRequests " +
                "(StudentID,MentorID,Subject,Message,Status) " +
                "VALUES " +
                "(@sid,@mid,@subject,@msg,@status)";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                     "@sid",
                     loggedInStudentID);

                cmd.Parameters.AddWithValue(
                    "@mid",
                    cmbMentors.Text);
                cmd.Parameters.AddWithValue(
                    "@subject",
                    txtSubject.Text);

                cmd.Parameters.AddWithValue(
                    "@msg",
                    txtMessage.Text);

                cmd.Parameters.AddWithValue(
                    "@status",
                    "Pending");

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Request Sent Successfully!"
                );

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SendRequestForm_Load(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();

                string query =
                "SELECT MentorId FROM Mentors " +
                "WHERE IsApproved = 1";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    cmbMentors.Items.Add(
                        reader["MentorId"].ToString()
                    );
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            StudentDashboardForm dashboard =
        new StudentDashboardForm(
            loggedInStudentID);

            dashboard.Show();

            this.Hide();
        }
    }
}
