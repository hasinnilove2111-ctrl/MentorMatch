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
    public partial class MentorRatingsForm : Form
    {
        private string mentorID;
        public MentorRatingsForm(
              string id)
        {
            InitializeComponent();

            mentorID = id;
        }
        private void LoadRatings()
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
            Rating,
            Feedback

        FROM Ratings

        WHERE MentorID=@id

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

                dgvRatings.DataSource =
                    dt;

                dgvRatings.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvRatings.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dgvRatings.ColumnHeadersDefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void MentorRatingsForm_Load(object sender, EventArgs e)
        {
            LoadRatings();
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
