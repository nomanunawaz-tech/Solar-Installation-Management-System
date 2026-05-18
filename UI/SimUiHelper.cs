using System.Drawing;
using System.Windows.Forms;
using FinalProject_G29.Properties;

namespace FinalProject_G29.UI
{
    internal static class SimUiHelper
    {
        public static readonly Color Primary = Color.FromArgb(26, 92, 56);
        public static readonly Color PrimaryLight = Color.FromArgb(45, 138, 87);
        public static readonly Color PrimaryDark = Color.FromArgb(15, 61, 38);
        public static readonly Color TextMuted = Color.FromArgb(90, 122, 101);
        public static readonly Color Background = Color.FromArgb(244, 246, 243);
        public static readonly Color Card = Color.White;
        public static readonly Color Border = Color.FromArgb(216, 228, 220);
        public static readonly Color Danger = Color.FromArgb(192, 57, 43);
        public static readonly Color Success = Color.FromArgb(30, 132, 73);
        public static readonly Color Warning = Color.FromArgb(214, 137, 16);

        public static void StyleTabControl(TabControl tabs)
        {
            tabs.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            tabs.ItemSize = new Size(160, 38);
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.Padding = new Point(12, 8);
            tabs.BackColor = Background;
            tabs.Margin = new Padding(0, 4, 0, 0);
        }

        /// <summary>Page shell: header on top + content area below with gap so subtitle never overlaps tabs.</summary>
        public static (Panel Shell, Panel Content) CreatePageShell(string title, string breadcrumb)
        {
            var shell = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Background,
                Padding = Padding.Empty
            };

            var header = CreateHeader(title, breadcrumb);
            var content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Background,
                Padding = new Padding(0, 8, 0, 0)
            };

            shell.Controls.Add(content);
            shell.Controls.Add(header);
            return (shell, content);
        }

        public static Panel CreateHeader(string title, string breadcrumb)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 98,
                BackColor = Card,
                Padding = new Padding(20, 16, 20, 18)
            };
            panel.Paint += (_, e) =>
            {
                using var pen = new Pen(Border);
                e.Graphics.DrawLine(pen, 0, panel.Height - 1, panel.Width, panel.Height - 1);
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                AutoSize = false,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));

            var titleLbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 46, 34),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft
            };
            var crumbLbl = new Label
            {
                Text = breadcrumb,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = TextMuted,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                Padding = new Padding(0, 2, 0, 0)
            };

            layout.Controls.Add(titleLbl, 0, 0);
            layout.Controls.Add(crumbLbl, 0, 1);
            panel.Controls.Add(layout);
            return panel;
        }

        public static Panel CreateTableCard()
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Card,
                Padding = new Padding(1)
            };
            card.Paint += (_, e) =>
            {
                var g = e.Graphics;
                using var borderPen = new Pen(Border);
                using var shadowBrush = new SolidBrush(Color.FromArgb(12, 26, 92, 56));
                g.FillRectangle(shadowBrush, 2, 2, card.Width - 2, card.Height - 2);
                g.DrawRectangle(borderPen, 0, 0, card.Width - 1, card.Height - 1);
            };
            return card;
        }

        public static Panel CreateSearchBox(out TextBox textBox)
        {
            var panel = new Panel
            {
                Size = new Size(280, 34),
                Margin = new Padding(0, 0, 10, 0),
                BackColor = Card
            };
            panel.Paint += (_, e) =>
            {
                using var pen = new Pen(Border);
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };

            var icon = new Label
            {
                Text = "🔍",
                AutoSize = true,
                Location = new Point(10, 7),
                Font = new Font("Segoe UI", 9F)
            };
            textBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(34, 7),
                Size = new Size(238, 23)
            };
            panel.Controls.Add(textBox);
            panel.Controls.Add(icon);
            return panel;
        }

        public static void AddActionColumns(DataGridView grid, TabControl? editSwitchTabs = null)
        {
            if (grid.Columns.Contains("colEdit")) return;

            var editCol = new DataGridViewImageColumn
            {
                Name = "colEdit",
                HeaderText = "EDIT",
                Image = Resources.edit,
                Width = 44,
                MinimumWidth = 44,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                ReadOnly = true
            };
            editCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            editCol.DefaultCellStyle.Padding = new Padding(4, 4, 4, 4);

            var delCol = new DataGridViewImageColumn
            {
                Name = "colDelete",
                HeaderText = "DELETE",
                Image = Resources.recycle_bin,
                Width = 44,
                MinimumWidth = 44,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                ReadOnly = true
            };
            delCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            delCol.DefaultCellStyle.Padding = new Padding(4, 4, 4, 4);

            grid.Columns.Add(editCol);
            grid.Columns.Add(delCol);

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                row.Cells["colEdit"].Value = Resources.edit;
                row.Cells["colDelete"].Value = Resources.recycle_bin;
            }

            grid.CellClick -= Grid_ActionCellClick;
            grid.CellClick += Grid_ActionCellClick;

            void Grid_ActionCellClick(object? s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                var colName = grid.Columns[e.ColumnIndex].Name;
                if (colName == "colEdit")
                {
                    if (editSwitchTabs != null && editSwitchTabs.TabPages.Count > 1)
                        editSwitchTabs.SelectedIndex = 1;
                }
                else if (colName == "colDelete")
                {
                    var result = MessageBox.Show(
                        "Are you sure you want to delete this record?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes && e.RowIndex < grid.Rows.Count)
                        grid.Rows.RemoveAt(e.RowIndex);
                }
            }
        }

        public static void FillActionCells(DataGridView grid)
        {
            if (!grid.Columns.Contains("colEdit")) return;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                row.Cells["colEdit"].Value = Resources.edit;
                row.Cells["colDelete"].Value = Resources.recycle_bin;
            }
        }

        public static void StylePrimaryButton(Button btn, string text)
        {
            btn.Text = text;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Primary;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        }

        public static void StyleSecondaryButton(Button btn, string text)
        {
            btn.Text = text;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Border;
            btn.FlatAppearance.BorderSize = 1;
            btn.BackColor = Card;
            btn.ForeColor = Primary;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9F);
        }

        public static void StyleDangerButton(Button btn, string text)
        {
            btn.Text = text;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Danger;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9F);
        }

        public static void StyleDataGrid(DataGridView grid)
        {
            grid.BackgroundColor = Card;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(230, 238, 232);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 244, 241);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 44;
            grid.RowTemplate.Height = 42;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(26, 46, 34);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 245, 236);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(26, 46, 34);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 250);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        public static Label CreateFieldLabel(string text, bool required = false)
        {
            return new Label
            {
                AutoSize = true,
                Text = required ? text + " *" : text,
                ForeColor = TextMuted,
                Font = new Font("Segoe UI", 9F),
                Margin = new Padding(0, 0, 0, 4)
            };
        }

        public static TextBox CreateTextBox(string placeholder = "")
        {
            return new TextBox
            {
                Font = new Font("Segoe UI", 9F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = placeholder,
                Dock = DockStyle.Top,
                Height = 32
            };
        }

        public static ComboBox CreateComboBox(params string[] items)
        {
            var cmb = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F),
                Dock = DockStyle.Top,
                Height = 32
            };
            cmb.Items.AddRange(items);
            if (items.Length > 0) cmb.SelectedIndex = 0;
            return cmb;
        }

        public static FlowLayoutPanel CreateFormActions(params Button[] buttons)
        {
            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 58,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(16, 11, 16, 11),
                BackColor = Color.FromArgb(250, 252, 250),
                WrapContents = false
            };
            bar.Paint += (_, e) =>
            {
                using var pen = new Pen(Border);
                e.Graphics.DrawLine(pen, 0, 0, bar.Width, 0);
            };
            foreach (var btn in buttons)
            {
                btn.Size = new Size(Math.Max(110, btn.Text.Length * 9), 36);
                btn.Margin = new Padding(8, 0, 0, 0);
                bar.Controls.Add(btn);
            }
            return bar;
        }

        public static Button CreateToolbarButton(string text, bool primary = false)
        {
            var btn = new Button();
            if (primary) StylePrimaryButton(btn, text);
            else StyleSecondaryButton(btn, text);
            btn.Size = new Size(Math.Max(90, text.Length * 8 + 24), 34);
            btn.Margin = new Padding(0, 0, 8, 0);
            return btn;
        }
    }
}
