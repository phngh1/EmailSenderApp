namespace EmailSenderApp
{
    partial class frmLogin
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
            txtEmail = new TextBox();
            lbEmail = new Label();
            lbAppPassword = new Label();
            txtAppPassword = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(195, 141);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(520, 27);
            txtEmail.TabIndex = 0;
            // 
            // lbEmail
            // 
            lbEmail.AutoSize = true;
            lbEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbEmail.Location = new Point(35, 141);
            lbEmail.Name = "lbEmail";
            lbEmail.Size = new Size(69, 28);
            lbEmail.TabIndex = 1;
            lbEmail.Text = "Email:";
            // 
            // lbAppPassword
            // 
            lbAppPassword.AutoSize = true;
            lbAppPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbAppPassword.Location = new Point(35, 198);
            lbAppPassword.Name = "lbAppPassword";
            lbAppPassword.Size = new Size(150, 28);
            lbAppPassword.TabIndex = 2;
            lbAppPassword.Text = "App password:";
            // 
            // txtAppPassword
            // 
            txtAppPassword.Location = new Point(195, 202);
            txtAppPassword.Name = "txtAppPassword";
            txtAppPassword.Size = new Size(520, 27);
            txtAppPassword.TabIndex = 3;
            txtAppPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(313, 254);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(140, 59);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogin);
            Controls.Add(txtAppPassword);
            Controls.Add(lbAppPassword);
            Controls.Add(lbEmail);
            Controls.Add(txtEmail);
            Name = "frmLogin";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtEmail;
        private Label lbEmail;
        private Label lbAppPassword;
        private TextBox txtAppPassword;
        private Button btnLogin;
    }
}