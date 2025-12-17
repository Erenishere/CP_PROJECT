using System;
using System.Drawing;
using System.Windows.Forms;

namespace BloodBankManagementSystem.Forms
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
            CustomizeForm();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form settings
            this.ClientSize = new Size(900, 700);
            this.Text = "Blood Bank Management System";
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "BLOOD BANK MANAGEMENT SYSTEM";
            titleLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            titleLabel.ForeColor = ColorTranslator.FromHtml("#DC143C");
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(150, 30);
            this.Controls.Add(titleLabel);

            // Subtitle Label
            Label subtitleLabel = new Label();
            subtitleLabel.Text = "Saving Lives, One Donation at a Time";
            subtitleLabel.Font = new Font("Arial", 12, FontStyle.Italic);
            subtitleLabel.ForeColor = ColorTranslator.FromHtml("#8B0000");
            subtitleLabel.AutoSize = true;
            subtitleLabel.Location = new Point(300, 70);
            this.Controls.Add(subtitleLabel);

            // Logo PictureBox
            PictureBox logoPictureBox = new PictureBox();
            logoPictureBox.Size = new Size(150, 150);
            logoPictureBox.Location = new Point(375, 110);
            logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            string logoPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "blood_drop_logo_1765089789352.png");
            if (System.IO.File.Exists(logoPath))
            {
                logoPictureBox.Image = Image.FromFile(logoPath);
            }
            this.Controls.Add(logoPictureBox);

            // Decorative side panels
            Panel leftPanel = new Panel();
            leftPanel.Size = new Size(5, 700);
            leftPanel.Location = new Point(0, 0);
            leftPanel.BackColor = ColorTranslator.FromHtml("#DC143C");
            this.Controls.Add(leftPanel);

            Panel rightPanel = new Panel();
            rightPanel.Size = new Size(5, 700);
            rightPanel.Location = new Point(895, 0);
            rightPanel.BackColor = ColorTranslator.FromHtml("#DC143C");
            this.Controls.Add(rightPanel);

            // Top decorative panel
            Panel topPanel = new Panel();
            topPanel.Size = new Size(900, 5);
            topPanel.Location = new Point(0, 0);
            topPanel.BackColor = ColorTranslator.FromHtml("#DC143C");
            this.Controls.Add(topPanel);

            // Small blood drop icons on sides
            PictureBox leftIcon = new PictureBox();
            leftIcon.Size = new Size(60, 60);
            leftIcon.Location = new Point(30, 400);
            leftIcon.SizeMode = PictureBoxSizeMode.Zoom;
            if (System.IO.File.Exists(logoPath))
            {
                leftIcon.Image = Image.FromFile(logoPath);
            }
            this.Controls.Add(leftIcon);

            PictureBox rightIcon = new PictureBox();
            rightIcon.Size = new Size(60, 60);
            rightIcon.Location = new Point(810, 400);
            rightIcon.SizeMode = PictureBoxSizeMode.Zoom;
            if (System.IO.File.Exists(logoPath))
            {
                rightIcon.Image = Image.FromFile(logoPath);
            }
            this.Controls.Add(rightIcon);

            // Button panel
            int buttonY = 290;
            int buttonSpacing = 70;

            // Add Donor Button with icon
            Panel addIconPanel = new Panel();
            addIconPanel.Size = new Size(50, 50);
            addIconPanel.Location = new Point(240, buttonY);
            addIconPanel.BackColor = ColorTranslator.FromHtml("#FFB6C1");
            Label addIcon = new Label();
            addIcon.Text = "➕";
            addIcon.Font = new Font("Arial", 20);
            addIcon.ForeColor = ColorTranslator.FromHtml("#DC143C");
            addIcon.Location = new Point(12, 8);
            addIconPanel.Controls.Add(addIcon);
            this.Controls.Add(addIconPanel);

            Button btnAddDonor = CreateMenuButton("Add Donor", buttonY);
            btnAddDonor.Click += BtnAddDonor_Click;
            this.Controls.Add(btnAddDonor);

            // View Donors Button with icon
            Panel viewIconPanel = new Panel();
            viewIconPanel.Size = new Size(50, 50);
            viewIconPanel.Location = new Point(240, buttonY + buttonSpacing);
            viewIconPanel.BackColor = ColorTranslator.FromHtml("#FFB6C1");
            Label viewIcon = new Label();
            viewIcon.Text = "📋";
            viewIcon.Font = new Font("Arial", 20);
            viewIcon.Location = new Point(12, 8);
            viewIconPanel.Controls.Add(viewIcon);
            this.Controls.Add(viewIconPanel);

            Button btnViewDonors = CreateMenuButton("View Donors", buttonY + buttonSpacing);
            btnViewDonors.Click += BtnViewDonors_Click;
            this.Controls.Add(btnViewDonors);

            // Search Donor Button with icon
            Panel searchIconPanel = new Panel();
            searchIconPanel.Size = new Size(50, 50);
            searchIconPanel.Location = new Point(240, buttonY + buttonSpacing * 2);
            searchIconPanel.BackColor = ColorTranslator.FromHtml("#FFB6C1");
            Label searchIcon = new Label();
            searchIcon.Text = "🔍";
            searchIcon.Font = new Font("Arial", 20);
            searchIcon.Location = new Point(12, 8);
            searchIconPanel.Controls.Add(searchIcon);
            this.Controls.Add(searchIconPanel);

            Button btnSearchDonor = CreateMenuButton("Search Donor", buttonY + buttonSpacing * 2);
            btnSearchDonor.Click += BtnSearchDonor_Click;
            this.Controls.Add(btnSearchDonor);

            // Update Donor Button with icon
            Panel updateIconPanel = new Panel();
            updateIconPanel.Size = new Size(50, 50);
            updateIconPanel.Location = new Point(240, buttonY + buttonSpacing * 3);
            updateIconPanel.BackColor = ColorTranslator.FromHtml("#FFB6C1");
            Label updateIcon = new Label();
            updateIcon.Text = "✏️";
            updateIcon.Font = new Font("Arial", 20);
            updateIcon.Location = new Point(12, 8);
            updateIconPanel.Controls.Add(updateIcon);
            this.Controls.Add(updateIconPanel);

            Button btnUpdateDonor = CreateMenuButton("Update/Delete Donor", buttonY + buttonSpacing * 3);
            btnUpdateDonor.Click += BtnUpdateDonor_Click;
            this.Controls.Add(btnUpdateDonor);

            // Exit Button with icon
            Panel exitIconPanel = new Panel();
            exitIconPanel.Size = new Size(50, 50);
            exitIconPanel.Location = new Point(240, buttonY + buttonSpacing * 4);
            exitIconPanel.BackColor = ColorTranslator.FromHtml("#FFB6C1");
            Label exitIcon = new Label();
            exitIcon.Text = "🚪";
            exitIcon.Font = new Font("Arial", 20);
            exitIcon.Location = new Point(12, 8);
            exitIconPanel.Controls.Add(exitIcon);
            this.Controls.Add(exitIconPanel);

            Button btnExit = CreateMenuButton("Exit", buttonY + buttonSpacing * 4);
            btnExit.BackColor = ColorTranslator.FromHtml("#8B0000");
            btnExit.Click += BtnExit_Click;
            this.Controls.Add(btnExit);

            // Footer Label
            Label footerLabel = new Label();
            footerLabel.Text = "Team: Noorulain Ayesha | Faiza Anwar | M. Fardeel Umer | Abdullah Asif";
            footerLabel.Font = new Font("Arial", 9);
            footerLabel.ForeColor = ColorTranslator.FromHtml("#DC143C");
            footerLabel.AutoSize = true;
            footerLabel.Location = new Point(200, 660);
            this.Controls.Add(footerLabel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Button CreateMenuButton(string text, int yPosition)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(300, 50);
            btn.Location = new Point(300, yPosition);
            btn.Font = new Font("Arial", 14, FontStyle.Bold);
            btn.BackColor = ColorTranslator.FromHtml("#DC143C");
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            
            // Hover effect
            btn.MouseEnter += (s, e) => { btn.BackColor = ColorTranslator.FromHtml("#FFB6C1"); btn.ForeColor = ColorTranslator.FromHtml("#8B0000"); };
            btn.MouseLeave += (s, e) => { btn.BackColor = ColorTranslator.FromHtml("#DC143C"); btn.ForeColor = Color.White; };
            
            return btn;
        }

        private void CustomizeForm()
        {
            // Additional customization if needed
        }

        private void BtnAddDonor_Click(object sender, EventArgs e)
        {
            AddDonorForm addForm = new AddDonorForm();
            addForm.ShowDialog();
        }

        private void BtnViewDonors_Click(object sender, EventArgs e)
        {
            ViewDonorsForm viewForm = new ViewDonorsForm();
            viewForm.ShowDialog();
        }

        private void BtnSearchDonor_Click(object sender, EventArgs e)
        {
            SearchDonorForm searchForm = new SearchDonorForm();
            searchForm.ShowDialog();
        }

        private void BtnUpdateDonor_Click(object sender, EventArgs e)
        {
            UpdateDeleteDonorForm updateForm = new UpdateDeleteDonorForm();
            updateForm.ShowDialog();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
