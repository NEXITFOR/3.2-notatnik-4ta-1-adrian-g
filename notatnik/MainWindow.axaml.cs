using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly string notesPath =
        Path.Combine(FindProjectDirectory(), "notatki.md");

    public MainWindow()
    {
        InitializeComponent();
        SaveButton.Click += SaveButton_Click;
        LoadNotes();
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        var title = TitleTextBox.Text?.Trim();
        var content = ContentTextBox.Text?.TrimEnd();

        if (string.IsNullOrWhiteSpace(title))
        {
            StatusText.Text = "Nie udało się zapisać: wpisz tytuł.";
            return;
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            StatusText.Text = "Nie udało się zapisać: wpisz treść.";
            return;
        }

        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        var entry = $"## {timestamp} — {title}{Environment.NewLine}{content}";

        try
        {
            var existing = File.Exists(notesPath)
                ? File.ReadAllText(notesPath, Encoding.UTF8)
                : string.Empty;

            var updated = string.IsNullOrWhiteSpace(existing)
                ? entry
                : entry + Environment.NewLine + Environment.NewLine + existing.TrimStart();

            File.WriteAllText(notesPath, updated, new UTF8Encoding(false));
            StatusText.Text = "Zapisano";
            TitleTextBox.Text = string.Empty;
            ContentTextBox.Text = string.Empty;
            LoadNotes();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się zapisać: {ex.Message}";
        }
    }

    private void LoadNotes()
    {
        try
        {
            if (!File.Exists(notesPath))
            {
                NotesList.ItemsSource = Array.Empty<string>();
                return;
            }

            var entries = SplitEntries(File.ReadAllText(notesPath, Encoding.UTF8));
            NotesList.ItemsSource = entries;
        }
        catch (Exception ex)
        {
            NotesList.ItemsSource = Array.Empty<string>();
            StatusText.Text = $"Nie udało się odczytać: {ex.Message}";
        }
    }

    private static List<string> SplitEntries(string text)
    {
        var entries = new List<string>();
        var parts = text.Split(
            new[] { $"{Environment.NewLine}{Environment.NewLine}" },
            StringSplitOptions.RemoveEmptyEntries);

        foreach (var part in parts)
        {
            var entry = part.Trim();
            if (entry.StartsWith("## ", StringComparison.Ordinal))
            {
                entries.Add(entry.Replace(Environment.NewLine, " | "));
            }
        }

        return entries;
    }

    private static string FindProjectDirectory()
    {
        var candidates = new[]
        {
            Directory.GetCurrentDirectory(),
            AppContext.BaseDirectory
        };

        foreach (var candidate in candidates)
        {
            var directory = new DirectoryInfo(candidate);

            while (directory != null)
            {
                if (File.Exists(Path.Combine(directory.FullName, "notatnik", "notatnik.csproj")))
                {
                    return Path.Combine(directory.FullName, "notatnik");
                }

                if (File.Exists(Path.Combine(directory.FullName, "notatnik.csproj")))
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }
        }

        return Directory.GetCurrentDirectory();
    }
}