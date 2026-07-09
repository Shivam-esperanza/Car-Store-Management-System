namespace CarShopGUI
{
    partial class AddUserForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtAdminPassword = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNewPassword = new TextBox();
            txtNewUsername = new TextBox();
            btnCreateUser = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(70, 20);
            label1.TabIndex = 0;
            label1.Text = "lblAdmin";
            // 
            // txtAdminPassword
            // 
            txtAdminPassword.Location = new Point(374, 70);
            txtAdminPassword.Name = "txtAdminPassword";
            txtAdminPassword.Size = new Size(136, 27);
            txtAdminPassword.TabIndex = 1;
            txtAdminPassword.Text = "TxtAdminPassword";
            txtAdminPassword.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(206, 77);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 2;
            label2.Text = "labellblAdmin";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(214, 128);
            label3.Name = "label3";
            label3.Size = new Size(92, 20);
            label3.TabIndex = 3;
            label3.Text = "lblUsername";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(214, 183);
            label4.Name = "label4";
            label4.Size = new Size(87, 20);
            label4.TabIndex = 4;
            label4.Text = "lblPassword";
            // 
            // txtNewPassword
            // 
            txtNewPassword.Location = new Point(374, 176);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(136, 27);
            txtNewPassword.TabIndex = 5;
            txtNewPassword.Text = "txtNewPassword";
            txtNewPassword.TextChanged += textBox2_TextChanged;
            // 
            // txtNewUsername
            // 
            txtNewUsername.Location = new Point(374, 121);
            txtNewUsername.Name = "txtNewUsername";
            txtNewUsername.Size = new Size(136, 27);
            txtNewUsername.TabIndex = 6;
            txtNewUsername.Text = "TxtNewUsername";
            // 
            // btnCreateUser
            // 
            btnCreateUser.Location = new Point(300, 318);
            btnCreateUser.Name = "btnCreateUser";
            btnCreateUser.Size = new Size(94, 29);
            btnCreateUser.TabIndex = 7;
            btnCreateUser.Text = "Create User";
            btnCreateUser.UseVisualStyleBackColor = true;
            btnCreateUser.Click += btnCreateUser_Click;
            // 
            // AddUserForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(577, 450);
            Controls.Add(btnCreateUser);
            Controls.Add(txtNewUsername);
            Controls.Add(txtNewPassword);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtAdminPassword);
            Controls.Add(label1);
            Name = "AddUserForm";
            Text = "AddUserForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtAdminPassword;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNewPassword;
        private TextBox txtNewUsername;
        private Button btnCreateUser;
    }
}