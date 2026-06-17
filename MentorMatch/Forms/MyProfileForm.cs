using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MentorMatch.Data;
using System.Data.SqlClient;

namespace MentorMatch.Forms
{
    public partial class MyProfileForm : Form
    {
        private string studentID;
        public MyProfileForm(
     string id)
        {
            InitializeComponent();

            studentID = id;
        }
        private void LoadProfile()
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

        FROM Students

        WHERE StudentID=@id

        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

                cmd.Parameters
                .AddWithValue(
                    "@id",
                    studentID);

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    lblStudentID.Text =
                        "Student ID : " +
                        reader["StudentID"]
                        .ToString();

                    lblName.Text =
                        "Name : " +
                        reader["FullName"]
                        .ToString();

                    lblDepartment.Text =
                        "Department : " +
                        reader["Department"]
                        .ToString();

                    lblSemester.Text =
                        "Semester : " +
                        reader["Semester"]
                        .ToString();
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void MyProfileForm_Load(object sender, EventArgs e)
        {
            LoadProfile();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            StudentDashboardForm dashboard =
       new StudentDashboardForm(
           studentID);

            dashboard.Show();

            this.Hide();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditProfileForm edit =
        new EditProfileForm(
            studentID);

            edit.Show();

            this.Hide();
        }
    }
}
