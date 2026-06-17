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
    public partial class MyJuniorsForm : Form
    {
        private string mentorID;
        public MyJuniorsForm(
     string id)
        {
            InitializeComponent();

            mentorID = id;
        }
        private void LoadJuniors()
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
                    s.StudentID,
                    s.FullName,
                    s.Department,
                    s.Semester

                FROM Students s

                INNER JOIN MentorshipRequests m
                ON s.StudentID = m.StudentID

                WHERE m.MentorID = @id
                AND m.Status = 'Accepted'   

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

                dgvJuniors.DataSource =
                    dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void MyJuniorsForm_Load(object sender, EventArgs e)
        {
        LoadJuniors();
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
