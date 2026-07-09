using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CarShopGUI
{
    public partial class SalesForm : Form
    {
        string connectionString = "server=mainline.proxy.rlwy.net;port=38967;database=railway;user=root;password=UBafYyLJomCVDbrDtMQxXUqsqeeoAKAp;";
        public SalesForm()
        {
            InitializeComponent();
        }
        public void LoadSales()
        {
            using (MySqlConnection conn =
                   new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Sales";

                MySqlDataAdapter adapter =
                    new MySqlDataAdapter(query, conn);

                DataTable table = new DataTable();

                adapter.Fill(table);

                dgvSales.DataSource = table;
            }
        }
        private void SalesForm_Load(object sender, EventArgs e)
{
    LoadSales();
}

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
