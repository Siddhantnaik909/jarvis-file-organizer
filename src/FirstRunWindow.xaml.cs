using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace JARVIS;

public partial class FirstRunWindow : Window
{
    public List<string> SelectedFolders { get; } = new();
    private readonly List<CheckBox> _checks = new();

    public FirstRunWindow()
    {
        InitializeComponent();
        var user = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        foreach (var name in new[] { "Downloads", "Desktop", "Documents", "Pictures", "Videos", "Music", "OneDrive" })
        {
            var p = Path.Combine(user, name);
            if (Directory.Exists(p))
            {
                var cb = new CheckBox
                {
                    Content = $"{name}  ({p})",
                    Tag = p,
                    IsChecked = name == "Downloads",
                    Foreground = (Brush)Application.Current.Resources["TextBrush"],
                    Margin = new Thickness(0, 0, 0, 10),
                    FontSize = 13
                };
                _checks.Add(cb);
                FoldersPanel.Children.Add(cb);
            }
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        SelectedFolders.Clear();
        foreach (var cb in _checks.Where(c => c.IsChecked == true))
            if (cb.Tag is string path) SelectedFolders.Add(path);
        DialogResult = true;
        Close();
    }

    private void Skip_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
