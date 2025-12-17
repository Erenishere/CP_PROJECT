using System;
using System.Drawing;
using System.Windows.Forms;
using BloodBankManagementSystem.Models;
using BloodBankManagementSystem.Services;

namespace BloodBankManagementSystem.Forms
{
    public partial class UpdateDeleteDonorForm : Form
    {
        private TextBox txtSearchID, txtName, txtAge, txtContact, txtEmail, txtAddress;
        private ComboBox cmbGender, cmbBloodGroup;
        private DateTimePicker dtpLastDonation;
        private Button btnSearch, btnUpdate, btnDelete, btnClear, btnClose;
        private Label lblDonorID;
        private Donor currentDonor;
        private PictureBox picSearchIcon;

        public UpdateDeleteDonorForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form settings
            this.ClientSize = new Size(800, 800);
            this.Text = "Update / Delete Donor";
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "UPDATE / DELETE DONOR";
            titleLabel.Font = new Font("Arial", 20, FontStyle.Bold);
            titleLabel.ForeColor = ColorTranslator.FromHtml("#DC143C");
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(220, 20);
            this.Controls.Add(titleLabel);

            // Search Icon
            picSearchIcon = new PictureBox();
            picSearchIcon.Size = new Size(80, 80);
            picSearchIcon.Location = new Point(360, 60);
            picSearchIcon.SizeMode = PictureBoxSizeMode.Zoom;
            string iconPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "search_donor_icon_1765089852820.png");
            if (System.IO.File.Exists(iconPath))
            {
                picSearchIcon.Image = Image.FromFile(iconPath);
            }
            this.Controls.Add(picSearchIcon);

            // Search Panel
            Panel searchPanel = new Panel();
            searchPanel.Location = new Point(100, 160);
            searchPanel.Size = new Size(600, 70);
            searchPanel.BackColor = ColorTranslator.FromHtml("#FFE4E1");
            searchPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(searchPanel);

            Label lblSearch = new Label();
            lblSearch.Text = "Enter Donor ID:";
            lblSearch.Font = new Font("Arial", 12, FontStyle.Bold);
            lblSearch.ForeColor = ColorTranslator.FromHtml("#8B0000");
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(20, 22);
            searchPanel.Controls.Add(lblSearch);

            txtSearchID = new TextBox();
            txtSearchID.Location = new Point(180, 20);
            txtSearchID.Size = new Size(200, 30);
            txtSearchID.Font = new Font("Arial", 11);
            searchPanel.Controls.Add(txtSearchID);

            btnSearch = new Button();
            btnSearch.Text = "Search";
            btnSearch.Size = new Size(120, 35);
            btnSearch.Location = new Point(400, 17);
            btnSearch.Font = new Font("Arial", 11, FontStyle.Bold);
            btnSearch.BackColor = ColorTranslator.FromHtml("#DC143C");
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Click += BtnSearch_Click;
            searchPanel.Controls.Add(btnSearch);

            // Donor Details Panel
            int labelX = 100;
            int controlX = 320;
            int startY = 260;
            int spacing = 55;

            // Donor ID Display
            CreateLabel("Donor ID:", labelX, startY);
            lblDonorID = new Label();
            lblDonorID.Text = "---";
            lblDonorID.Location = new Point(controlX, startY);
            lblDonorID.Font = new Font("Arial", 11, FontStyle.Bold);
            lblDonorID.ForeColor = ColorTranslator.FromHtml("#DC143C");
            lblDonorID.AutoSize = true;
            this.Controls.Add(lblDonorID);

            // Name
            CreateLabel("Name:", labelX, startY + spacing);
            txtName = CreateTextBox(controlX, startY + spacing);
            this.Controls.Add(txtName);

            // Age
            CreateLabel("Age:", labelX, startY + spacing * 2);
            txtAge = CreateTextBox(controlX, startY + spacing * 2);
            txtAge.Width = 100;
            this.Controls.Add(txtAge);

            // Gender
            CreateLabel("Gender:", labelX, startY + spacing * 3);
            cmbGender = new ComboBox();
            cmbGender.Location = new Point(controlX, startY + spacing * 3);
            cmbGender.Size = new Size(150, 30);
            cmbGender.Font = new Font("Arial", 11);
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Items.AddRange(new string[] { "Male", "Female", "Other" });
            this.Controls.Add(cmbGender);

            // Blood Group
            CreateLabel("Blood Group:", labelX, startY + spacing * 4);
            cmbBloodGroup = new ComboBox();
            cmbBloodGroup.Location = new Point(controlX, startY + spacing * 4);
            cmbBloodGroup.Size = new Size(150, 30);
            cmbBloodGroup.Font = new Font("Arial", 11);
            cmbBloodGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBloodGroup.Items.AddRange(new string[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            this.Controls.Add(cmbBloodGroup);

            // Contact
            CreateLabel("Contact:", labelX, startY + spacing * 5);
            txtContact = CreateTextBox(controlX, startY + spacing * 5);
            this.Controls.Add(txtContact);

            // Email
            CreateLabel("Email:", labelX, startY + spacing * 6);
            txtEmail = CreateTextBox(controlX, startY + spacing * 6);
            this.Controls.Add(txtEmail);

            // Address
            CreateLabel("Address:", labelX, startY + spacing * 7);
            txtAddress = CreateTextBox(controlX, startY + spacing * 7);
            txtAddress.Multiline = true;
            txtAddress.Height = 50;
            this.Controls.Add(txtAddress);

            // Last Donation Date
            CreateLabel("Last Donation:", labelX, startY + spacing * 8);
            dtpLastDonation = new DateTimePicker();
            dtpLastDonation.Location = new Point(controlX, startY + spacing * 8);
            dtpLastDonation.Size = new Size(250, 30);
            dtpLastDonation.Font = new Font("Arial", 11);
            dtpLastDonation.Format = DateTimePickerFormat.Short;
            this.Controls.Add(dtpLastDonation);

            // Buttons
            int buttonY = 720;

            btnUpdate = new Button();
            btnUpdate.Text = "Update";
            btnUpdate.Size = new Size(130, 45);
            btnUpdate.Location = new Point(100, buttonY);
            btnUpdate.Font = new Font("Arial", 11, FontStyle.Bold);
            btnUpdate.BackColor = ColorTranslator.FromHtml("#DC143C");
            btnUpdate.ForeColor = Color.White;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.Enabled = false;
            btnUpdate.Click += BtnUpdate_Click;
            this.Controls.Add(btnUpdate);

            btnDelete = new Button();
            btnDelete.Text = "Delete";
            btnDelete.Size = new Size(130, 45);
            btnDelete.Location = new Point(250, buttonY);
            btnDelete.Font = new Font("Arial", 11, FontStyle.Bold);
            btnDelete.BackColor = ColorTranslator.FromHtml("#8B0000");
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Enabled = false;
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

            btnClear = new Button();
            btnClear.Text = "Clear";
            btnClear.Size = new Size(130, 45);
            btnClear.Location = new Point(400, buttonY);
            btnClear.Font = new Font("Arial", 11, FontStyle.Bold);
            btnClear.BackColor = ColorTranslator.FromHtml("#DC143C");
            btnClear.ForeColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Cursor = Cursors.Hand;
            btnClear.Click += BtnClear_Click;
            this.Controls.Add(btnClear);

            btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Size = new Size(130, 45);
            btnClose.Location = new Point(550, buttonY);
            btnClose.Font = new Font("Arial", 11, FontStyle.Bold);
            btnClose.BackColor = ColorTranslator.FromHtml("#8B0000");
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += BtnClose_Click;
            this.Controls.Add(btnClose);

            // Disable all input fields initially
            SetInputFieldsEnabled(false);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label CreateLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.Font = new Font("Arial", 11, FontStyle.Bold);
            label.ForeColor = ColorTranslator.FromHtml("#8B0000");
            label.AutoSize = true;
            this.Controls.Add(label);
            return label;
        }

        private TextBox CreateTextBox(int x, int y)
        {
            TextBox textBox = new TextBox();
            textBox.Location = new Point(x, y);
            textBox.Size = new Size(350, 30);
            textBox.Font = new Font("Arial", 11);
            return textBox;
        }

        private void SetInputFieldsEnabled(bool enabled)
        {
            txtName.Enabled = enabled;
            txtAge.Enabled = enabled;
            cmbGender.Enabled = enabled;
            cmbBloodGroup.Enabled = enabled;
            txtContact.Enabled = enabled;
            txtEmail.Enabled = enabled;
            txtAddress.Enabled = enabled;
            dtpLastDonation.Enabled = enabled;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchID.Text))
            {
                MessageBox.Show("Please enter Donor ID!", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                currentDonor = FileManager.FindDonorByID(txtSearchID.Text.Trim());

                if (currentDonor != null)
                {
                    // Display donor details
                    lblDonorID.Text = currentDonor.DonorID;
                    txtName.Text = currentDonor.Name;
                    txtAge.Text = currentDonor.Age.ToString();
                    cmbGender.SelectedItem = currentDonor.Gender;
                    cmbBloodGroup.SelectedItem = currentDonor.BloodGroup;
                    txtContact.Text = currentDonor.ContactNumber;
                    txtEmail.Text = currentDonor.Email;
                    txtAddress.Text = currentDonor.Address;
                    dtpLastDonation.Value = currentDonor.LastDonationDate;

                    SetInputFieldsEnabled(true);
                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;

                    MessageBox.Show("Donor found!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Donor not found!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching donor: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (currentDonor == null)
            {
                MessageBox.Show("Please search for a donor first!", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter donor name!", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtAge.Text, out int age) || age < 18 || age > 65)
            {
                MessageBox.Show("Please enter valid age (18-65)!", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Update donor object
                currentDonor.Name = txtName.Text.Trim();
                currentDonor.Age = int.Parse(txtAge.Text);
                currentDonor.Gender = cmbGender.SelectedItem.ToString();
                currentDonor.BloodGroup = cmbBloodGroup.SelectedItem.ToString();
                currentDonor.ContactNumber = txtContact.Text.Trim();
                currentDonor.Email = txtEmail.Text.Trim();
                currentDonor.Address = txtAddress.Text.Trim();
                currentDonor.LastDonationDate = dtpLastDonation.Value;

                // Save to file
                FileManager.UpdateDonor(currentDonor);

                MessageBox.Show("Donor updated successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating donor: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (currentDonor == null)
            {
                MessageBox.Show("Please search for a donor first!", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete donor {currentDonor.Name} ({currentDonor.DonorID})?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    FileManager.DeleteDonor(currentDonor.DonorID);
                    MessageBox.Show("Donor deleted successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting donor: " + ex.Message, "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearForm()
        {
            txtSearchID.Clear();
            lblDonorID.Text = "---";
            txtName.Clear();
            txtAge.Clear();
            txtContact.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            cmbGender.SelectedIndex = -1;
            cmbBloodGroup.SelectedIndex = -1;
            dtpLastDonation.Value = DateTime.Now;

            SetInputFieldsEnabled(false);
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            currentDonor = null;
        }
    }
}
