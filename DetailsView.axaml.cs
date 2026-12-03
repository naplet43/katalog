using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class DetailsView : UserControl
{
    private readonly Action _onBack;

    public DetailsView()
    {
        InitializeComponent();
        _onBack = () => { };
    }

    public DetailsView(CatalogEntry entry, Action onBack) : this()
    {
        _onBack = onBack;

        TitleValueText.Text = entry.Title;
        YearValueText.Text = entry.Year;
        RatingValueText.Text = $"{entry.Rating} / 10";
    }

    private void OnBackClick(object? sender, RoutedEventArgs e)
    {
        _onBack();
    }
}
