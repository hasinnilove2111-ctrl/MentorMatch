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
    public partial class BrowseMentorsForm : Form
    {
        private string LoggedInStudentID;
        public BrowseMentorsForm(
     string studentID)
        {
            InitializeComponent();

            LoggedInStudentID =
                studentID;
        }

        private void dgvMentors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BrowseMentorsForm_Load(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();

                string query =
               "SELECT FullName, " +
               "MentorId, " +
               "Department, " +
               "Subjects, " +
               "Availability " +
               "FROM Mentors " +
               "WHERE IsApproved = 1";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgvMentors.DataSource = dt;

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
           LoggedInStudentID);

            dashboard.Show();

            this.Hide();
        }
    }
}
