namespace CarStoreGUI;

partial class LoginForms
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
        label1 = new Label();
        txtUsername = new TextBox();
        label2 = new Label();
        txtPassword = new TextBox();
        button1 = new Button();
        button2 = new Button();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.BackColor = SystemColors.ButtonHighlight;
        label1.Location = new Point(127, 49);
        label1.Name = "label1";
        label1.Size = new Size(82, 20);
        label1.TabIndex = 0;
        label1.Text = "Username :";
        // 
        // txtUsername
        // 
        txtUsername.BackColor = SystemColors.Window;
        txtUsername.ForeColor = SystemColors.HotTrack;
        txtUsername.Location = new Point(239, 49);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(125, 27);
        txtUsername.TabIndex = 1;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.BackColor = SystemColors.ButtonHighlight;
        label2.Location = new Point(127, 102);
        label2.Name = "label2";
        label2.Size = new Size(77, 20);
        label2.TabIndex = 2;
        label2.Text = "Password :";
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(239, 95);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(125, 27);
        txtPassword.TabIndex = 3;
        // 
        // button1
        // 
        button1.Location = new Point(165, 156);
        button1.Name = "button1";
        button1.Size = new Size(94, 29);
        button1.TabIndex = 4;
        button1.Text = "Login";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // button2
        // 
        button2.Location = new Point(148, 211);
        button2.Name = "button2";
        button2.Size = new Size(129, 29);
        button2.TabIndex = 5;
        button2.Text = "Add New User";
        button2.UseVisualStyleBackColor = true;
        button2.Click += button2_Click;
        // 
        // LoginForms
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Info;
        ClientSize = new Size(460, 290);
        Controls.Add(button2);
        Controls.Add(button1);
        Controls.Add(txtPassword);
        Controls.Add(label2);
        Controls.Add(txtUsername);
        Controls.Add(label1);
        Name = "LoginForms";
        Text = "Form1";
        Load += Form1_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label label1;
    private TextBox txtUsername;
    private Label label2;
    private TextBox txtPassword;
    private Button button1;
    private Button button2;
}
