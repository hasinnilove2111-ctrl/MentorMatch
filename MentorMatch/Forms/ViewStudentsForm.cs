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
    public partial class ViewStudentsForm : Form
    {
        public ViewStudentsForm()
        {
            InitializeComponent();
        }
       
            private void LoadStudents()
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
            FullName,
            Department,
            Semester

        FROM Students

        ";

                SqlDataAdapter da =
                    new SqlDataAdapter(
                        query, con);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgvStudents.DataSource =
                    dt;

                dgvStudents.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvStudents.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dgvStudents.ColumnHeadersDefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        
        }

        private void ViewStudentsForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboardForm admin =
      new AdminDashboardForm();

            admin.Show();

            this.Hide();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string studentID =
                dgvStudents.SelectedRows[0]
                .Cells["StudentID"]
                .Value.ToString();

                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();

                string query = @"

        DELETE FROM Students

        WHERE StudentID = @id

        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

                cmd.Parameters
                .AddWithValue(
                    "@id",
                    studentID);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Student Deleted!");

                con.Close();

                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }
    }


}
