using System.Drawing;
using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    public class ModulePageForm : Form
    {
        protected readonly TabControl TabControl;
        protected readonly TabPage ListTab;
        protected readonly TabPage FormTab;
        protected readonly DataGridView Grid;
        protected readonly TextBox SearchBox;
        protected readonly Panel FormContent;
        protected readonly FlowLayoutPanel Toolbar;
        protected readonly Button BtnSave;
        protected readonly Button BtnDelete;
        protected readonly Button BtnReset;
        protected int EditId;

        public ModulePageForm(string title, string breadcrumb, string listTabText, string formTabText)
        {
            EmbeddedPageHelper.PrepareForm(this);

            var (shell, contentArea) = SimUiHelper.CreatePageShell(title, breadcrumb);

            TabControl = new TabControl();
            SimUiHelper.StyleTabControl(TabControl);
            TabControl.Dock = DockStyle.Fill;

            ListTab = new TabPage(listTabText) { BackColor = SimUiHelper.Background };
            FormTab = new TabPage(formTabText) { BackColor = SimUiHelper.Background };
            TabControl.TabPages.Add(ListTab);
            TabControl.TabPages.Add(FormTab);

            Toolbar = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                MinimumSize = new Size(0, 52),
                Padding = new Padding(12, 10, 12, 8),
                BackColor = Color.FromArgb(250, 252, 250)
            };

            var searchPanel = SimUiHelper.CreateSearchBox(out var searchBox);
            SearchBox = searchBox;
            SearchBox.TextChanged += (_, _) => ApplySearch();

            var btnNew = SimUiHelper.CreateToolbarButton("+ New", primary: true);
            btnNew.Click += (_, _) =>
            {
                ClearForm();
                TabControl.SelectedTab = FormTab;
            };

            Toolbar.Controls.Add(searchPanel);
            Toolbar.Controls.Add(btnNew);

            Grid = new DataGridView { Dock = DockStyle.Fill };
            SimUiHelper.StyleDataGrid(Grid);
            Grid.CellClick += Grid_CellClick;

            var card = SimUiHelper.CreateTableCard();
            var cardBody = new Panel { Dock = DockStyle.Fill };
            var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 0) };
            gridHost.Controls.Add(Grid);
            cardBody.Controls.Add(gridHost);
            cardBody.Controls.Add(Toolbar);
            card.Controls.Add(cardBody);

            ListTab.Padding = new Padding(12, 8, 12, 12);
            ListTab.Controls.Add(card);

            FormContent = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = SimUiHelper.Card,
                Padding = new Padding(24, 20, 24, 20)
            };
            FormContent.Paint += (_, e) =>
            {
                using var pen = new Pen(SimUiHelper.Border);
                e.Graphics.DrawRectangle(pen, 0, 0, FormContent.Width - 1, FormContent.Height - 1);
            };

            BtnSave = new Button();
            BtnDelete = new Button();
            BtnReset = new Button();
            SimUiHelper.StylePrimaryButton(BtnSave, "Save");
            SimUiHelper.StyleDangerButton(BtnDelete, "Delete");
            SimUiHelper.StyleSecondaryButton(BtnReset, "Reset");

            var formCard = SimUiHelper.CreateTableCard();
            var formWrapper = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            formWrapper.Controls.Add(SimUiHelper.CreateFormActions(BtnSave, BtnDelete, BtnReset));
            formWrapper.Controls.Add(FormContent);
            formCard.Controls.Add(formWrapper);

            FormTab.Padding = new Padding(12, 8, 12, 12);
            FormTab.Controls.Add(formCard);

            contentArea.Controls.Add(TabControl);
            Controls.Add(shell);

            Load += (_, _) => RefreshGrid();
        }

        protected ComboBox AddFilterCombo(params string[] items)
        {
            var cmb = SimUiHelper.CreateComboBox(items);
            cmb.Width = 160;
            cmb.Margin = new Padding(0, 0, 8, 0);
            Toolbar.Controls.Add(cmb);
            return cmb;
        }

        protected void AddExportButton()
        {
            var btn = SimUiHelper.CreateToolbarButton("Export");
            Toolbar.Controls.Add(btn);
        }

        protected void SetGridColumns(params string[] headers)
        {
            Grid.Columns.Clear();
            foreach (var h in headers)
            {
                Grid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = h.ToUpperInvariant(),
                    Name = "col" + h.Replace(" ", "").Replace("(", "").Replace(")", "")
                });
            }
            SimUiHelper.AddActionColumns(Grid, TabControl);
        }

        protected TableLayoutPanel BuildFormGrid(int columns, int rows)
        {
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = columns,
                RowCount = rows,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Width = FormContent.ClientSize.Width - 48
            };
            for (int i = 0; i < columns; i++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
            for (int i = 0; i < rows; i++)
                table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            return table;
        }

        protected void PlaceField(TableLayoutPanel table, int col, int row, string label, Control input, bool required = false, int colSpan = 1)
        {
            var wrap = new Panel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(6, 6, 6, 10) };
            var lbl = SimUiHelper.CreateFieldLabel(label, required);
            lbl.Dock = DockStyle.Top;
            input.Dock = DockStyle.Top;
            input.Margin = new Padding(0, 4, 0, 0);
            wrap.Controls.Add(input);
            wrap.Controls.Add(lbl);
            table.Controls.Add(wrap, col, row);
            if (colSpan > 1)
                table.SetColumnSpan(wrap, colSpan);
        }

        protected void WireCrud(Action save, Action delete, Action reset)
        {
            BtnSave.Click += (_, _) => save();
            BtnDelete.Click += (_, _) => delete();
            BtnReset.Click += (_, _) => reset();
        }

        protected virtual void RefreshGrid() { }

        protected virtual void ClearForm()
        {
            EditId = 0;
        }

        protected virtual void LoadRowToForm(int id) { }

        protected virtual void ApplySearch() { }

        protected void ShowMsg(string text, bool ok)
        {
            MessageBox.Show(text, ok ? "Done" : "Validation", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        protected bool ConfirmDelete()
        {
            return MessageBox.Show("Delete this record?", "Confirm", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        protected int GetRowId(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= Grid.Rows.Count) return 0;
            var cell = Grid.Rows[rowIndex].Cells[0].Value;
            if (cell == null) return 0;
            return int.TryParse(cell.ToString(), out int id) ? id : 0;
        }

        protected string GetRadioText(FlowLayoutPanel panel)
        {
            foreach (Control c in panel.Controls)
                if (c is RadioButton rb && rb.Checked)
                    return rb.Text;
            return "";
        }

        protected void SetRadioText(FlowLayoutPanel panel, string text)
        {
            foreach (Control c in panel.Controls)
                if (c is RadioButton rb)
                    rb.Checked = rb.Text.Equals(text, StringComparison.OrdinalIgnoreCase);
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string col = Grid.Columns[e.ColumnIndex].Name;
            if (col == "colEdit")
            {
                int id = GetRowId(e.RowIndex);
                if (id > 0)
                {
                    LoadRowToForm(id);
                    TabControl.SelectedTab = FormTab;
                }
            }
            else if (col == "colDelete")
            {
                int id = GetRowId(e.RowIndex);
                if (id > 0 && ConfirmDelete())
                    DeleteById(id);
            }
        }

        protected virtual void DeleteById(int id) { }
    }
}
