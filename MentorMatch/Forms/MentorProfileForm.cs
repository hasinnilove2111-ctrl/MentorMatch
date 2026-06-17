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
    public partial class MentorProfileForm : Form
    {
        private string mentorID;
        public MentorProfileForm(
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
                    lblMentorID.Text =
                        "Mentor ID : " +
                        reader["MentorID"]
                        .ToString();

                    lblName.Text =
                        "Name : " +
                        reader["FullName"]
                        .ToString();

                    lblDepartment.Text =
                        "Department : " +
                        reader["Department"]
                        .ToString();

                    lblSubjects.Text =
                        "Subjects : " +
                        reader["Subjects"]
                        .ToString();

                    lblAvailability.Text =
                        "Availability : " +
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
        private void MentorProfileForm_Load(object sender, EventArgs e)
        {
            LoadProfile();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MentorDashboardForm dashboard =
        new MentorDashboardForm(
            mentorID);

            dashboard.Show();

            this.Hide();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditMentorProfileForm edit =
      new EditMentorProfileForm(
          mentorID);

            edit.Show();

            this.Hide();
        }
    }
}
