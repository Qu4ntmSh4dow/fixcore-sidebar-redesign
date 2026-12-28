using System.Windows;
using System.Windows.Controls;

namespace FixCore.Sidebar;

public partial class Sidebar : UserControl
{
    public event EventHandler<string>? EntrySelected;

    public Sidebar()
    {
        InitializeComponent();
    }

    public void SetGroups(IEnumerable<SidebarGroupModel> groups)
    {
        EntryHost.Children.Clear();
        var first = true;
        foreach (var group in groups)
        {
            EntryHost.Children.Add(new TextBlock
            {
                Text = group.Title,
                Style = (Style)FindResource("SidebarGroupHeader")
            });

            foreach (var entry in group.Entries)
            {
                var row = new RadioButton
                {
                    Style = (Style)FindResource("SidebarItem"),
                    Content = new TextBlock
                    {
                        Style = (Style)FindResource("SidebarIconGlyph"),
                        Text = entry.IconGlyph
                    },
                    Tag = entry.Label,
                    ToolTip = entry.Tooltip
                };
                row.Checked += (_, _) => EntrySelected?.Invoke(this, entry.Tag);
                if (first)
                {
                    row.IsChecked = true;
                    first = false;
                }
                EntryHost.Children.Add(row);
            }

            EntryHost.Children.Add(new Border
            {
                Style = (Style)FindResource("SidebarGroupSeparator")
            });
        }
    }
}
