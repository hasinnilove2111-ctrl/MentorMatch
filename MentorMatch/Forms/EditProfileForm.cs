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
    public partial class EditProfileForm : Form
    {
        private string studentID;
        public EditProfileForm(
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
                    txtName.Text =
                        reader["FullName"]
                        .ToString();

                    txtDepartment.Text =
                        reader["Department"]
                        .ToString();

                    txtSemester.Text =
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

        private void EditProfileForm_Load(object sender, EventArgs e)
        {
            LoadProfile();
        }

        private void btnregister_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(
                     txtNewPassword.Text)
                     ||

                    string.IsNullOrWhiteSpace(
                     txtConfirmPassword.Text))
                {
                    MessageBox.Show(
                        "Password fields cannot be empty!");

                    return;
                }

                if (txtNewPassword.Text !=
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

                string query = @"

        UPDATE Students

        SET
            FullName=@name,
            Department=@dept,
            Semester=@sem,
            Password=@pass

        WHERE StudentID=@id

        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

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
                    txtNewPassword.Text);

                cmd.Parameters
                .AddWithValue(
                    "@id",
                    studentID);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Profile Updated!");

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            MyProfileForm profile =
       new MyProfileForm(
           studentID);

            profile.Show();

            this.Hide();
        }
    }
}
