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
    public partial class EditMentorProfileForm : Form
    {
        private string mentorID;
        public EditMentorProfileForm(
                   string id)
        {
            InitializeComponent();

            mentorID = id;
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

        FROM Mentors

        WHERE MentorID=@id

        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

                cmd.Parameters
                .AddWithValue(
                    "@id",
                    mentorID);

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

                    txtSubjects.Text =
                        reader["Subjects"]
                        .ToString();

                    txtAvailability.Text =
                        reader["Availability"]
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
        private void EditMentorProfileForm_Load(object sender, EventArgs e)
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

        UPDATE Mentors

        SET
            FullName=@name,
            Department=@dept,
            Subjects=@sub,
            Availability=@avail,
            Password=@pass

        WHERE MentorID=@id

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
                    "@sub",
                    txtSubjects.Text);

                cmd.Parameters
                .AddWithValue(
                    "@avail",
                    txtAvailability.Text);

                cmd.Parameters
                .AddWithValue(
                    "@pass",
                    txtNewPassword.Text);

                cmd.Parameters
                .AddWithValue(
                    "@id",
                    mentorID);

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
            MentorProfileForm profile =
       new MentorProfileForm(
           mentorID);

            profile.Show();

            this.Hide();
        }
    }
}
