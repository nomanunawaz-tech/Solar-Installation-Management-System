using System.Drawing;
using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    public partial class InstallationUI : Form
    {
        public InstallationUI()
        {
            InitializeComponent();
            ApplyEmbeddedLayout();
            SetupListGrid();
            AddInstallationItemsTab();
        }

        private void ApplyEmbeddedLayout()
        {
            EmbeddedPageHelper.ApplyStandardLayout(
                this, tabControl1, "Installations", "Manage solar installation records",
                label1, label2);

            panel2.Dispose();

            List.Controls.Remove(dataGridView1);

            var btnNew = SimUiHelper.CreateToolbarButton("+ New", primary: true);
            btnNew.Click += (_, _) => tabControl1.SelectedIndex = 1;

            var statusFilter = SimUiHelper.CreateComboBox("All Statuses", "Active", "Pending", "On Hold", "Cancelled");
            statusFilter.Width = 140;
            statusFilter.Margin = new Padding(0, 0, 8, 0);

            EmbeddedPageHelper.SetupListTab(
                List, dataGridView1,
                new Control[] { statusFilter, btnNew },
                tabControl1);
        }

        private void SetupListGrid()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "#", Name = "colId" },
                new DataGridViewTextBoxColumn { HeaderText = "PROPERTY", Name = "colProp" },
                new DataGridViewTextBoxColumn { HeaderText = "INSTALL DATE", Name = "colDate" },
                new DataGridViewTextBoxColumn { HeaderText = "CAPACITY (KW)", Name = "colCap" },
                new DataGridViewTextBoxColumn { HeaderText = "TOTAL COST (PKR)", Name = "colCost" },
                new DataGridViewTextBoxColumn { HeaderText = "WARRANTY EXPIRY", Name = "colWar" },
                new DataGridViewTextBoxColumn { HeaderText = "STATUS", Name = "colStatus" }
            );
            dataGridView1.Rows.Clear();
            dataGridView1.Rows.Add("IN-001", "PR-001 / Ahmed", "2024-01-15", "10", "850,000", "2034-01-15", "Active");
            dataGridView1.Rows.Add("IN-002", "PR-002 / Sara", "2024-03-20", "7", "600,000", "2034-03-20", "Pending");
            SimUiHelper.AddActionColumns(dataGridView1, tabControl1);
            SimUiHelper.FillActionCells(dataGridView1);
            List.Text = "Installation List";
            tabPage1.Text = "Add / Edit Installation";
        }

        private void AddInstallationItemsTab()
        {
            var itemsTab = new TabPage("Installation Items") { BackColor = SimUiHelper.Background, Padding = new Padding(12, 8, 12, 12) };

            var itemsGrid = new DataGridView { Dock = DockStyle.Fill };
            SimUiHelper.StyleDataGrid(itemsGrid);
            itemsGrid.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "#", Name = "iNum" },
                new DataGridViewTextBoxColumn { HeaderText = "PRODUCT", Name = "iProd" },
                new DataGridViewTextBoxColumn { HeaderText = "TYPE", Name = "iType" },
                new DataGridViewTextBoxColumn { HeaderText = "QTY", Name = "iQty" },
                new DataGridViewTextBoxColumn { HeaderText = "UNIT PRICE", Name = "iPrice" },
                new DataGridViewTextBoxColumn { HeaderText = "TOTAL", Name = "iTotal" },
                new DataGridViewTextBoxColumn { HeaderText = "SERIAL #", Name = "iSerial" }
            );
            itemsGrid.Rows.Add("1", "Jinko Solar 550W", "Panel", "20", "PKR 12,000", "PKR 240,000", "JK-550-2024-001");
            itemsGrid.Rows.Add("2", "Growatt 10kW Inverter", "Inverter", "1", "PKR 180,000", "PKR 180,000", "GR-10K-5521");
            SimUiHelper.AddActionColumns(itemsGrid);

            var card = SimUiHelper.CreateTableCard();
            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                Padding = new Padding(12, 10, 12, 8),
                BackColor = Color.FromArgb(250, 252, 250)
            };
            var lblTitle = new Label
            {
                Text = "Installation Items — IN-001",
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 6, 12, 0)
            };
            var btnAdd = SimUiHelper.CreateToolbarButton("+ Add Item", primary: true);
            toolbar.Controls.Add(lblTitle);
            toolbar.Controls.Add(btnAdd);

            var gridHost = new Panel { Dock = DockStyle.Fill };
            gridHost.Controls.Add(itemsGrid);
            var cardBody = new Panel { Dock = DockStyle.Fill };
            cardBody.Controls.Add(gridHost);
            cardBody.Controls.Add(toolbar);
            card.Controls.Add(cardBody);

            var itemFormCard = SimUiHelper.CreateTableCard();
            itemFormCard.Dock = DockStyle.Bottom;
            itemFormCard.Height = 140;
            var formPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 12, 16, 12) };
            var table = new TableLayoutPanel { ColumnCount = 3, Dock = DockStyle.Top, Height = 70 };
            for (int i = 0; i < 3; i++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            table.Controls.Add(WrapField("Product", SimUiHelper.CreateComboBox("-- Select Product --", "Jinko 550W Panel")), 0, 0);
            table.Controls.Add(WrapField("Quantity", SimUiHelper.CreateTextBox("0")), 1, 0);
            table.Controls.Add(WrapField("Serial Number", SimUiHelper.CreateTextBox("SN-XXXX")), 2, 0);
            var btnSave = SimUiHelper.CreateToolbarButton("💾 Save Item", primary: true);
            btnSave.Location = new Point(16, 82);
            formPanel.Controls.Add(btnSave);
            formPanel.Controls.Add(table);
            itemFormCard.Controls.Add(formPanel);

            var container = new Panel { Dock = DockStyle.Fill };
            container.Controls.Add(itemFormCard);
            container.Controls.Add(card);
            itemsTab.Controls.Add(container);
            tabControl1.TabPages.Add(itemsTab);
        }

        private static Panel WrapField(string label, Control input)
        {
            var p = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4) };
            var lbl = SimUiHelper.CreateFieldLabel(label, label == "Product");
            lbl.Dock = DockStyle.Top;
            input.Dock = DockStyle.Top;
            p.Controls.Add(input);
            p.Controls.Add(lbl);
            return p;
        }

        private void panel2_Paint(object sender, PaintEventArgs e) { }
    }
}
