using System.Windows;

namespace FixCore.Sidebar.Demo;

public partial class DemoWindow : Window
{
    public DemoWindow()
    {
        InitializeComponent();
        SidebarControl.SetGroups(new[]
        {
            new SidebarGroupModel("SYSTEM", new[]
            {
                new SidebarEntry("dashboard", "Dashboard", "\uE80F", "Startseite"),
                new SidebarEntry("systeminfo", "System / Verlauf", "\uE9D9", "Alles ueber den Rechner"),
                new SidebarEntry("sensoren", "Sensoren", "\uE9CA", "Alle Messwerte")
            }),
            new SidebarGroupModel("DIAGNOSE", new[]
            {
                new SidebarEntry("diagnose", "Diagnose", "\uE9D5", "Was ist los"),
                new SidebarEntry("stoerungen", "Stoerungen", "\uE7BA", "Konkrete Probleme"),
                new SidebarEntry("riskgo", "RiskGo", "\uE945", "Stiller Waechter")
            }),
            new SidebarGroupModel("HARDWARE", new[]
            {
                new SidebarEntry("drives", "Datentraeger", "\uEDA2", "Festplatten und SSDs"),
                new SidebarEntry("netzwerk", "Netzwerk", "\uE968", "Verbindung")
            })
        });

        SidebarControl.EntrySelected += (_, tag) =>
            SelectedInfo.Text = $"Ausgewaehlt: {tag}";
    }
}
