using MentorMatch.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MentorMatch.Forms
{
    public partial class StudentRegisterForm : Form
    {
        public StudentRegisterForm()
        {
            InitializeComponent();
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            new MainMenuForm().Show();
            this.Hide();
        }

        private void btnregister_Click(object sender, EventArgs e)
        {
            try
            {
                // Empty field check

                if (string.IsNullOrWhiteSpace(
                    txtStudentID.Text)
                    ||

                   string.IsNullOrWhiteSpace(
                    txtName.Text)
                    ||

                   string.IsNullOrWhiteSpace(
                    txtDepartment.Text)
                    ||

                   string.IsNullOrWhiteSpace(
                    txtSemester.Text)
                    ||

                   string.IsNullOrWhiteSpace(
                    txtPassword.Text)
                    ||

                   string.IsNullOrWhiteSpace(
                    txtConfirmPassword.Text))
                {
                    MessageBox.Show(
                        "Please fill all fields!");

                    return;
                }


                // Password match check

                if (txtPassword.Text !=
                   txtConfirmPassword.Text)
                {
                    MessageBox.Show(
                        "Passwords do not match!");

                    return;
                }


                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();


                // Duplicate Student ID check

                string checkQuery = @"

        SELECT COUNT(*)

        FROM Students

        WHERE StudentID=@id

        ";

                SqlCommand checkCmd =
                    new SqlCommand(
                        checkQuery, con);

                checkCmd.Parameters
                .AddWithValue(
                    "@id",
                    txtStudentID.Text);

                int count =
                    (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show(
                        "Student ID already exists!");

                    con.Close();

                    return;
                }


                // Insert query

                string query = @"

        INSERT INTO Students
        (
            StudentID,
            FullName,
            Department,
            Semester,
            Password
        )

        VALUES
        (
            @id,
            @name,
            @dept,
            @sem,
            @pass
        )

        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

                cmd.Parameters
                .AddWithValue(
                    "@id",
                    txtStudentID.Text);

                cmd.Parameters
                .AddWithValue(
                    "@name",
                    txtName.Text);

                cmd.Parameters
                .AddWithValue(
                    "@dept",
                    txtDepartment.Text);

                cmd.Parameters
                .AddWithValue(
                    "@sem",
                    txtSemester.Text);

                cmd.Parameters
                .AddWithValue(
                    "@pass",
                    txtPassword.Text);


                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Registration Successful!");

                con.Close();


                // Optional clear fields

                txtStudentID.Clear();
                txtName.Clear();
                txtDepartment.Clear();
                txtSemester.Clear();
                txtPassword.Clear();
                txtConfirmPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }

        }

        private void StudentRegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
