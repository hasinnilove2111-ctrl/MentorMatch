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
    public partial class LogSessionForm : Form
    {
        private string mentorID;
        public LogSessionForm(
             string id)
        {
            InitializeComponent();

            mentorID = id;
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

                string query =
                "SELECT s.StudentID, " +
                "s.FullName " +

                "FROM Students s " +

                "INNER JOIN " +
                "MentorshipRequests m " +

                "ON s.StudentID = " +
                "m.StudentID " +

                "WHERE m.MentorID=@id " +

                "AND m.Status='Accepted'";

                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

                cmd.Parameters
                .AddWithValue(
                    "@id",
                    mentorID);

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    cmbStudents.Items.Add(

                        reader["StudentID"]
                        .ToString()

                        + " | " +

                        reader["FullName"]
                        .ToString()
                    );
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }
        private void LogSessionForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MentorDashboardForm dashboard =
         new MentorDashboardForm(
             mentorID);

            dashboard.Show();

            this.Hide();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();

                string query =
                "INSERT INTO Sessions " +
                "(MentorID,StudentID," +
                "Topic,Duration," +
                "SessionDate) " +

                "VALUES " +

                "(@mentor,@student," +
                "@topic,@duration," +
                "@date)";

                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

                cmd.Parameters
                .AddWithValue(
                    "@mentor",
                    mentorID);

                cmd.Parameters
                .AddWithValue(
                    "@student",
                    cmbStudents.Text
                   .Split('|')[0]
                   .Trim()
                   
                 );

                cmd.Parameters
                .AddWithValue(
                    "@topic",
                    txtTopic.Text);

                cmd.Parameters
                .AddWithValue(
                    "@duration",
                    txtDuration.Text);

                cmd.Parameters
                .AddWithValue(
                    "@date",
                    txtDate.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Session Saved!"
                );

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }
    }
}
