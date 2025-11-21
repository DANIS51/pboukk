namespace Project_danis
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            label1 = new Label();
            label2 = new Label();
            textUsername = new Guna.UI2.WinForms.Guna2TextBox();
            textPassword = new Guna.UI2.WinForms.Guna2TextBox();
            Login = new Guna.UI2.WinForms.Guna2GradientTileButton();
            guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)guna2PictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(654, 297);
            label1.Name = "label1";
            label1.Size = new Size(108, 15);
            label1.TabIndex = 0;
            label1.Text = "Masukan Password";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(651, 244);
            label2.Name = "label2";
            label2.Size = new Size(111, 15);
            label2.TabIndex = 4;
            label2.Text = "Masukan Username";
            // 
            // textUsername
            // 
            textUsername.CustomizableEdges = customizableEdges1;
            textUsername.DefaultText = "";
            textUsername.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            textUsername.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            textUsername.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            textUsername.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            textUsername.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            textUsername.Font = new Font("Segoe UI", 9F);
            textUsername.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            textUsername.Location = new Point(651, 262);
            textUsername.Name = "textUsername";
            textUsername.PlaceholderText = "";
            textUsername.SelectedText = "";
            textUsername.ShadowDecoration.CustomizableEdges = customizableEdges2;
            textUsername.Size = new Size(260, 32);
            textUsername.TabIndex = 6;
            // 
            // textPassword
            // 
            textPassword.CustomizableEdges = customizableEdges3;
            textPassword.DefaultText = "";
            textPassword.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            textPassword.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            textPassword.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            textPassword.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            textPassword.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            textPassword.Font = new Font("Segoe UI", 9F);
            textPassword.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            textPassword.Location = new Point(651, 315);
            textPassword.Name = "textPassword";
            textPassword.PlaceholderText = "";
            textPassword.SelectedText = "";
            textPassword.ShadowDecoration.CustomizableEdges = customizableEdges4;
            textPassword.Size = new Size(260, 35);
            textPassword.TabIndex = 7;
            // 
            // Login
            // 
            Login.CustomizableEdges = customizableEdges5;
            Login.DisabledState.BorderColor = Color.DarkGray;
            Login.DisabledState.CustomBorderColor = Color.DarkGray;
            Login.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            Login.DisabledState.FillColor2 = Color.FromArgb(169, 169, 169);
            Login.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            Login.Font = new Font("Segoe UI", 9F);
            Login.ForeColor = Color.White;
            Login.Location = new Point(654, 356);
            Login.Name = "Login";
            Login.ShadowDecoration.CustomizableEdges = customizableEdges6;
            Login.Size = new Size(81, 30);
            Login.TabIndex = 8;
            Login.Text = "Login";
            Login.Click += Login_Click;
            // 
            // guna2PictureBox1
            // 
            guna2PictureBox1.CustomizableEdges = customizableEdges7;
            guna2PictureBox1.Image = Properties.Resources.gambar3_removebg_preview;
            guna2PictureBox1.ImageRotate = 0F;
            guna2PictureBox1.Location = new Point(64, 141);
            guna2PictureBox1.Name = "guna2PictureBox1";
            guna2PictureBox1.ShadowDecoration.CustomizableEdges = customizableEdges8;
            guna2PictureBox1.Size = new Size(570, 348);
            guna2PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            guna2PictureBox1.TabIndex = 10;
            guna2PictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(991, 615);
            Controls.Add(guna2PictureBox1);
            Controls.Add(Login);
            Controls.Add(textPassword);
            Controls.Add(textUsername);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)guna2PictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Guna.UI2.WinForms.Guna2TextBox textUsername;
        private Guna.UI2.WinForms.Guna2TextBox textPassword;
        private Guna.UI2.WinForms.Guna2GradientTileButton Login;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
    }
}
