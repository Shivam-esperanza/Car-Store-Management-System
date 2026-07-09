using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Web;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace CarShopGUI
{
    public partial class AddUserForm : Form
    {
        string connectionString = "server=mainline.proxy.rlwy.net;port=38967;database=railway;user=root;password=UBafYyLJomCVDbrDtMQxXUqsqeeoAKAp;";
        public AddUserForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            txtAdminPassword.UseSystemPasswordChar = true;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            txtNewPassword.UseSystemPasswordChar = true;
        }
private void btnCreateUser_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Button Works");
            string adminPassword = txtAdminPassword.Text;
            string newUsername = txtNewUsername.Text;
            string newPassword = txtNewPassword.Text;

            if (string.IsNullOrWhiteSpace(newUsername) ||
                string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            // Check admin password
            if (adminPassword != "admin123")
            {
                MessageBox.Show("Incorrect Admin Password");
                return;
            }

            try
            {
                using (MySqlConnection conn =
                       new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if username already exists
                    string checkQuery =
                        "SELECT COUNT(*) FROM Users WHERE Username=@username";

                    MySqlCommand checkCmd =
                        new MySqlCommand(checkQuery, conn);

                    checkCmd.Parameters.AddWithValue("@username", newUsername);

                    int exists =
                        Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (exists > 0)
                    {
                        MessageBox.Show("Username already exists");
                        return;
                    }

                    string query =
                    "INSERT INTO Users (Username, Password, Role) VALUES (@username, @password, @role)";

                    MySqlCommand cmd =
                        new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@username", newUsername);
                    cmd.Parameters.AddWithValue("@password", newPassword);
                    cmd.Parameters.AddWithValue("@role", "User");

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("User Added Successfully");

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    
    
    
}
