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
    public partial class MentorRegisterForm : Form
    {
        public MentorRegisterForm()
        {
            InitializeComponent();
        }

        private void btnregister_Click(
     object sender,
     EventArgs e)
        {
            // Password match check

            if (txtPassword.Text !=
               txtConfirmPassword.Text)
            {
                MessageBox.Show(
                    "Passwords do not match!"
                );

                return;
            }


            // Empty field check

            if (string.IsNullOrWhiteSpace(
                txtName.Text)
                ||
                string.IsNullOrWhiteSpace(
                txtStudentID.Text)
                ||

               string.IsNullOrWhiteSpace(
                txtDepartment.Text)
                ||

               string.IsNullOrWhiteSpace(
                txtSubjects.Text)
                ||

               string.IsNullOrWhiteSpace(
                txtAvailability.Text)
                ||

               string.IsNullOrWhiteSpace(
                txtPassword.Text)
                ||

               string.IsNullOrWhiteSpace(
                txtConfirmPassword.Text))
            {
                MessageBox.Show(
                    "Please fill all fields!"
                );

                return;
            }

            try
            {
                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();


                // Duplicate mentor check

                string checkQuery = @"

                SELECT COUNT(*)

                FROM Mentors

                WHERE StudentID=@sid

                ";

                SqlCommand checkCmd =
                    new SqlCommand(
                        checkQuery, con);

                checkCmd.Parameters
                .AddWithValue(
                    "@sid",
                    txtStudentID.Text);

                int count =
                    (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show(
                        "You already applied as mentor!"
                    );

                    con.Close();

                    return;
                }


                // Insert query

                string query =
                "INSERT INTO Mentors " +
                "(StudentID,FullName," +
                "Department,Subjects," +
                "Availability,Password," +
                "IsApproved) " +
                "VALUES " +
                "(@sid,@name,@dept," +
                "@sub,@avail,@pass," +
                "@approve)";

                SqlCommand cmd =
                    new SqlCommand(query, con);
                cmd.Parameters.AddWithValue(
                    "@sid",
                    txtStudentID.Text);

                cmd.Parameters.AddWithValue(
                    "@name",
                    txtName.Text);

                cmd.Parameters.AddWithValue(
                    "@dept",
                    txtDepartment.Text);

                cmd.Parameters.AddWithValue(
                    "@sub",
                    txtSubjects.Text);

                cmd.Parameters.AddWithValue(
                    "@avail",
                    txtAvailability.Text);

                cmd.Parameters.AddWithValue(
                    "@pass",
                    txtPassword.Text);

                cmd.Parameters.AddWithValue(
                    "@approve",
                    0);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Application Submitted!\n" +
                    "Wait for admin approval."
                );

                con.Close();


                // Optional clear fields

                txtName.Clear();
                txtDepartment.Clear();
                txtSubjects.Clear();
                txtAvailability.Clear();
                txtPassword.Clear();
                txtConfirmPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            new MainMenuForm().Show();
            this.Hide();
        }

        private void MentorRegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}
