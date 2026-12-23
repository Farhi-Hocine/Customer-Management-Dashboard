using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _08_TabControl_ListView_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            BuildUI();
            LoadCustomers();
        }

        // ====== CONTROLS DECLARATION ======

        private TabControl tabMain;

        private TabPage tabActive;
        private TabPage tabInactive;

        private ListView lvActive;
        private ListView lvInactive;

        private Button btnAdd;
        private Button btnRemove;
        private Button btnMove;

        private Label lblTitle;
        private Panel topPanel;
        private Panel actionPanel;
        private ContextMenuStrip CustomerMenu;

        public string name = "";
        public string Phone = "";
        public string Email = "";
        public string status = "";

        // ====== BUILD UI ======

        private void BuildUI()
        {
            // ===== FORM =====
            this.Text = "Customer Management Dashboard";
            this.Size = new Size(900, 500);
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10);

            // ===== TOP PANEL =====
            topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 60;
            topPanel.BackColor = Color.White;
            topPanel.Padding = new Padding(15, 10, 15, 10);

            // ===== TITLE =====
            lblTitle = new Label();
            lblTitle.Text = "Customer Dashboard";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(40, 40, 40);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(10, 15);

            topPanel.Controls.Add(lblTitle);

            // ===== ACTION PANEL =====
            actionPanel = new Panel();
            actionPanel.Dock = DockStyle.Bottom;
            actionPanel.Height = 70;
            actionPanel.BackColor = Color.White;
            actionPanel.Padding = new Padding(20, 10, 20, 10);

            // ===== BUTTONS =====
            btnAdd = new Button();
            btnAdd.Text = "Add";
            btnAdd.Size = new Size(100, 35);
            btnAdd.BackColor = Color.FromArgb(0, 120, 215);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Location = new Point(20, 15);
            btnAdd.Click += BtnAdd_Click;

            btnRemove = new Button();
            btnRemove.Text = "Remove";
            btnRemove.Size = new Size(100, 35);
            btnRemove.BackColor = Color.FromArgb(220, 53, 69);
            btnRemove.ForeColor = Color.White;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.Location = new Point(140, 15);
            btnRemove.Click += BtnRemove_Click;

            btnMove = new Button();
            btnMove.Text = "Move";
            btnMove.Size = new Size(100, 35);
            btnMove.BackColor = Color.FromArgb(40, 167, 69);
            btnMove.ForeColor = Color.White;
            btnMove.FlatStyle = FlatStyle.Flat;
            btnMove.FlatAppearance.BorderSize = 0;
            btnMove.Location = new Point(260, 15);
            btnMove.Click += BtnMove_Click;

            actionPanel.Controls.Add(btnAdd);
            actionPanel.Controls.Add(btnRemove);
            actionPanel.Controls.Add(btnMove);

            // ===== TAB CONTROL =====
            tabMain = new TabControl();
            tabMain.Dock = DockStyle.Fill;
            tabMain.Appearance = TabAppearance.FlatButtons;

            // ===== TAB: ACTIVE =====
            tabActive = new TabPage("Active Customers");
            tabActive.BackColor = Color.FromArgb(245, 247, 250);
            tabActive.Padding = new Padding(10);

            lvActive = new ListView();
            lvActive.Dock = DockStyle.Fill;
            lvActive.View = View.Details;
            lvActive.FullRowSelect = true;
            lvActive.GridLines = false;
            lvActive.BorderStyle = BorderStyle.None;
            lvActive.BackColor = Color.White;

            lvActive.Columns.Add("Name", 200);
            lvActive.Columns.Add("Email", 250);
            lvActive.Columns.Add("Phone", 150);

            tabActive.Controls.Add(lvActive);

            // ===== TAB: INACTIVE =====
            tabInactive = new TabPage("Inactive Customers");
            tabInactive.BackColor = Color.FromArgb(245, 247, 250);
            tabInactive.Padding = new Padding(10);

            lvInactive = new   ListView();
            lvInactive.Dock = DockStyle.Fill;
            lvInactive.View = View.Details;
            lvInactive.FullRowSelect = true;
            lvInactive.GridLines = false;
            lvInactive.BorderStyle = BorderStyle.None;
            lvInactive.BackColor = Color.White;

            lvInactive.Columns.Add("Name", 200);
            lvInactive.Columns.Add("Email", 250);
            lvInactive.Columns.Add("Phone", 150);

            tabInactive.Controls.Add(lvInactive);
            // ===== Context Menu =====

            CustomerMenu = new ContextMenuStrip();
            ToolStripMenuItem AddItem = new ToolStripMenuItem("Add");
            ToolStripMenuItem RemoveItem = new ToolStripMenuItem("Remove");
            ToolStripMenuItem MoveItem = new ToolStripMenuItem("Move");
            AddItem.Click += AddItem_Click;
            RemoveItem.Click += RemoveItem_Click;
            MoveItem.Click += MoveItem_Click;

            CustomerMenu.Items.Add(AddItem);
            CustomerMenu.Items.Add(RemoveItem);
            CustomerMenu.Items.Add(MoveItem);

            lvActive.ContextMenuStrip = CustomerMenu;
            lvInactive.ContextMenuStrip = CustomerMenu;

            // ===== ADD TABS =====
            tabMain.TabPages.Add(tabActive);
            tabMain.TabPages.Add(tabInactive);

            // ===== IMPORTANT: ADD CONTROLS IN CORRECT ORDER =====

            // 1. Fill FIRST
            this.Controls.Add(tabMain);

            // 2. Bottom SECOND
            this.Controls.Add(actionPanel);

            // 3. Top LAST (so it stays visible)
            this.Controls.Add(topPanel);
        }
        // ====== Menu Customer ======

        private void MoveItem_Click(object sender, EventArgs e)
        {
            PerformMoveAction();
        }

        private void RemoveItem_Click(object sender, EventArgs e)
        {
            PerformRemoveCustomer();
        }

        private void AddItem_Click(object sender, EventArgs e)
        {
            PerformAddCustomerAction();
        }

        private void MoveCustomer(ListView lv)
        {
            if (lv.SelectedItems.Count !=0)
            {
                ListViewItem customer = lv.SelectedItems[0];
                string state = customer.SubItems[3].Text;
                if (state == "Active")
                    state = "Inactive";
                else
                    state = "Active";

                    AddCustomerToListView(customer.SubItems[0].Text, customer.SubItems[1].Text, customer.SubItems[2].Text
                        , state);
                   RemoveCustomer(lv);
            }
  
        }
        private void PerformMoveAction()
        {
            if (tabMain.SelectedTab == tabActive)
                MoveCustomer(lvActive);
            else
                MoveCustomer(lvInactive);
        }
        private void BtnMove_Click(object sender, EventArgs e)
        {

            PerformMoveAction();
        }

        private void RemoveCustomer(ListView lv)
        {
            while (lv.SelectedItems.Count !=0)
            {
                lv.SelectedItems[0].Remove();
            }
        }
        
        private void PerformRemoveCustomer()
        {
            if (tabMain.SelectedTab == tabActive)
                RemoveCustomer(lvActive);
            else
                RemoveCustomer(lvInactive);

        }
        private void BtnRemove_Click(object sender, EventArgs e)
        {
            PerformRemoveCustomer();


        }

        private void AddCustomerToListView(string name,string phone,string email,string statu)
        {
            ListViewItem customer = new ListViewItem(name);
            customer.SubItems.Add(phone);
            customer.SubItems.Add(email);
            customer.SubItems.Add(statu);
            if (statu.ToLower() == "active")
                lvActive.Items.Add(customer);
            else
                lvInactive.Items.Add(customer);

        }
        private bool CheckBeforeAdding()
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(Phone)
                || string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(status))
            {
                return false;
            }
            return true;
        }
        private void PerformAddCustomerAction()
        {
            Form2 frm2 = new Form2(this);
            
            frm2.ShowDialog();
            if (CheckBeforeAdding())
                AddCustomerToListView(name, Phone, Email, status);
        }
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            PerformAddCustomerAction();

        }

        private void LoadCustomers()
        {
            AddCustomerToListView("Ahmed Benali", "0551234567", "ahmed@gmail.com", "Active");
            AddCustomerToListView("Sara Moumen", "0669876543", "sara@yahoo.com", "Active");
            AddCustomerToListView("Yacine Boudiaf", "0774561238", "yacine@hotmail.com", "Active");
            AddCustomerToListView("Lina Kaci", "0559988776", "lina@gmail.com", "Active");
            AddCustomerToListView("Karim Meziane", "0661122334", "karim@yahoo.com", "Active");
            AddCustomerToListView("Nadia Ferhat", "0773344556", "nadia@hotmail.com", "Active");
            AddCustomerToListView("Walid Mansouri", "0557788990", "walid@gmail.com", "Active");
            AddCustomerToListView("Houda Benyahia", "0663344556", "houda@yahoo.com", "Active");
            AddCustomerToListView("Anis Rahmani", "0776655443", "anis@hotmail.com", "Active");

            AddCustomerToListView("Amine Zerrouki", "0556677889", "amine@gmail.com", "Inactive");
            AddCustomerToListView("Sofia Belkacem", "0662233445", "sofia@yahoo.com", "Inactive");
            AddCustomerToListView("Rachid Hamidi", "0778899001", "rachid@hotmail.com", "Inactive");
            AddCustomerToListView("Imane Cherif", "0554433221", "imane@gmail.com", "Inactive");
            AddCustomerToListView("Samir Touati", "0665566778", "samir@yahoo.com", "Inactive");
            AddCustomerToListView("Hichem Allal", "0771122334", "hichem@hotmail.com", "Inactive");
            AddCustomerToListView("Nour Eddine Saadi", "0551122445", "nour@gmail.com", "Inactive");
            AddCustomerToListView("Khadidja Bensalem", "0667788991", "khadidja@yahoo.com", "Inactive");
            AddCustomerToListView("Bilal Touil", "0772233445", "bilal@hotmail.com", "Inactive");
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
