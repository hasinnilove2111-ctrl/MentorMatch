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
    public partial class MyRequestsForm : Form
    {
        private string studentID;
        public MyRequestsForm(
                      string id)
        {
            InitializeComponent();

            studentID = id;
        }
        private void LoadRequests()
        {
            try
            {
                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();

                string query = @"

                SELECT
                    MentorID,
                    Subject,
                    Message,
                    Status

                FROM MentorshipRequests

                WHERE StudentID = @id

                ";
                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

                cmd.Parameters
                .AddWithValue(
                    "@id",
                    studentID);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgvRequests.DataSource =
                    dt;

                dgvRequests.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvRequests.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dgvRequests.ColumnHeadersDefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void MyRequestsForm_Load(object sender, EventArgs e)
        {
            LoadRequests();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                string mentorID =
                dgvRequests.SelectedRows[0]
                .Cells["MentorID"]
                .Value.ToString();

                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();

                string query = @"

        DELETE FROM MentorshipRequests

        WHERE StudentID=@sid
        AND MentorID=@mid

        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

                cmd.Parameters
                .AddWithValue(
                    "@sid",
                    studentID);

                cmd.Parameters
                .AddWithValue(
                    "@mid",
                    mentorID);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Request Cancelled!");

                con.Close();

                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            StudentDashboardForm dashboard =
         new StudentDashboardForm(
             studentID);

            dashboard.Show();

            this.Hide();

        }
    }
}
