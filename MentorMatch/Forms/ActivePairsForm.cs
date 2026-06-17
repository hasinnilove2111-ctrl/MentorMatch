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
    public partial class ActivePairsForm : Form
    {
        public ActivePairsForm()
        {
            InitializeComponent();
        }
        private void LoadPairs()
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
            StudentID,
            Status

        FROM MentorshipRequests

        WHERE Status='Accepted'

        ";

                SqlDataAdapter da =
                    new SqlDataAdapter(
                        query, con);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgvPairs.DataSource =
                    dt;

                dgvPairs.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvPairs.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dgvPairs.ColumnHeadersDefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void ActivePairsForm_Load(object sender, EventArgs e)
        {
            LoadPairs();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboardForm admin =
        new AdminDashboardForm();

            admin.Show();

            this.Hide();
        }

        private void dgvPairs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
