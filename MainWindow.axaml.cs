using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class MainWindow : Window
{
    public const string DataFilePath = "dane/pozycje.txt";
    private readonly List<CatalogEntry> _entries = new();

    public MainWindow()
    {
        InitializeComponent();
        LoadEntries();
    }

    public void LoadEntries()
    {
        _entries.Clear();
        if (File.Exists(DataFilePath))
        {
            foreach (string line in File.ReadAllLines(DataFilePath, Encoding.UTF8))
            {
                if (TryParseEntry(line, out CatalogEntry? entry) && entry is not null)
                {
                    _entries.Add(entry);
                }
            }
        }

        ItemsList.ItemsSource = _entries.Select(FormatEntryLabel).ToArray();
    }

    private static bool TryParseEntry(string line, out CatalogEntry? entry)
    {
        entry = null;
        string[] parts = line.Split(';');
        if (parts.Length != 3)
        {
            return false;
        }

        entry = new CatalogEntry(parts[0].Trim(), parts[1].Trim(), parts[2].Trim());
        return true;
    }

    private static string FormatEntryLabel(CatalogEntry entry)
    {
        return $"{entry.Title} ({entry.Year}) — ocena: {entry.Rating}/10";
    }

    private void OnDetailsClick(object? sender, RoutedEventArgs e)
    {
        InfoText.Text = "Ekran szczegółów nie został jeszcze dodany.";
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        InfoText.Text = "Ekran dodawania nie został jeszcze dodany.";
    }
}

public sealed record CatalogEntry(string Title, string Year, string Rating);
