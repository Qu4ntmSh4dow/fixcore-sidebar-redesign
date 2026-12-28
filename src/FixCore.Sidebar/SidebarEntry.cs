namespace FixCore.Sidebar;

public sealed record SidebarEntry(
    string Tag,
    string Label,
    string IconGlyph,
    string Tooltip
);

public sealed record SidebarGroupModel(
    string Title,
    IReadOnlyList<SidebarEntry> Entries,
    bool InitiallyExpanded = false
);
