using FinalProject_G29.UI;

namespace FinalProject_G29
{
    public partial class Dashboard : Form
    {
        private Form? _activeChild;

        public Dashboard()
        {
            InitializeComponent();
            mainContentPanel.BackColor = SimUiHelper.Background;
            mainContentPanel.Padding = Padding.Empty;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            AlignSidebarNavigation();
        }

        private void AlignSidebarNavigation()
        {
            const int navLeft = 10;
            const int navWidth = 256;
            const int navHeight = 36;
            const int gap = 6;

            StyleSectionLabel(label1, 72);
            int y = 94;
            y = PlaceNav(button1, navLeft, y, navWidth, navHeight, gap);

            StyleSectionLabel(label3, y);
            y += 28;

            var navButtons = new[]
            {
                button12, button2, button3, button4, button5, button6,
                button7, button8, button9, button10, button11
            };
            foreach (var btn in navButtons)
                y = PlaceNav(btn, navLeft, y, navWidth, navHeight, gap);

            // Brand row alignment
            pictureBox1.Location = new Point(14, 12);
            pictureBox1.Size = new Size(52, 52);
            label14.Location = new Point(72, 22);
            label14.TextAlign = ContentAlignment.MiddleLeft;
        }

        private static void StyleSectionLabel(Label lbl, int y)
        {
            lbl.Location = new Point(14, y);
            lbl.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(140, 180, 155);
            lbl.AutoSize = true;
        }

        private static int PlaceNav(Button btn, int x, int y, int w, int h, int gap)
        {
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, h);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(10, 0, 0, 0);
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn.Cursor = Cursors.Hand;
            btn.BackColor = Color.FromArgb(18, 43, 28);
            btn.ForeColor = Color.FromArgb(220, 240, 228);
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btn.Margin = Padding.Empty;
            return y + h + gap;
        }

        private void LoadChildForm(Form childForm)
        {
            if (_activeChild != null)
            {
                mainContentPanel.Controls.Remove(_activeChild);
                _activeChild.Dispose();
                _activeChild = null;
            }

            EmbeddedPageHelper.PrepareForm(childForm);
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            mainContentPanel.Controls.Add(childForm);
            _activeChild = childForm;
            childForm.Show();
            childForm.BringToFront();
        }

        private void button2_Click(object sender, EventArgs e) => LoadChildForm(new PropertiesUI());
        private void button12_Click(object sender, EventArgs e) => LoadChildForm(new CustomerUI());
        private void button3_Click(object sender, EventArgs e) => LoadChildForm(new InstallationUI());
        private void button4_Click(object sender, EventArgs e) => LoadChildForm(new WorkOrderUI());
        private void button5_Click(object sender, EventArgs e) => LoadChildForm(new PermitUI());
        private void button6_Click(object sender, EventArgs e) => LoadChildForm(new InspectionUI());
        private void button7_Click(object sender, EventArgs e) => LoadChildForm(new InvoiceUI());
        private void button8_Click(object sender, EventArgs e) => LoadChildForm(new PaymentUI());
        private void button9_Click(object sender, EventArgs e) => LoadChildForm(new EnergyReadingUI());
        private void button10_Click(object sender, EventArgs e) => LoadChildForm(new ProductCatalogUI());
        private void button11_Click(object sender, EventArgs e) => LoadChildForm(new TechnicianUI());

        private void label1_Click(object sender, EventArgs e) { }
        private void mainContentPanel_Paint(object sender, PaintEventArgs e) { }
        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e) { }
        private void btnFile_MouseHover(object sender, EventArgs e) => File.Show(btnFile, new Point(0, btnFile.Height));
        private void button13_Click(object sender, EventArgs e) { }
    }
}
