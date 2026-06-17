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
    public partial class StatisticsForm : Form
    {
        public StatisticsForm()
        {
            InitializeComponent();
        }
        private void LoadStatistics()
        {
            try
            {
                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();


                // Total Students

                string studentQuery =
                    "SELECT COUNT(*) FROM Students";

                SqlCommand studentCmd =
                    new SqlCommand(
                        studentQuery, con);

                int totalStudents =
                    (int)studentCmd.ExecuteScalar();

                lblStudents.Text =
                    "Total Students : " +
                    totalStudents;


                // Total Mentors

                string mentorQuery =
                    "SELECT COUNT(*) FROM Mentors";

                SqlCommand mentorCmd =
                    new SqlCommand(
                        mentorQuery, con);

                int totalMentors =
                    (int)mentorCmd.ExecuteScalar();

                lblMentors.Text =
                    "Total Mentors : " +
                    totalMentors;


                // Total Requests

                string requestQuery =
                    "SELECT COUNT(*) FROM MentorshipRequests";

                SqlCommand requestCmd =
                    new SqlCommand(
                        requestQuery, con);

                int totalRequests =
                    (int)requestCmd.ExecuteScalar();

                lblRequests.Text =
                    "Total Requests : " +
                    totalRequests;


                // Total Sessions

                string sessionQuery =
                    "SELECT COUNT(*) FROM Sessions";

                SqlCommand sessionCmd =
                    new SqlCommand(
                        sessionQuery, con);

                int totalSessions =
                    (int)sessionCmd.ExecuteScalar();

                lblSessions.Text =
                    "Total Sessions : " +
                    totalSessions;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void StatisticsForm_Load(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboardForm admin =
        new AdminDashboardForm();

            admin.Show();

            this.Hide();
        }
    }
}
