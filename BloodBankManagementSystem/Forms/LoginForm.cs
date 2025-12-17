using System;
using System.Drawing;
using System.Windows.Forms;

namespace BloodBankManagementSystem.Forms
{
    public partial class LoginForm : Form
    {
        private const string VALID_USERNAME = "project";
        private const string VALID_PASSWORD = "123";

        private TextBox txtUsername, txtPassword;
        private Button btnLogin, btnExit;
        private PictureBox picLogo, picBackground;
        private Panel loginPanel;
        private CheckBox chkShowPassword;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form settings
            this.ClientSize = new Size(800, 600);
            this.Text = "Blood Bank Management System - Login";
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Top red panel
            Panel topPanel = new Panel();
            topPanel.Size = new Size(800, 100);
            topPanel.Location = new Point(0, 0);
            topPanel.BackColor = ColorTranslator.FromHtml("#DC143C");
            this.Controls.Add(topPanel);

            // Logo
            picLogo = new PictureBox();
            picLogo.Size = new Size(80, 80);
            picLogo.Location = new Point(360, 10);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            string logoPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "blood_drop_logo_1765089789352.png");
            if (System.IO.File.Exists(logoPath))
            {
                picLogo.Image = Image.FromFile(logoPath);
            }
            topPanel.Controls.Add(picLogo);

            // Title
            Label titleLabel = new Label();
            titleLabel.Text = "BLOOD BANK SYSTEM";
            titleLabel.Font = new Font("Arial", 20, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(240, 120);
            this.Controls.Add(titleLabel);

            // Subtitle
            Label subtitleLabel = new Label();
            subtitleLabel.Text = "Login to Continue";
            subtitleLabel.Font = new Font("Arial", 12, FontStyle.Italic);
            subtitleLabel.ForeColor = ColorTranslator.FromHtml("#8B0000");
            subtitleLabel.AutoSize = true;
            subtitleLabel.Location = new Point(330, 155);
            this.Controls.Add(subtitleLabel);

            // Login Panel (white box)
            loginPanel = new Panel();
            loginPanel.Size = new Size(400, 300);
            loginPanel.Location = new Point(200, 200);
            loginPanel.BackColor = Color.White;
            loginPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(loginPanel);

            // Username Label (ABOVE textbox)
            Label lblUsername = new Label();
            lblUsername.Text = "Username:";
            lblUsername.Font = new Font("Arial", 12, FontStyle.Bold);
            lblUsername.ForeColor = ColorTranslator.FromHtml("#DC143C");
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(50, 30);
            loginPanel.Controls.Add(lblUsername);

            // Username TextBox
            txtUsername = new TextBox();
            txtUsername.Location = new Point(50, 60);
            txtUsername.Size = new Size(300, 30);
            txtUsername.Font = new Font("Arial", 12);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            loginPanel.Controls.Add(txtUsername);

            // Password Label (ABOVE textbox)
            Label lblPassword = new Label();
            lblPassword.Text = "Password:";
            lblPassword.Font = new Font("Arial", 12, FontStyle.Bold);
            lblPassword.ForeColor = ColorTranslator.FromHtml("#DC143C");
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(50, 110);
            loginPanel.Controls.Add(lblPassword);

            // Password TextBox
            txtPassword = new TextBox();
            txtPassword.Location = new Point(50, 140);
            txtPassword.Size = new Size(300, 30);
            txtPassword.Font = new Font("Arial", 12);
            txtPassword.PasswordChar = '●';
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.KeyPress += TxtPassword_KeyPress;
            loginPanel.Controls.Add(txtPassword);

            // Show Password Checkbox
            chkShowPassword = new CheckBox();
            chkShowPassword.Text = "Show Password";
            chkShowPassword.Location = new Point(50, 180);
            chkShowPassword.Font = new Font("Arial", 9);
            chkShowPassword.ForeColor = ColorTranslator.FromHtml("#8B0000");
            chkShowPassword.AutoSize = true;
            chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;
            loginPanel.Controls.Add(chkShowPassword);

            // Login Button
            btnLogin = new Button();
            btnLogin.Text = "LOGIN";
            btnLogin.Size = new Size(300, 45);
            btnLogin.Location = new Point(50, 220);
            btnLogin.Font = new Font("Arial", 14, FontStyle.Bold);
            btnLogin.BackColor = ColorTranslator.FromHtml("#DC143C");
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;
            
            // Hover effect
            btnLogin.MouseEnter += (s, e) => { btnLogin.BackColor = ColorTranslator.FromHtml("#8B0000"); };
            btnLogin.MouseLeave += (s, e) => { btnLogin.BackColor = ColorTranslator.FromHtml("#DC143C"); };
            
            loginPanel.Controls.Add(btnLogin);

            
            // Team Label
            Label teamLabel = new Label();
            teamLabel.Text = "Team: Noorulain Ayesha | Faiza Anwar | M. Fardeel Umer | Abdullah Asif";
            teamLabel.Font = new Font("Arial", 9);
            teamLabel.ForeColor = ColorTranslator.FromHtml("#8B0000");
            teamLabel.AutoSize = true;
            teamLabel.Location = new Point(150, 560);
            this.Controls.Add(teamLabel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        private void TxtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnLogin_Click(sender, e);
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter username!", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter password!", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (username == VALID_USERNAME && password == VALID_PASSWORD)
            {
                // Successful login
                MessageBox.Show("Login Successful!\nWelcome to Blood Bank Management System", 
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Open main menu
                this.Hide();
                MainMenuForm mainForm = new MainMenuForm();
                mainForm.FormClosed += (s, args) => this.Close();
                mainForm.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password!\n\nPlease try again.", 
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }
    }
}
