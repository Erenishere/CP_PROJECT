using System;
using System.Drawing;
using System.Windows.Forms;
using BloodBankManagementSystem.Models;
using BloodBankManagementSystem.Services;

namespace BloodBankManagementSystem.Forms
{
    public partial class AddDonorForm : Form
    {
        private TextBox txtName, txtAge, txtContact, txtEmail, txtAddress;
        private ComboBox cmbGender, cmbBloodGroup;
        private DateTimePicker dtpLastDonation;
        private Button btnSave, btnCancel;
        private PictureBox picDonorIcon;

        public AddDonorForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form settings
            this.ClientSize = new Size(700, 750);
            this.Text = "Add New Donor";
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "DONOR REGISTRATION";
            titleLabel.Font = new Font("Arial", 20, FontStyle.Bold);
            titleLabel.ForeColor = ColorTranslator.FromHtml("#DC143C");
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(200, 20);
            this.Controls.Add(titleLabel);

            // Donor Icon
            picDonorIcon = new PictureBox();
            picDonorIcon.Size = new Size(100, 100);
            picDonorIcon.Location = new Point(300, 60);
            picDonorIcon.SizeMode = PictureBoxSizeMode.Zoom;
            string iconPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "donor_registration_icon_1765089837968.png");
            if (System.IO.File.Exists(iconPath))
            {
                picDonorIcon.Image = Image.FromFile(iconPath);
            }
            this.Controls.Add(picDonorIcon);

            // Decorative borders
            Panel topBorder = new Panel();
            topBorder.Size = new Size(700, 3);
            topBorder.Location = new Point(0, 0);
            topBorder.BackColor = ColorTranslator.FromHtml("#DC143C");
            this.Controls.Add(topBorder);

            Panel leftBorder = new Panel();
            leftBorder.Size = new Size(3, 750);
            leftBorder.Location = new Point(0, 0);
            leftBorder.BackColor = ColorTranslator.FromHtml("#DC143C");
            this.Controls.Add(leftBorder);

            Panel rightBorder = new Panel();
            rightBorder.Size = new Size(3, 750);
            rightBorder.Location = new Point(697, 0);
            rightBorder.BackColor = ColorTranslator.FromHtml("#DC143C");
            this.Controls.Add(rightBorder);

            // Small decorative blood drops
            string logoPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "blood_drop_logo_1765089789352.png");
            
            PictureBox leftDrop = new PictureBox();
            leftDrop.Size = new Size(40, 40);
            leftDrop.Location = new Point(20, 400);
            leftDrop.SizeMode = PictureBoxSizeMode.Zoom;
            if (System.IO.File.Exists(logoPath))
            {
                leftDrop.Image = Image.FromFile(logoPath);
            }
            this.Controls.Add(leftDrop);

            PictureBox rightDrop = new PictureBox();
            rightDrop.Size = new Size(40, 40);
            rightDrop.Location = new Point(640, 400);
            rightDrop.SizeMode = PictureBoxSizeMode.Zoom;
            if (System.IO.File.Exists(logoPath))
            {
                rightDrop.Image = Image.FromFile(logoPath);
            }
            this.Controls.Add(rightDrop);


            int labelX = 80;
            int controlX = 280;
            int startY = 180;
            int spacing = 60;

            // Name
            CreateLabel("Name:", labelX, startY);
            txtName = CreateTextBox(controlX, startY);
            this.Controls.Add(txtName);

            // Age
            CreateLabel("Age:", labelX, startY + spacing);
            txtAge = CreateTextBox(controlX, startY + spacing);
            txtAge.Width = 100;
            this.Controls.Add(txtAge);

            // Gender
            CreateLabel("Gender:", labelX, startY + spacing * 2);
            cmbGender = new ComboBox();
            cmbGender.Location = new Point(controlX, startY + spacing * 2);
            cmbGender.Size = new Size(150, 30);
            cmbGender.Font = new Font("Arial", 11);
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Items.AddRange(new string[] { "Male", "Female", "Other" });
            this.Controls.Add(cmbGender);

            // Blood Group
            CreateLabel("Blood Group:", labelX, startY + spacing * 3);
            cmbBloodGroup = new ComboBox();
            cmbBloodGroup.Location = new Point(controlX, startY + spacing * 3);
            cmbBloodGroup.Size = new Size(150, 30);
            cmbBloodGroup.Font = new Font("Arial", 11);
            cmbBloodGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBloodGroup.Items.AddRange(new string[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            this.Controls.Add(cmbBloodGroup);

            // Contact Number
            CreateLabel("Contact:", labelX, startY + spacing * 4);
            txtContact = CreateTextBox(controlX, startY + spacing * 4);
            this.Controls.Add(txtContact);

            // Email
            CreateLabel("Email:", labelX, startY + spacing * 5);
            txtEmail = CreateTextBox(controlX, startY + spacing * 5);
            this.Controls.Add(txtEmail);

            // Address
            CreateLabel("Address:", labelX, startY + spacing * 6);
            txtAddress = CreateTextBox(controlX, startY + spacing * 6);
            txtAddress.Multiline = true;
            txtAddress.Height = 60;
            this.Controls.Add(txtAddress);

            // Last Donation Date
            CreateLabel("Last Donation:", labelX, startY + spacing * 7 + 10);
            dtpLastDonation = new DateTimePicker();
            dtpLastDonation.Location = new Point(controlX, startY + spacing * 7 + 10);
            dtpLastDonation.Size = new Size(250, 30);
            dtpLastDonation.Font = new Font("Arial", 11);
            dtpLastDonation.Format = DateTimePickerFormat.Short;
            this.Controls.Add(dtpLastDonation);

            // Save Button
            btnSave = new Button();
            btnSave.Text = "Save Donor";
            btnSave.Size = new Size(180, 45);
            btnSave.Location = new Point(180, 660);
            btnSave.Font = new Font("Arial", 12, FontStyle.Bold);
            btnSave.BackColor = ColorTranslator.FromHtml("#DC143C");
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            // Cancel Button
            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(180, 45);
            btnCancel.Location = new Point(380, 660);
            btnCancel.Font = new Font("Arial", 12, FontStyle.Bold);
            btnCancel.BackColor = ColorTranslator.FromHtml("#8B0000");
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += BtnCancel_Click;
            this.Controls.Add(btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label CreateLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.Font = new Font("Arial", 12, FontStyle.Bold);
            label.ForeColor = ColorTranslator.FromHtml("#8B0000");
            label.AutoSize = true;
            this.Controls.Add(label);
            return label;
        }

        private TextBox CreateTextBox(int x, int y)
        {
            TextBox textBox = new TextBox();
            textBox.Location = new Point(x, y);
            textBox.Size = new Size(300, 30);
            textBox.Font = new Font("Arial", 11);
            return textBox;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter donor name!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAge.Text) || !int.TryParse(txtAge.Text, out int age) || age < 18 || age > 65)
            {
                MessageBox.Show("Please enter valid age (18-65)!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return;
            }

            if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select gender!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbGender.Focus();
                return;
            }

            if (cmbBloodGroup.SelectedIndex == -1)
            {
                MessageBox.Show("Please select blood group!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbBloodGroup.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show("Please enter contact number!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContact.Focus();
                return;
            }

            try
            {
                // Create new donor
                string donorID = FileManager.GetNextDonorID();
                Donor newDonor = new Donor
                {
                    DonorID = donorID,
                    Name = txtName.Text.Trim(),
                    Age = int.Parse(txtAge.Text),
                    Gender = cmbGender.SelectedItem.ToString(),
                    BloodGroup = cmbBloodGroup.SelectedItem.ToString(),
                    ContactNumber = txtContact.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    LastDonationDate = dtpLastDonation.Value,
                    RegistrationDate = DateTime.Now
                };

                // Save to file
                FileManager.AddDonor(newDonor);

                MessageBox.Show($"Donor registered successfully!\nDonor ID: {donorID}", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving donor: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtAge.Clear();
            txtContact.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            cmbGender.SelectedIndex = -1;
            cmbBloodGroup.SelectedIndex = -1;
            dtpLastDonation.Value = DateTime.Now;
            txtName.Focus();
        }
    }
}
