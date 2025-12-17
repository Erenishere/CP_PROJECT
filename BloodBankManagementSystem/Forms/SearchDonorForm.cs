using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BloodBankManagementSystem.Models;
using BloodBankManagementSystem.Services;

namespace BloodBankManagementSystem.Forms
{
    public partial class SearchDonorForm : Form
    {
        private ComboBox cmbBloodGroup;
        private DataGridView dgvResults;
        private Button btnSearch, btnClear, btnClose;
        private Label lblResultCount;
        private PictureBox picBloodTypeChart;

        public SearchDonorForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form settings
            this.ClientSize = new Size(1100, 700);
            this.Text = "Search Donor by Blood Group";
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "SEARCH DONORS";
            titleLabel.Font = new Font("Arial", 22, FontStyle.Bold);
            titleLabel.ForeColor = ColorTranslator.FromHtml("#DC143C");
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(420, 20);
            this.Controls.Add(titleLabel);

            // Blood Type Chart
            picBloodTypeChart = new PictureBox();
            picBloodTypeChart.Size = new Size(300, 150);
            picBloodTypeChart.Location = new Point(400, 70);
            picBloodTypeChart.SizeMode = PictureBoxSizeMode.Zoom;
            string chartPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "blood_type_chart_1765089822630.png");
            if (System.IO.File.Exists(chartPath))
            {
                picBloodTypeChart.Image = Image.FromFile(chartPath);
            }
            this.Controls.Add(picBloodTypeChart);

            // Search Panel
            Panel searchPanel = new Panel();
            searchPanel.Location = new Point(300, 240);
            searchPanel.Size = new Size(500, 80);
            searchPanel.BackColor = ColorTranslator.FromHtml("#FFE4E1");
            searchPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(searchPanel);

            // Blood Group Label
            Label lblBloodGroup = new Label();
            lblBloodGroup.Text = "Select Blood Group:";
            lblBloodGroup.Font = new Font("Arial", 13, FontStyle.Bold);
            lblBloodGroup.ForeColor = ColorTranslator.FromHtml("#8B0000");
            lblBloodGroup.AutoSize = true;
            lblBloodGroup.Location = new Point(30, 25);
            searchPanel.Controls.Add(lblBloodGroup);

            // Blood Group ComboBox
            cmbBloodGroup = new ComboBox();
            cmbBloodGroup.Location = new Point(250, 22);
            cmbBloodGroup.Size = new Size(120, 30);
            cmbBloodGroup.Font = new Font("Arial", 12);
            cmbBloodGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBloodGroup.Items.AddRange(new string[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            searchPanel.Controls.Add(cmbBloodGroup);

            // Search Button
            btnSearch = new Button();
            btnSearch.Text = "Search";
            btnSearch.Size = new Size(100, 35);
            btnSearch.Location = new Point(385, 20);
            btnSearch.Font = new Font("Arial", 11, FontStyle.Bold);
            btnSearch.BackColor = ColorTranslator.FromHtml("#DC143C");
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Click += BtnSearch_Click;
            searchPanel.Controls.Add(btnSearch);

            // DataGridView
            dgvResults = new DataGridView();
            dgvResults.Location = new Point(50, 340);
            dgvResults.Size = new Size(1000, 280);
            dgvResults.BackgroundColor = Color.White;
            dgvResults.BorderStyle = BorderStyle.Fixed3D;
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.ReadOnly = true;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.MultiSelect = false;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.RowHeadersVisible = false;
            dgvResults.Font = new Font("Arial", 10);

            // Styling
            dgvResults.EnableHeadersVisualStyles = false;
            dgvResults.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#DC143C");
            dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvResults.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
            dgvResults.ColumnHeadersHeight = 40;
            dgvResults.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FFE4E1");
            dgvResults.RowsDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#FFB6C1");
            dgvResults.RowsDefaultCellStyle.SelectionForeColor = ColorTranslator.FromHtml("#8B0000");

            this.Controls.Add(dgvResults);

            // Result Count Label
            lblResultCount = new Label();
            lblResultCount.Text = "Results: 0";
            lblResultCount.Font = new Font("Arial", 12, FontStyle.Bold);
            lblResultCount.ForeColor = ColorTranslator.FromHtml("#DC143C");
            lblResultCount.AutoSize = true;
            lblResultCount.Location = new Point(50, 630);
            this.Controls.Add(lblResultCount);

            // Clear Button
            btnClear = new Button();
            btnClear.Text = "Clear";
            btnClear.Size = new Size(130, 45);
            btnClear.Location = new Point(790, 630);
            btnClear.Font = new Font("Arial", 12, FontStyle.Bold);
            btnClear.BackColor = ColorTranslator.FromHtml("#DC143C");
            btnClear.ForeColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Cursor = Cursors.Hand;
            btnClear.Click += BtnClear_Click;
            this.Controls.Add(btnClear);

            // Close Button
            btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Size = new Size(130, 45);
            btnClose.Location = new Point(930, 630);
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

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (cmbBloodGroup.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a blood group!", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string selectedBloodGroup = cmbBloodGroup.SelectedItem.ToString();
                List<Donor> results = FileManager.SearchByBloodGroup(selectedBloodGroup);

                dgvResults.DataSource = null;
                dgvResults.DataSource = results;

                if (dgvResults.Columns.Count > 0)
                {
                    dgvResults.Columns["DonorID"].HeaderText = "Donor ID";
                    dgvResults.Columns["Name"].HeaderText = "Name";
                    dgvResults.Columns["Age"].HeaderText = "Age";
                    dgvResults.Columns["Gender"].HeaderText = "Gender";
                    dgvResults.Columns["BloodGroup"].HeaderText = "Blood Group";
                    dgvResults.Columns["ContactNumber"].HeaderText = "Contact";
                    dgvResults.Columns["Email"].HeaderText = "Email";
                    dgvResults.Columns["Address"].HeaderText = "Address";
                    dgvResults.Columns["LastDonationDate"].HeaderText = "Last Donation";
                    dgvResults.Columns["RegistrationDate"].HeaderText = "Registration Date";

                    dgvResults.Columns["LastDonationDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvResults.Columns["RegistrationDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                lblResultCount.Text = $"Results: {results.Count} donor(s) found with blood group {selectedBloodGroup}";

                if (results.Count == 0)
                {
                    MessageBox.Show($"No donors found with blood group {selectedBloodGroup}", "No Results", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching donors: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            cmbBloodGroup.SelectedIndex = -1;
            dgvResults.DataSource = null;
            lblResultCount.Text = "Results: 0";
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
