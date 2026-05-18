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

            var btnNew = SimUiHelper.CreateToolbarButton("+ New", primary: true);
            btnNew.Click += (_, _) => TabControl.SelectedTab = FormTab;

            Toolbar.Controls.Add(searchPanel);
            Toolbar.Controls.Add(btnNew);

            Grid = new DataGridView { Dock = DockStyle.Fill };
            SimUiHelper.StyleDataGrid(Grid);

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

            var btnSave = new Button();
            var btnDelete = new Button();
            var btnReset = new Button();
            SimUiHelper.StylePrimaryButton(btnSave, "💾 Save");
            SimUiHelper.StyleDangerButton(btnDelete, "Delete");
            SimUiHelper.StyleSecondaryButton(btnReset, "Reset");

            var formCard = SimUiHelper.CreateTableCard();
            var formWrapper = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            formWrapper.Controls.Add(SimUiHelper.CreateFormActions(btnSave, btnDelete, btnReset));
            formWrapper.Controls.Add(FormContent);
            formCard.Controls.Add(formWrapper);

            FormTab.Padding = new Padding(12, 8, 12, 12);
            FormTab.Controls.Add(formCard);

            contentArea.Controls.Add(TabControl);
            Controls.Add(shell);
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

        protected void AddSampleRows(params string[][] rows)
        {
            foreach (var row in rows)
                Grid.Rows.Add(row);
            SimUiHelper.FillActionCells(Grid);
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
            wrap.Controls.Add(lbl);
            wrap.Controls.Add(input);
            table.Controls.Add(wrap, col, row);
            if (colSpan > 1)
                table.SetColumnSpan(wrap, colSpan);
        }
    }
}
