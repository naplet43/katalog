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

    private void ShowScreen(UserControl screen)
    {
        InfoText.Text = string.Empty;
        ActiveScreenHost.Content = screen;
        ActiveScreenHost.IsVisible = true;
        ListScreen.IsVisible = false;
    }

    private void ShowListScreen()
    {
        ActiveScreenHost.Content = null;
        ActiveScreenHost.IsVisible = false;
        ListScreen.IsVisible = true;
        LoadEntries();
    }

    private void OnDetailsClick(object? sender, RoutedEventArgs e)
    {
        int index = ItemsList.SelectedIndex;
        if (index < 0 || index >= _entries.Count)
        {
            InfoText.Text = "Wybierz pozycję z listy, aby zobaczyć szczegóły.";
            return;
        }

        ShowScreen(new DetailsView(_entries[index], ShowListScreen));
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        ShowScreen(new AddItemView(ShowListScreen));
    }

    private void OnCountClick(object? sender, RoutedEventArgs e)
    {
        var lines = File.ReadAllLines("dane/pozycje.txt");
        CountText.Text = $"Pozycji w pliku: {lines.Length}";
    }
}

public sealed record CatalogEntry(string Title, string Year, string Rating);
