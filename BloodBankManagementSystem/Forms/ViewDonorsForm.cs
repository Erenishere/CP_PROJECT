using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BloodBankManagementSystem.Models;
using BloodBankManagementSystem.Services;

namespace BloodBankManagementSystem.Forms
{
    public partial class ViewDonorsForm : Form
    {
        private DataGridView dgvDonors;
        private Button btnRefresh, btnClose;
        private Label lblTotalDonors;
        private PictureBox picBanner;

        public ViewDonorsForm()
        {
            InitializeComponent();
            LoadDonors();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form settings
            this.ClientSize = new Size(1200, 700);
            this.Text = "View All Donors";
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "DONOR DATABASE";
            titleLabel.Font = new Font("Arial", 22, FontStyle.Bold);
            titleLabel.ForeColor = ColorTranslator.FromHtml("#DC143C");
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(450, 20);
            this.Controls.Add(titleLabel);

            // Banner Image
            picBanner = new PictureBox();
            picBanner.Size = new Size(1150, 80);
            picBanner.Location = new Point(25, 60);
            picBanner.SizeMode = PictureBoxSizeMode.Zoom;
            string bannerPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "blood_donation_banner_1765089804455.png");
            if (System.IO.File.Exists(bannerPath))
            {
                picBanner.Image = Image.FromFile(bannerPath);
            }
            this.Controls.Add(picBanner);

            // DataGridView
            dgvDonors = new DataGridView();
            dgvDonors.Location = new Point(25, 160);
            dgvDonors.Size = new Size(1150, 450);
            dgvDonors.BackgroundColor = Color.White;
            dgvDonors.BorderStyle = BorderStyle.Fixed3D;
            dgvDonors.AllowUserToAddRows = false;
            dgvDonors.AllowUserToDeleteRows = false;
            dgvDonors.ReadOnly = true;
            dgvDonors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonors.MultiSelect = false;
            dgvDonors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonors.RowHeadersVisible = false;
            dgvDonors.Font = new Font("Arial", 10);

            // Styling
            dgvDonors.EnableHeadersVisualStyles = false;
            dgvDonors.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#DC143C");
            dgvDonors.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDonors.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
            dgvDonors.ColumnHeadersHeight = 40;
            dgvDonors.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FFE4E1");
            dgvDonors.RowsDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#FFB6C1");
            dgvDonors.RowsDefaultCellStyle.SelectionForeColor = ColorTranslator.FromHtml("#8B0000");

            this.Controls.Add(dgvDonors);

            // Total Donors Label
            lblTotalDonors = new Label();
            lblTotalDonors.Text = "Total Donors: 0";
            lblTotalDonors.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTotalDonors.ForeColor = ColorTranslator.FromHtml("#DC143C");
            lblTotalDonors.AutoSize = true;
            lblTotalDonors.Location = new Point(25, 620);
            this.Controls.Add(lblTotalDonors);

            // Refresh Button
            btnRefresh = new Button();
            btnRefresh.Text = "Refresh";
            btnRefresh.Size = new Size(150, 45);
            btnRefresh.Location = new Point(850, 620);
            btnRefresh.Font = new Font("Arial", 12, FontStyle.Bold);
            btnRefresh.BackColor = ColorTranslator.FromHtml("#DC143C");
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Click += BtnRefresh_Click;
            this.Controls.Add(btnRefresh);

            // Close Button
            btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Size = new Size(150, 45);
            btnClose.Location = new Point(1020, 620);
            btnClose.Font = new Font("Arial", 12, FontStyle.Bold);
            btnClose.BackColor = ColorTranslator.FromHtml("#8B0000");
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += BtnClose_Click;
            this.Controls.Add(btnClose);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadDonors()
        {
            try
            {
                List<Donor> donors = FileManager.LoadDonors();
                
                dgvDonors.DataSource = null;
                dgvDonors.DataSource = donors;

                // Customize column headers
                if (dgvDonors.Columns.Count > 0)
                {
                    dgvDonors.Columns["DonorID"].HeaderText = "Donor ID";
                    dgvDonors.Columns["Name"].HeaderText = "Name";
                    dgvDonors.Columns["Age"].HeaderText = "Age";
                    dgvDonors.Columns["Gender"].HeaderText = "Gender";
                    dgvDonors.Columns["BloodGroup"].HeaderText = "Blood Group";
                    dgvDonors.Columns["ContactNumber"].HeaderText = "Contact";
                    dgvDonors.Columns["Email"].HeaderText = "Email";
                    dgvDonors.Columns["Address"].HeaderText = "Address";
                    dgvDonors.Columns["LastDonationDate"].HeaderText = "Last Donation";
                    dgvDonors.Columns["RegistrationDate"].HeaderText = "Registration Date";

                    // Format date columns
                    dgvDonors.Columns["LastDonationDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvDonors.Columns["RegistrationDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                lblTotalDonors.Text = $"Total Donors: {donors.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading donors: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadDonors();
            MessageBox.Show("Donor list refreshed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
