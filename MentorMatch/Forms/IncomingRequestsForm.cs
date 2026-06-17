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
    public partial class IncomingRequestsForm : Form
    {
        public IncomingRequestsForm()
        {
            InitializeComponent();
        }
        private string mentorID;

        public IncomingRequestsForm(
            string id)
        {
            InitializeComponent();

            mentorID = id;
        }
        private void UpdateStatus(
    string status)
        {
            try
            {
                if (dgvRequests.SelectedRows.Count > 0)
                {
                    int requestID =
                    Convert.ToInt32(
                        dgvRequests
                        .SelectedRows[0]
                        .Cells["Id"]
                        .Value
                    );

                    DatabaseHelper db =
                        new DatabaseHelper();

                    SqlConnection con =
                        db.GetConnection();

                    con.Open();

                    string query =
                    "UPDATE MentorshipRequests " +
                    "SET Status=@status " +
                    "WHERE Id=@id";

                    SqlCommand cmd =
                        new SqlCommand(
                            query, con);

                    cmd.Parameters
                    .AddWithValue(
                        "@status",
                        status);

                    cmd.Parameters
                    .AddWithValue(
                        "@id",
                        requestID);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Request " +
                        status + "!"
                    );

                    con.Close();

                    LoadRequests();
                }
                else
                {
                    MessageBox.Show(
                        "Select a request first!"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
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

                SELECT *
                FROM MentorshipRequests

                WHERE MentorID = @id
                AND Status = 'Pending'

                ";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    mentorID);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgvRequests.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void IncomingRequestsForm_Load(object sender, EventArgs e)
        {
            LoadRequests();
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {

            UpdateStatus("Accepted");
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            UpdateStatus("Rejected");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MentorDashboardForm dashboard =
         new MentorDashboardForm(
             mentorID);

            dashboard.Show();

            this.Hide();
        }
    }
}
