using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    public partial class PrpertiesUI : Form
    {
        string selectedFilePath = "";
        public PrpertiesUI()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                // Only show PDFs and Images
                ofd.Filter = "Documents (*.pdf;*.jpg;*.png)|*.pdf;*.jpg;*.png";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Save the full path to our variable
                    selectedFilePath = ofd.FileName;

                    // Change the text to show the filename so the user knows it worked
                    label8.Text = "📄 " + System.IO.Path.GetFileName(selectedFilePath);
                    label8.ForeColor = Color.DarkGreen;
                }
            }
        }

        private void pnlUpload_Paint(object sender, PaintEventArgs e)
        {
            using (Pen p = new Pen(Color.FromArgb(0, 62, 41), 1))
            {
                p.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                e.Graphics.DrawRectangle(p, 0, 0, pnlUpload.Width - 1, pnlUpload.Height - 1);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(selectedFilePath))
            {
                string folder = Path.Combine(Application.StartupPath, "Uploads");

                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                string destFile = Path.Combine(folder, Path.GetFileName(selectedFilePath));

                File.Copy(selectedFilePath, destFile, true);

                MessageBox.Show("Property saved and file uploaded to: " + folder);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void PrpertiesUI_Load(object sender, EventArgs e)
        {
            // Set background colors
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.GridColor = Color.FromArgb(235, 235, 235);

            // Header Styling
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(127, 140, 141);
            dataGridView1.ColumnHeadersHeight = 45;

            // Row Styling
            dataGridView1.RowTemplate.Height = 50;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 245, 241);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;
        }
    }
}
