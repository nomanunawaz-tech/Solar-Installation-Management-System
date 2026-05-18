using System.Drawing;
using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    public class InspectionUI : Form
    {
        public InspectionUI()
        {
            EmbeddedPageHelper.PrepareForm(this);

            var (shell, contentArea) = SimUiHelper.CreatePageShell("Inspections", "Manage system inspections");

            var tabControl = new TabControl();
            SimUiHelper.StyleTabControl(tabControl);
            tabControl.Dock = DockStyle.Fill;

            var listTab = new TabPage("Inspection List") { BackColor = SimUiHelper.Background };
            var formTab = new TabPage("Add / Edit Inspection") { BackColor = SimUiHelper.Background };

            var grid = new DataGridView();
            grid.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "#", Name = "id" },
                new DataGridViewTextBoxColumn { HeaderText = "INSTALLATION", Name = "inst" },
                new DataGridViewTextBoxColumn { HeaderText = "TECHNICIAN", Name = "tech" },
                new DataGridViewTextBoxColumn { HeaderText = "DATE", Name = "date" },
                new DataGridViewTextBoxColumn { HeaderText = "RESULT", Name = "result" },
                new DataGridViewTextBoxColumn { HeaderText = "NEXT DUE", Name = "next" }
            );
            grid.Rows.Add("INS-001", "IN-001", "Usman Ali", "2025-01-15", "Pass", "2025-07-15");
            grid.Rows.Add("INS-002", "IN-002", "Hamid Shah", "2025-03-10", "Conditional", "2025-06-10");

            var btnNew = SimUiHelper.CreateToolbarButton("+ New", primary: true);
            btnNew.Click += (_, _) => tabControl.SelectedTab = formTab;

            EmbeddedPageHelper.SetupListTab(listTab, grid, new Control[] { btnNew }, tabControl);

            var formLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(8)
            };
            formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            formLayout.Controls.Add(CreatePanel("Inspection Details", BuildDetailsForm()), 0, 0);
            formLayout.Controls.Add(CreatePanel("Checklist & Findings", BuildChecklistForm()), 1, 0);

            var btnSave = new Button();
            var btnDelete = new Button();
            var btnReset = new Button();
            SimUiHelper.StylePrimaryButton(btnSave, "💾 Save Inspection");
            SimUiHelper.StyleDangerButton(btnDelete, "Delete");
            SimUiHelper.StyleSecondaryButton(btnReset, "Reset");

            var formCard = SimUiHelper.CreateTableCard();
            var formWrapper = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            formWrapper.Controls.Add(SimUiHelper.CreateFormActions(btnSave, btnDelete, btnReset));
            formWrapper.Controls.Add(formLayout);
            formCard.Controls.Add(formWrapper);

            formTab.Padding = new Padding(12, 8, 12, 12);
            formTab.Controls.Add(formCard);

            tabControl.TabPages.Add(listTab);
            tabControl.TabPages.Add(formTab);

            contentArea.Controls.Add(tabControl);
            Controls.Add(shell);
        }

        private static Panel CreatePanel(string title, Control content)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SimUiHelper.Card,
                Padding = new Padding(14),
                Margin = new Padding(4)
            };
            panel.Paint += (_, e) =>
            {
                using var pen = new Pen(SimUiHelper.Border);
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };

            var header = new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = SimUiHelper.Primary,
                Dock = DockStyle.Top,
                Height = 28
            };
            content.Dock = DockStyle.Fill;
            panel.Controls.Add(content);
            panel.Controls.Add(header);
            return panel;
        }

        private static Panel BuildDetailsForm()
        {
            var p = new Panel { AutoScroll = true, Padding = new Padding(0, 8, 0, 0) };
            int y = 8;
            void Add(string label, Control c, bool req = false)
            {
                var lbl = SimUiHelper.CreateFieldLabel(label, req);
                lbl.Location = new Point(0, y);
                c.Location = new Point(0, y + 22);
                c.Width = 280;
                p.Controls.Add(lbl);
                p.Controls.Add(c);
                y += 58;
            }
            Add("Installation", SimUiHelper.CreateComboBox("-- Select --", "IN-001", "IN-002"), true);
            Add("Inspector (Technician)", SimUiHelper.CreateComboBox("-- Assign Inspector --", "Usman Ali", "Hamid Shah"), true);
            Add("Inspection Date", new DateTimePicker { Format = DateTimePickerFormat.Short }, true);
            Add("Next Due Date", new DateTimePicker { Format = DateTimePickerFormat.Short });
            Add("Result", SimUiHelper.CreateComboBox("-- Select Result --", "Pass", "Fail", "Conditional", "Pending"), true);
            return p;
        }

        private static Panel BuildChecklistForm()
        {
            var p = new Panel { AutoScroll = true, Padding = new Padding(0, 8, 0, 0) };
            var checks = new FlowLayoutPanel
            {
                Location = new Point(0, 8),
                Size = new Size(500, 120),
                WrapContents = true
            };
            foreach (var item in new[] { "Panel condition OK", "Inverter functioning", "Wiring & connections", "Battery check (if any)", "Mounting structure", "Net meter reading", "Safety isolators", "Ground connections" })
                checks.Controls.Add(new CheckBox { Text = item, AutoSize = true, Checked = item is "Panel condition OK" or "Inverter functioning" or "Wiring & connections" or "Mounting structure" or "Ground connections" });

            var lbl = SimUiHelper.CreateFieldLabel("Detailed Findings");
            lbl.Location = new Point(0, 140);
            var txt = new TextBox
            {
                Multiline = true,
                Location = new Point(0, 166),
                Size = new Size(500, 90),
                PlaceholderText = "Describe inspection findings..."
            };
            p.Controls.Add(checks);
            p.Controls.Add(lbl);
            p.Controls.Add(txt);
            return p;
        }
    }
}
