
using CarClassLibrary;
using MySql.Data.MySqlClient;
using System.Threading.Tasks.Dataflow;

namespace CarShopGUI;

public partial class Form1 : Form
{
    Store myStore = new Store();
    BindingSource carInventoryBindingSource = new BindingSource();
    BindingSource cartBindingSource = new BindingSource();
    public Form1()
    {
        InitializeComponent();
    }

    private void groupBox1_Enter(object sender, EventArgs e)
    {

    }

    private void Form1_Load(object sender, EventArgs e)
    {
        myStore.LoadCarsFromDatabase();

        carInventoryBindingSource.DataSource = myStore.CarList;
        cartBindingSource.DataSource = myStore.ShoppingList;

        lst_inventory.DataSource = carInventoryBindingSource;
        lst_cart.DataSource = cartBindingSource;

        lst_inventory.ClearSelected();
        lst_cart.ClearSelected();
        txt_make.Clear();
        txt_model.Clear();
        txt_price.Clear();
        txt_stock.Clear();

    }

    private void label1_Click(object sender, EventArgs e)
    {

    }

    private void textBox2_TextChanged(object sender, EventArgs e)
    {

    }

    private void button1_Click(object sender, EventArgs e)
    {
        string make = txt_make.Text.Trim();
        string model = txt_model.Text.Trim();
        if (string.IsNullOrWhiteSpace(make) || string.IsNullOrWhiteSpace(model))
        {
            MessageBox.Show("Make and Model cannot be empty");
            return;
        }
        if (!int.TryParse(txt_stock.Text, out int stock))
        {
            MessageBox.Show("Enter valid stock number");
            return;
        }
        if (!decimal.TryParse(txt_price.Text, out decimal price))
        {
            MessageBox.Show("Enter valid price");
            return;
        }
        bool exist = myStore.CarList.Any(c =>
        c.make.Equals(make, StringComparison.OrdinalIgnoreCase) &&
        c.model.Equals(model, StringComparison.OrdinalIgnoreCase));
        if (exist)
        {
            MessageBox.Show("this car already exists in the inventory");
            return;
        }
        Cars c = new Cars(0, txt_make.Text, txt_model.Text, int.Parse(txt_price.Text), int.Parse(txt_stock.Text));
        myStore.AddCarToDatabase(c);
        myStore.CarList.Add(c);
        carInventoryBindingSource.ResetBindings(false);
        txt_make.Clear();
        txt_model.Clear();
        txt_price.Clear();
        MessageBox.Show(c.ToString());
        lst_cart.ClearSelected();
        lst_inventory.ClearSelected();
    }

    private void button2_Click(object sender, EventArgs e)
    {
        Cars? selected = lst_inventory.SelectedItem as Cars;
        if (selected == null)
        {
            MessageBox.Show("Please select a car first");
            return;
        }
        if (selected.quantity <= 0)
        {
            MessageBox.Show("Out of stock");
            return;
        }

        selected.quantity--;

        myStore.updateCar(selected);
        Cars cartCar = new Cars
            (
             selected.id,
             selected.make,
             selected.model,
             selected.price,
    1
            );

        myStore.ShoppingList.Add(cartCar);

        carInventoryBindingSource.ResetBindings(false);
        cartBindingSource.ResetBindings(false);
        cartBindingSource.ResetBindings(false);


    }

    private void lst_cart_SelectedIndexChanged(object sender, EventArgs e)
    {
        button3.Enabled = lst_cart.SelectedItem != null;
    }

    private void btn_checkout_Click(object sender, EventArgs e)
    {
        string message = "";
        foreach (var item in myStore.ShoppingList)
        {
            message += item.ToString() + "\n";
        }
        decimal total = myStore.checkout();
        MessageBox.Show(message + "\nTotal: " + total.ToString("C"));
        lst_inventory.ClearSelected();

        cartBindingSource.ResetBindings(false);


    }

    private void txt_price_TextChanged(object sender, EventArgs e)
    {

    }

    private void button3_Click(object sender, EventArgs e)
    {
        Cars? selected = lst_inventory.SelectedItem as Cars;
        if (selected == null)
        {
            MessageBox.Show("Please select a car first");
            return;
        }
        var confirm = MessageBox.Show(
            "Are you sure you want to delete this car?",
            "confirm delete",
            MessageBoxButtons.YesNo);

        if (confirm == DialogResult.No)
            return;

        myStore.RemoveCarFromDatabase(selected);

        myStore.CarList.Remove(selected);
        carInventoryBindingSource.ResetBindings(false);


    }

    private void lst_inventory_SelectedIndexChanged(object sender, EventArgs e)
    {
        Cars? selected = lst_inventory.SelectedItem as Cars;

        if (selected == null)
        {
            txt_make.Clear();
            txt_model.Clear();
            txt_price.Clear();
            txt_stock.Clear();
            return;
        }

        txt_make.Text = selected.make;
        txt_model.Text = selected.model;
        txt_price.Text = selected.price.ToString();
        txt_stock.Text = selected.quantity.ToString();
    }

    private void btn_Update_Click(object sender, EventArgs e)
    {
        Cars selected = lst_inventory.SelectedItem as Cars;

        if (selected == null)
        {
            MessageBox.Show("Please select a car to update");
            return;
        }

        string make = txt_make.Text.Trim();
        string model = txt_model.Text.Trim();

        if (!decimal.TryParse(txt_price.Text, out decimal price))
        {
            MessageBox.Show("Enter valid price");
            return;
        }

        selected.make = make;
        selected.model = model;
        selected.price = price;

        if (!int.TryParse(txt_stock.Text, out int stock))
        {
            MessageBox.Show("Enter valid stock");
            return;
        }

        selected.quantity = stock;

        myStore.updateCar(selected);

        carInventoryBindingSource.ResetBindings(false);

        MessageBox.Show("Car updated successfully");
        txt_make.Clear();
        txt_model.Clear();
        txt_price.Clear();
        lst_cart.ClearSelected();
    }

    private void label5_Click(object sender, EventArgs e)
    {

    }

    private void quantity_TextChanged(object sender, EventArgs e)
    {

    }

    private void label2_Click(object sender, EventArgs e)
    {

    }

    private void label6_Click(object sender, EventArgs e)
    {

    }

    private void button3_Click_1(object sender, EventArgs e)
    {
        Cars? selected = lst_cart.SelectedItem as Cars;

        if (selected == null)
        {
            MessageBox.Show("Please select a car first");
            return;
        }

        var confirm = MessageBox.Show(
            "Are you sure you want to remove this car from cart?",
            "Confirm Remove",
            MessageBoxButtons.YesNo);

        if (confirm == DialogResult.No)
            return;
        selected.quantity++;
        myStore.updateCar(selected);


        myStore.ShoppingList.Remove(selected);
        cartBindingSource.ResetBindings(false);
        carInventoryBindingSource.ResetBindings(false);

        lst_cart.ClearSelected();
    }
    public void SetRole(string role)
    {
        if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            button1.Enabled = true;
            btn_Update.Enabled = true;
            button3.Enabled = true;
        }
        else
        {
            button1.Enabled = false;
            btn_Update.Enabled = false;
            button3.Enabled = false;
        }
    }

    private void groupBox2_Enter(object sender, EventArgs e)
    {

    }
    private void btnSales_Click(object sender, EventArgs e)
    {
        SalesForm sales = new SalesForm();

        sales.ShowDialog();
    }

    private void button5_Click(object sender, EventArgs e)
    {

        SalesDashboardForm dashboard =
            new SalesDashboardForm();

        dashboard.ShowDialog();
    }

    private void button4_Click(object sender, EventArgs e)
    {
        CompareCarsForm form = new CompareCarsForm();
        form.Show();  
    }
}
