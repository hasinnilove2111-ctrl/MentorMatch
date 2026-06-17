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
    public partial class ApproveMentorsForm : Form
    {
        public ApproveMentorsForm()
        {
            InitializeComponent();
        }
        private void LoadPendingMentors()
        {
            try
            {
                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();

                string query =
                "SELECT Id,FullName," +
                "Department,Subjects," +
                "Availability " +
                "FROM Mentors " +
                "WHERE IsApproved = 0";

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

        private void ApproveMentorsForm_Load(object sender, EventArgs e)
        {
            LoadPendingMentors();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMentors.SelectedRows.Count > 0)
                {
                    int id =
                    Convert.ToInt32(
                        dgvMentors.SelectedRows[0]
                        .Cells["Id"].Value
                    );

                    string mentorCode =
                        "M" + (100 + id);

                    DatabaseHelper db =
                        new DatabaseHelper();

                    SqlConnection con =
                        db.GetConnection();

                    con.Open();

                    string query =
                    "UPDATE Mentors " +
                    "SET IsApproved = 1, " +
                    "MentorId = @mentorId " +
                    "WHERE Id = @id";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@mentorId",
                        mentorCode);

                    cmd.Parameters.AddWithValue(
                        "@id",
                        id);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Mentor Approved!\n" +
                        "Mentor ID: " +
                        mentorCode
                    );

                    con.Close();

                    LoadPendingMentors();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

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
