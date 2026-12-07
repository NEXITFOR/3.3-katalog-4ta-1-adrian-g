using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace katalog;

public partial class MainWindow : Window
{
    private readonly string dataPath = Path.Combine("dane", "pozycje.txt");
    private readonly List<CatalogItem> catalogItems = new();

    public MainWindow()
    {
        InitializeComponent();
        LoadCatalog();
        ShowList();
    }

    private void LoadCatalog()
    {
        catalogItems.Clear();
        ItemsList.ItemsSource = null;

        if (!File.Exists(dataPath))
        {
            Directory.CreateDirectory("dane");
            File.WriteAllText(dataPath, string.Empty, new UTF8Encoding(false));
        }

        foreach (var line in File.ReadAllLines(dataPath))
        {
            var parts = line.Split(';');
            if (parts.Length != 3)
            {
                continue;
            }

            catalogItems.Add(new CatalogItem(parts[0].Trim(), parts[1].Trim(), parts[2].Trim()));
        }

        ItemsList.ItemsSource = catalogItems.Select(item => item.Title).ToList();

        ClearDetails();
    }

    private void ShowList()
    {
        ListScreen.IsVisible = true;
        AddScreen.IsVisible = false;
    }

    private void ClearDetails()
    {
        DetailTitle.Text = "Tytuł: ";
        DetailYear.Text = "Rok: ";
        DetailRating.Text = "Ocena: ";
    }

    private void OnShowListClick(object? sender, RoutedEventArgs e)
    {
        LoadCatalog();
        ShowList();
    }

    private void OnShowAddClick(object? sender, RoutedEventArgs e)
    {
        ListScreen.IsVisible = false;
        AddScreen.IsVisible = true;
        AddStatus.Text = string.Empty;
    }

    private void OnItemSelected(object? sender, SelectionChangedEventArgs e)
    {
        var index = ItemsList.SelectedIndex;
        if (index < 0 || index >= catalogItems.Count)
        {
            ClearDetails();
            return;
        }

        var item = catalogItems[index];
        DetailTitle.Text = $"Tytuł: {item.Title}";
        DetailYear.Text = $"Rok: {item.Year}";
        DetailRating.Text = $"Ocena: {item.Rating}";
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        var title = TitleInput.Text?.Trim() ?? string.Empty;
        var year = YearInput.Text?.Trim() ?? string.Empty;
        var rating = RatingInput.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title) ||
            !int.TryParse(year, out _) ||
            !int.TryParse(rating, out var ratingNumber) ||
            ratingNumber < 0 ||
            ratingNumber > 10)
        {
            AddStatus.Text = "Podaj tytuł, rok i ocenę od 0 do 10.";
            return;
        }

        Directory.CreateDirectory("dane");
        File.AppendAllText(dataPath, $"{title};{year};{rating}{Environment.NewLine}", new UTF8Encoding(false));

        TitleInput.Text = string.Empty;
        YearInput.Text = string.Empty;
        RatingInput.Text = string.Empty;
        AddStatus.Text = "Zapisano.";
        LoadCatalog();
    }

    private void OnCountClick(object? sender, RoutedEventArgs e)
    {
        var lines = File.ReadAllLines(dataPath);
        CountText.Text = $"Pozycji w pliku: {lines.Length}";
    }
}

public sealed record CatalogItem(string Title, string Year, string Rating);