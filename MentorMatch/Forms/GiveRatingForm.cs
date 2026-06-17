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
    public partial class GiveRatingForm : Form
    {
        private string studentID;
        public GiveRatingForm(
    string id)
        {
            InitializeComponent();

            studentID = id;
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

        SELECT DISTINCT
            MentorID

        FROM MentorshipRequests

        WHERE StudentID = @id
        AND Status = 'Accepted'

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

                while (reader.Read())
                {
                    cmbMentors.Items.Add(
                        reader["MentorID"]
                        .ToString());
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void txtFeedback_TextChanged(object sender, EventArgs e)
        {

        }

        private void GiveRatingForm_Load(object sender, EventArgs e)
        {
            LoadMentors();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();

                string query = @"

        INSERT INTO Ratings
        (
            StudentID,
            MentorID,
            Rating,
            Feedback
        )

        VALUES
        (
            @student,
            @mentor,
            @rating,
            @feedback
        )

        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

                cmd.Parameters
                .AddWithValue(
                    "@student",
                    studentID);

                cmd.Parameters
                .AddWithValue(
                    "@mentor",
                    cmbMentors.Text);

                cmd.Parameters
                .AddWithValue(
                    "@rating",
                    cmbRating.Text);

                cmd.Parameters
                .AddWithValue(
                    "@feedback",
                    txtFeedback.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Feedback Submitted!");

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            StudentDashboardForm dashboard =
       new StudentDashboardForm(
           studentID);

            dashboard.Show();

            this.Hide();

        }
    }
}
