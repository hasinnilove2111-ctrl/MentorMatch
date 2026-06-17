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
    public partial class FlagAccountsForm : Form
    {
        public FlagAccountsForm()
        {
            InitializeComponent();
        }
        private void LoadFlags()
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
            UserType,
            UserID,
            Reason

        FROM FlaggedAccounts

        ";

                SqlDataAdapter da =
                    new SqlDataAdapter(
                        query, con);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgvFlags.DataSource =
                    dt;

                dgvFlags.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void txtReason_TextChanged(object sender, EventArgs e)
        {

        }

        private void FlagAccountsForm_Load(object sender, EventArgs e)
        {
            LoadFlags();
        }

        private void btnFlag_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbUserType.Text == ""
                   ||
                   txtUserID.Text == ""
                   ||
                   txtReason.Text == "")
                {
                    MessageBox.Show(
                        "Please fill all fields!");

                    return;
                }

                DatabaseHelper db =
                    new DatabaseHelper();

                SqlConnection con =
                    db.GetConnection();

                con.Open();

                string query = @"

        INSERT INTO FlaggedAccounts
        (
            UserType,
            UserID,
            Reason
        )

        VALUES
        (
            @type,
            @id,
            @reason
        )

        ";

                SqlCommand cmd =
                    new SqlCommand(
                        query, con);

                cmd.Parameters
                .AddWithValue(
                    "@type",
                    cmbUserType.Text);

                cmd.Parameters
                .AddWithValue(
                    "@id",
                    txtUserID.Text);

                cmd.Parameters
                .AddWithValue(
                    "@reason",
                    txtReason.Text);

                cmd.ExecuteNonQuery();


                // Delete flagged account

                string deleteQuery = "";

                if (cmbUserType.Text == "Student")
                {
                    deleteQuery = @"

                    DELETE FROM Students

                    WHERE StudentID=@id

                    ";
                }
                else if (cmbUserType.Text == "Mentor")
                {
                    deleteQuery = @"

                    DELETE FROM Mentors

                    WHERE MentorID=@id

                    ";
                }

                SqlCommand deleteCmd =
                    new SqlCommand(
                        deleteQuery, con);

                deleteCmd.Parameters
                .AddWithValue(
                    "@id",
                    txtUserID.Text);

                deleteCmd.ExecuteNonQuery();


                MessageBox.Show(
                    "Account Flagged & Removed!");

                con.Close();

                LoadFlags();

                txtUserID.Clear();
                txtReason.Clear();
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
