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
    
    public partial class SessionHistoryForm : Form
    {
        private string mentorID;
        public SessionHistoryForm(
    string id)
        {
            InitializeComponent();

            mentorID = id;
        }
        private void LoadSessions()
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
            StudentID,
            Topic,
            Duration,
            SessionDate

        FROM Sessions

        WHERE MentorID = @id

        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

                cmd.Parameters
                .AddWithValue(
                    "@id",
                    mentorID);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgvSessions.DataSource =
                    dt;


                dgvSessions.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvSessions.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dgvSessions.ColumnHeadersDefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;


                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void SessionHistoryForm_Load(object sender, EventArgs e)
        {
            LoadSessions();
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
