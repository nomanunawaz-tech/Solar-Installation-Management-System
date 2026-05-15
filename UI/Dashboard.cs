using FinalProject_G29.UI;

namespace FinalProject_G29
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
        }


        private void LoadChildForm(Form childForm)
        {
            // 1. Clean up the panel if a form is already there
            if (this.mainContentPanel.Controls.Count > 0)
                this.mainContentPanel.Controls.RemoveAt(0);

            // 2. Set form properties for embedding
            childForm.TopLevel = false;          // Critical: allows embedding
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;    // Make it fit the panel

            // 3. Add and Show
            this.mainContentPanel.Controls.Add(childForm);
            this.mainContentPanel.Tag = childForm;
            childForm.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            LoadChildForm(new CustomerUI());
        }

        private void mainContentPanel_Paint(object sender, PaintEventArgs e)
        {
            //File.Show(btnFile, new Point(0, btnFile.Height));
        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }



        private void btnFile_MouseHover(object sender, EventArgs e)
        {
            File.Show(btnFile, new Point(0, btnFile.Height));

        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadChildForm(new InstallationUI());

        }
    }
}
