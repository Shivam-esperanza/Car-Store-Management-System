using CarShopGUI;
using MySql.Data.MySqlClient;
namespace CarStoreGUI;

public partial class LoginForms : Form
{
    string connectionString = "server=mainline.proxy.rlwy.net;port=38967;database=railway;user=root;password=UBafYyLJomCVDbrDtMQxXUqsqeeoAKAp;";
    public LoginForms()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {

    }

    private void button1_Click(object sender, EventArgs e)
    {
        string username = txtUsername.Text;
        string password = txtPassword.Text;
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Please enter username and password");
            return;
        }

        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            conn.Open();

            string query = "SELECT Role FROM Users WHERE Username=@user AND Password=@pass";

            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@user", username);
            cmd.Parameters.AddWithValue("@pass", password);

            object result = cmd.ExecuteScalar();

            if (result != null)
            {

                string UserRole = result.ToString();
                MessageBox.Show("Login Successful! UserRole: " + UserRole);
                Form1 shop = new Form1();
                try
                {
                    shop.SetRole(UserRole);
                    shop.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Invalid username or password");
            }
        }
    }

    private void button2_Click(object sender, EventArgs e)
    {
        AddUserForm form = new AddUserForm();
        form.ShowDialog();

    }
}
