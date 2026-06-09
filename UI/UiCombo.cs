namespace FinalProject_G29.UI
{
    public class UiComboItem
    {
        public int Id { get; set; }
        public string Text { get; set; } = "";

        public override string ToString() => Text;
    }

    public static class UiCombo
    {
        public static void Fill(ComboBox cmb, IEnumerable<UiComboItem> items, string placeholder)
        {
            cmb.Items.Clear();
            cmb.Items.Add(new UiComboItem { Id = 0, Text = placeholder });
            foreach (var item in items)
                cmb.Items.Add(item);
            cmb.SelectedIndex = 0;
        }

        public static int SelectedId(ComboBox cmb)
        {
            if (cmb.SelectedItem is UiComboItem item)
                return item.Id;
            return 0;
        }

        public static void SelectById(ComboBox cmb, int id)
        {
            for (int i = 0; i < cmb.Items.Count; i++)
            {
                if (cmb.Items[i] is UiComboItem item && item.Id == id)
                {
                    cmb.SelectedIndex = i;
                    return;
                }
            }
        }

        public static string SelectedText(ComboBox cmb)
        {
            if (cmb.SelectedItem is UiComboItem item)
                return item.Text;
            return cmb.Text;
        }
    }
}
