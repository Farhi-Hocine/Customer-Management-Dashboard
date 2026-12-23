using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace _08_TabControl_ListView_Project
{
    public partial class Form2 : Form
    {
        

        public string name = "";
        public string Phone = "";
        public string Email = "";
        public string IsActive ="" ;

        Label lblHeader = new Label();
        TextBox txtName = new TextBox();
        TextBox txtPhone = new TextBox();
        TextBox txtEmail = new TextBox();
        ComboBox cbStatus = new ComboBox();

        private Form1 _form1;

        public Form2(Form1 form1)
        {
            InitializeComponent();
            BuildUI();
            _form1 = form1;

        }
        private void BuildUI()
        {
            // Form properties
            this.Text = "Add New Customer";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = Color.FromArgb(245, 245, 245);

            // Header label
            lblHeader.Text = "Add New Customer";
            lblHeader.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(50, 50, 50);
            lblHeader.AutoSize = false;
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Height = 60;
            this.Controls.Add(lblHeader);

            int topStart = 80; // starting Y position for inputs
            int spacing = 60;  // spacing between inputs

            // Name Label + TextBox
            Label lblName = new Label();
            lblName.Text = "Name:";
            lblName.Font = new Font("Segoe UI", 10);
            lblName.Location = new Point(50, topStart);
            lblName.AutoSize = true;
            this.Controls.Add(lblName);

            txtName.Name = "txtName";
            txtName.Font = new Font("Segoe UI", 10);
            txtName.Size = new Size(380, 28);
            txtName.Location = new Point(50, topStart + 25);
            txtName.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtName);

            // Phone Label + TextBox
            Label lblPhone = new Label();
            lblPhone.Text = "Phone:";
            lblPhone.Font = new Font("Segoe UI", 10);
            lblPhone.Location = new Point(50, topStart + spacing);
            lblPhone.AutoSize = true;
            this.Controls.Add(lblPhone);

            txtPhone.Font = new Font("Segoe UI", 10);
            txtPhone.Size = new Size(380, 28);
            txtPhone.Location = new Point(50, topStart + spacing + 25);
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtPhone);

            // Email Label + TextBox
            Label lblEmail = new Label();
            lblEmail.Text = "Email:";
            lblEmail.Font = new Font("Segoe UI", 10);
            lblEmail.Location = new Point(50, topStart + spacing * 2);
            lblEmail.AutoSize = true;
            this.Controls.Add(lblEmail);

            txtEmail.Name = "txtEmail";
            txtEmail.Font = new Font("Segoe UI", 10);
            txtEmail.Size = new Size(380, 28);
            txtEmail.Location = new Point(50, topStart + spacing * 2 + 25);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtEmail);

            // Status Label + ComboBox
            Label lblStatus = new Label();
            lblStatus.Text = "Status:";
            lblStatus.Font = new Font("Segoe UI", 10);
            lblStatus.Location = new Point(50, topStart + spacing * 3);
            lblStatus.AutoSize = true;
            this.Controls.Add(lblStatus);

            cbStatus.Name = "cbStatus";
            cbStatus.Font = new Font("Segoe UI", 10);
            cbStatus.Size = new Size(380, 28);
            cbStatus.Location = new Point(50, topStart + spacing * 3 + 25);
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.Items.AddRange(new string[] { "Active", "Inactive" });
            this.Controls.Add(cbStatus);

            // Buttons: Save & Cancel
            Button btnSave = new Button();
            btnSave.Name = "btnSave";
            btnSave.Text = "Save";
            btnSave.Size = new Size(120, 40);
            btnSave.Location = new Point(100, topStart + spacing * 4 + 40);
            btnSave.BackColor = Color.FromArgb(0, 120, 215);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.Controls.Add(btnSave);
            btnSave.Click += BtnSave_Click;

            Button btnCancel = new Button();
            btnCancel.Name = "btnCancel";
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(120, 40);
            btnCancel.Location = new Point(260, topStart + spacing * 4 + 40);
            btnCancel.BackColor = Color.FromArgb(200, 200, 200);
            btnCancel.ForeColor = Color.Black;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.Controls.Add(btnCancel);
            btnCancel.Click += BtnCancel_Click;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            _form1.name = txtName.Text;
            _form1.Phone = txtPhone.Text;
            _form1.Email = txtEmail.Text;
            _form1.status = cbStatus.Text;

            this.Close();

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
