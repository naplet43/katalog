using System;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class AddItemView : UserControl
{
    private readonly Action _onClose;

    public AddItemView()
    {
        InitializeComponent();
        _onClose = () => { };
    }

    public AddItemView(Action onClose) : this()
    {
        _onClose = onClose;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (!TryBuildLine(out string line, out string error))
        {
            ErrorText.Text = error;
            return;
        }

        AppendEntryLine(line);
        _onClose();
    }

    private bool TryBuildLine(out string line, out string error)
    {
        line = string.Empty;
        string title = (TitleInput.Text ?? string.Empty).Replace(";", ",").Trim();
        string yearText = (YearInput.Text ?? string.Empty).Trim();
        string ratingText = (RatingInput.Text ?? string.Empty).Trim();

        if (string.IsNullOrEmpty(title))
        {
            error = "Podaj tytuł pozycji.";
            return false;
        }

        if (!int.TryParse(yearText, out int year) || year < 1800 || year > 2100)
        {
            error = "Podaj poprawny rok (1800–2100).";
            return false;
        }

        if (!int.TryParse(ratingText, out int rating) || rating < 1 || rating > 10)
        {
            error = "Podaj ocenę z zakresu od 1 do 10.";
            return false;
        }

        line = $"{title};{year};{rating}";
        error = string.Empty;
        return true;
    }

    private static void AppendEntryLine(string line)
    {
        string? directory = Path.GetDirectoryName(MainWindow.DataFilePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.AppendAllText(MainWindow.DataFilePath, line + Environment.NewLine, new UTF8Encoding(false));
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        _onClose();
    }
}
