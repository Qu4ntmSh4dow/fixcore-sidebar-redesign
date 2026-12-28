# FixCore Spike: Sidebar-Redesign

Spike-Repo für die neue Sidebar-Optik, die im Haupt-Repo `FixCore-Development` landet.

## Was Marco wollte (Sprachnachricht 27.12.2026, 20:32)

- Die alte Sidebar ist **funktional, aber nicht hübsch**.
- Es soll **zum Rest der Software passen** (gleicher Card-Stil, gleiche Farben, gleiche Ruhe).
- **Sinnvoll und durchschaubar**: der Nutzer muss auf einen Blick sehen, wo was liegt.
- Keine konkrete Vorlage — nur: einheitlich, ruhig, erwachsen.

## Der Entwurf

### Icons in runden gefüllten Kreisen
- Durchmesser **36 px**
- Inaktiv: Hintergrund `PanelRaisedBrush`, Icon in `TextSecondary`
- Aktiv: Hintergrund `FixCore.AccentBrush`, Icon weiß
- Hover: Hintergrund `TableHoverBackgroundBrush`, Icon in `TextPrimary`

### Zeilen
- Höhe 44 px (vorher 40)
- Linker Akzent-Streifen (4 px) nur beim aktiven Eintrag
- Rundung 10 px (vorher 7)
- Text in `TextPrimary` aktiv, sonst `TextSecondary`

### Gruppen-Expander (SYSTEM, DIAGNOSE, HARDWARE, SUPPORT, FIXCORE)
- Kleinere Schrift (11 statt 12)
- Letterspacing +0.3
- Sanfter Trennstrich (1 px, `BorderBrush`) unter jedem Gruppen-Header
- Chevron rechts, dreht sich 90° beim Aufklappen

### Farben
- **Alle über `DynamicResource`**, nie hart codiert.
- Dark und Light fallen damit automatisch raus.
- Keine neuen Brush-Keys — nur bestehende wiederverwenden.

## Projektstruktur

```
src/
  FixCore.Sidebar/
    FixCore.Sidebar.csproj      WPF Class Library (net8.0-windows)
    Sidebar.xaml                UserControl mit dem neuen Design
    Sidebar.xaml.cs             Code-behind
    SidebarEntry.cs             Datenmodell für die Einträge
    SidebarGroup.cs             Datenmodell für Gruppen
    Resources.xaml              Styles (SidebarItem, SidebarIcon, SidebarGroup)
    Demo/
      DemoWindow.xaml           Kleines Fenster zum Ausprobieren
```

## So wird es ins Haupt-Repo übernommen

Nicht als NuGet-Paket oder Referenz, sondern **Styles und XAML werden in `MainWindow.xaml` von `FixCore-Development` eingepflegt** — damit nichts zusätzlich gepackt werden muss. Der Spike dient nur dazu, das Design isoliert anzuschauen und zu diskutieren.

## Status

- [x] Tag 1 (28.12.2026): Grundgerüst Spike + Haupt-Repo-Integration
- [ ] Review durch Marco
- [ ] Feinschliff nach Feedback

## Lizenz

Siehe Haupt-Repo. Dieser Spike ist nicht für den Produktivbetrieb.
