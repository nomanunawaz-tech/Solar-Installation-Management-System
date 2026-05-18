using System.Drawing;
using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    /// <summary>
    /// Fixes WinForms pages so they embed correctly inside the Dashboard content panel.
    /// </summary>
    internal static class EmbeddedPageHelper
    {
        public static void PrepareForm(Form form)
        {
            form.AutoScaleMode = AutoScaleMode.Dpi;
            form.Padding = Padding.Empty;
            form.Margin = Padding.Empty;
            form.BackColor = SimUiHelper.Background;
            form.FormBorderStyle = FormBorderStyle.None;
        }

        /// <summary>
        /// Rebuilds top-level layout: docked header + fill tab control (correct z-order).
        /// </summary>
        public static Panel ApplyStandardLayout(
            Form form,
            TabControl tabControl,
            string title,
            string breadcrumb,
            params Control[] removeFromForm)
        {
            PrepareForm(form);

            foreach (var c in removeFromForm)
                form.Controls.Remove(c);

            var (shell, contentArea) = SimUiHelper.CreatePageShell(title, breadcrumb);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Margin = Padding.Empty;
            SimUiHelper.StyleTabControl(tabControl);

            contentArea.Controls.Add(tabControl);

            form.Controls.Clear();
            form.Controls.Add(shell);

            return shell;
        }

        public static void SetupListTab(
            TabPage listTab,
            DataGridView grid,
            Control[] toolbarControls,
            TabControl? switchTabsOnEdit = null)
        {
            listTab.Controls.Clear();
            listTab.BackColor = SimUiHelper.Background;
            listTab.Padding = new Padding(12, 8, 12, 12);

            var card = SimUiHelper.CreateTableCard();

            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                MinimumSize = new Size(0, 52),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(12, 10, 12, 8),
                BackColor = Color.FromArgb(250, 252, 250)
            };

            var searchPanel = SimUiHelper.CreateSearchBox(out var searchBox);
            searchBox.PlaceholderText = "Search...";
            toolbar.Controls.Add(searchPanel);

            foreach (var c in toolbarControls)
                toolbar.Controls.Add(c);

            grid.Dock = DockStyle.Fill;
            SimUiHelper.StyleDataGrid(grid);
            SimUiHelper.AddActionColumns(grid, switchTabsOnEdit);

            var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 0) };
            gridHost.Controls.Add(grid);

            var cardBody = new Panel { Dock = DockStyle.Fill };
            cardBody.Controls.Add(gridHost);
            cardBody.Controls.Add(toolbar);

            card.Controls.Add(cardBody);
            listTab.Controls.Add(card);
        }
    }
}
