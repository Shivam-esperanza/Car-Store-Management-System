namespace CarShopGUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            button5 = new Button();
            button4 = new Button();
            label6 = new Label();
            txt_stock = new TextBox();
            btn_Update = new Button();
            button1 = new Button();
            txt_price = new TextBox();
            txt_model = new TextBox();
            txt_make = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btn_remove = new Button();
            groupBox2 = new GroupBox();
            lst_inventory = new ListBox();
            button2 = new Button();
            lst_cart = new ListBox();
            btn_checkout = new Button();
            button3 = new Button();
            groupBox3 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button5);
            groupBox1.Controls.Add(button4);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txt_stock);
            groupBox1.Controls.Add(btn_Update);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(txt_price);
            groupBox1.Controls.Add(txt_model);
            groupBox1.Controls.Add(txt_make);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Left;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(224, 503);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Create a Car";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // button5
            // 
            button5.Location = new Point(47, 352);
            button5.Name = "button5";
            button5.Size = new Size(94, 29);
            button5.TabIndex = 14;
            button5.Text = "Sales";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Location = new Point(47, 247);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 13;
            button4.Text = "Compare";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(19, 137);
            label6.Name = "label6";
            label6.Size = new Size(72, 20);
            label6.TabIndex = 12;
            label6.Text = "Quantity :";
            label6.Click += label6_Click;
            // 
            // txt_stock
            // 
            txt_stock.Location = new Point(93, 134);
            txt_stock.Name = "txt_stock";
            txt_stock.Size = new Size(125, 27);
            txt_stock.TabIndex = 11;
            txt_stock.TextChanged += quantity_TextChanged;
            // 
            // btn_Update
            // 
            btn_Update.Location = new Point(47, 317);
            btn_Update.Name = "btn_Update";
            btn_Update.Size = new Size(94, 29);
            btn_Update.TabIndex = 8;
            btn_Update.Text = "Update";
            btn_Update.UseVisualStyleBackColor = true;
            btn_Update.Click += btn_Update_Click;
            // 
            // button1
            // 
            button1.Location = new Point(47, 282);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 6;
            button1.Text = "Create";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txt_price
            // 
            txt_price.Location = new Point(93, 101);
            txt_price.Name = "txt_price";
            txt_price.Size = new Size(125, 27);
            txt_price.TabIndex = 5;
            txt_price.TextChanged += txt_price_TextChanged;
            // 
            // txt_model
            // 
            txt_model.Location = new Point(93, 68);
            txt_model.Name = "txt_model";
            txt_model.Size = new Size(125, 27);
            txt_model.TabIndex = 4;
            txt_model.TextChanged += textBox2_TextChanged;
            // 
            // txt_make
            // 
            txt_make.Location = new Point(93, 35);
            txt_make.Name = "txt_make";
            txt_make.Size = new Size(125, 27);
            txt_make.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 104);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 2;
            label3.Text = "Price :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 71);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 1;
            label2.Text = "Model:";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 38);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 0;
            label1.Text = "Make :";
            label1.Click += label1_Click;
            // 
            // btn_remove
            // 
            btn_remove.Location = new Point(79, 374);
            btn_remove.Name = "btn_remove";
            btn_remove.Size = new Size(94, 29);
            btn_remove.TabIndex = 7;
            btn_remove.Text = "Remove Car";
            btn_remove.UseVisualStyleBackColor = true;
            btn_remove.Click += button3_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lst_inventory);
            groupBox2.Controls.Add(btn_remove);
            groupBox2.Controls.Add(button2);
            groupBox2.Location = new Point(230, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(468, 482);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Car Inventory:";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // lst_inventory
            // 
            lst_inventory.FormattingEnabled = true;
            lst_inventory.Location = new Point(0, 26);
            lst_inventory.Name = "lst_inventory";
            lst_inventory.Size = new Size(397, 224);
            lst_inventory.TabIndex = 0;
            lst_inventory.SelectedIndexChanged += lst_inventory_SelectedIndexChanged;
            // 
            // button2
            // 
            button2.Location = new Point(262, 374);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 2;
            button2.Text = "Add to Cart";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // lst_cart
            // 
            lst_cart.AccessibleDescription = "";
            lst_cart.AccessibleName = "";
            lst_cart.FormattingEnabled = true;
            lst_cart.Location = new Point(6, 26);
            lst_cart.Name = "lst_cart";
            lst_cart.Size = new Size(339, 224);
            lst_cart.TabIndex = 3;
            lst_cart.Tag = "";
            lst_cart.SelectedIndexChanged += lst_cart_SelectedIndexChanged;
            // 
            // btn_checkout
            // 
            btn_checkout.Location = new Point(224, 308);
            btn_checkout.Name = "btn_checkout";
            btn_checkout.Size = new Size(94, 29);
            btn_checkout.TabIndex = 4;
            btn_checkout.Text = "Checkout";
            btn_checkout.UseVisualStyleBackColor = true;
            btn_checkout.Click += btn_checkout_Click;
            // 
            // button3
            // 
            button3.Location = new Point(50, 308);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 8;
            button3.Text = "Remove";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click_1;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button3);
            groupBox3.Controls.Add(lst_cart);
            groupBox3.Controls.Add(btn_checkout);
            groupBox3.Location = new Point(704, 9);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(351, 476);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            groupBox3.Text = "Shopping List";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1062, 503);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private Label label3;
        private Label label2;
        private TextBox txt_price;
        private TextBox txt_model;
        private TextBox txt_make;
        private Button button1;
        private GroupBox groupBox2;
        private ListBox lst_inventory;
        private Button button2;
        private ListBox lst_cart;
        private Button btn_checkout;
        private Button btn_remove;
        private Button btn_Update;
        private TextBox txt_stock;
        private Label label6;
        private Button button3;
        private GroupBox groupBox3;
        private Button button5;
        private Button button4;
    }
}
