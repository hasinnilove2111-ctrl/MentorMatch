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
    public partial class ViewMentorsForm : Form
    {
        public ViewMentorsForm()
        {
            InitializeComponent();
        }
        private void LoadMentors()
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
            FullName,
            Department,
            Subjects,
            Availability,
            IsApproved

        FROM Mentors

        ";

                SqlDataAdapter da =
                    new SqlDataAdapter(
                        query, con);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgvMentors.DataSource =
                    dt;


                dgvMentors.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvMentors.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dgvMentors.ColumnHeadersDefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;


                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void ViewMentorsForm_Load(object sender, EventArgs e)
        {
            LoadMentors();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            try
            {
                string mentorID =
                dgvMentors.SelectedRows[0]
                .Cells["MentorID"]
                .Value.ToString();

                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();

                string query = @"

        UPDATE Mentors

        SET IsApproved = 1

        WHERE MentorID = @id

        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

                cmd.Parameters
                .AddWithValue(
                    "@id",
                    mentorID);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Mentor Approved!");

                con.Close();

                LoadMentors();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string mentorID =
                dgvMentors.SelectedRows[0]
                .Cells["MentorID"]
                .Value.ToString();

                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();

                string query = @"

        DELETE FROM Mentors

        WHERE MentorID = @id

        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

                cmd.Parameters
                .AddWithValue(
                    "@id",
                    mentorID);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Mentor Deleted!");

                con.Close();

                LoadMentors();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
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
