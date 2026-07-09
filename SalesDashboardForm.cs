using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using MySql.Data.MySqlClient;

namespace CarShopGUI
{
    public partial class SalesDashboardForm : Form
    {
        string connectionString =
"server=mainline.proxy.rlwy.net;port=38967;database=railway;user=root;password=UBafYyLJomCVDbrDtMQxXUqsqeeoAKAp;";
        public void LoadChart()
        {
            chart1.Series.Clear();

            Series series = new Series("Sales");

            series.ChartType = SeriesChartType.Column;

            chart1.Series.Add(series);

            using (MySqlConnection conn =
                   new MySqlConnection(connectionString))
            {
                conn.Open();

                string query =
                @"SELECT MONTH(SaleDate) AS Month,
                 SUM(TotalPrice) AS TotalSales
          FROM Sales
          GROUP BY MONTH(SaleDate)
          ORDER BY Month";

                MySqlCommand cmd =
                    new MySqlCommand(query, conn);

                MySqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    string month =
                        reader["Month"].ToString();

                    decimal total =
                        Convert.ToDecimal(reader["TotalSales"]);

                    chart1.Series["Sales"]
                          .Points.AddXY(month, total);
                }
            }
        }
        public SalesDashboardForm()
        {
            InitializeComponent();
            
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SalesDashboardForm_Load(object sender, EventArgs e)
        {
            LoadSales();
            LoadChart();
            LoadDashboardStats();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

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

                dataGridView1.DataSource = table;
            }
        }
        public void LoadDashboardStats()
        {
            using (MySqlConnection conn =
                   new MySqlConnection(connectionString))
            {
                conn.Open();

                // TOTAL SALES REVENUE
                string revenueQuery =
                    "SELECT IFNULL(SUM(TotalPrice),0) FROM Sales";

                MySqlCommand revenueCmd =
                    new MySqlCommand(revenueQuery, conn);

                decimal revenue =
                    Convert.ToDecimal(revenueCmd.ExecuteScalar());

                label9.Text = "₹" + revenue.ToString();



                // TOTAL CARS SOLD
                string carsQuery =
                    "SELECT IFNULL(SUM(Quantity),0) FROM Sales";

                MySqlCommand carsCmd =
                    new MySqlCommand(carsQuery, conn);

                int carsSold =
                    Convert.ToInt32(carsCmd.ExecuteScalar());

                label5.Text = carsSold.ToString();



                // AVERAGE SALES
                string avgQuery =
                    "SELECT IFNULL(AVG(TotalPrice),0) FROM Sales";

                MySqlCommand avgCmd =
                    new MySqlCommand(avgQuery, conn);

                decimal avgSales =
                    Convert.ToDecimal(avgCmd.ExecuteScalar());

                label3.Text = "₹" + avgSales.ToString("0.00");



                // BEST MONTH
                string bestMonthQuery =
                @"SELECT MONTH(SaleDate)
          FROM Sales
          GROUP BY MONTH(SaleDate)
          ORDER BY SUM(TotalPrice) DESC
          LIMIT 1";

                MySqlCommand bestCmd =
                    new MySqlCommand(bestMonthQuery, conn);

                object result = bestCmd.ExecuteScalar();

                if (result != null)
                {
                    int monthNumber =
                        Convert.ToInt32(result);

                    string bestMonth =
                        System.Globalization.CultureInfo
                        .CurrentCulture
                        .DateTimeFormat
                        .GetMonthName(monthNumber);

                    label7.Text = bestMonth;
                }
                else
                {
                    label7.Text = "No Data";
                }
            }
        }
    }
}
