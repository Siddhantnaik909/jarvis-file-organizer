using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace JARVIS;

public record LocationRow(string Name, string Path, string Type, string Capacity);
public record FileRow(string Name, string Location, string Extension, double SizeKB, string Category, string Modified);

public partial class MainWindow : Window
{
    private readonly ObservableCollection<LocationRow> _locations = new();
    private readonly ObservableCollection<FileRow> _files = new();
    private FileSystemWatcher? _watcher;
    private int _events = 0;
    private string _activeRoot = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    public MainWindow()
    {
        InitializeComponent();
        var downloads = Path.Combine(_activeRoot, "Downloads");
        if (Directory.Exists(downloads)) _activeRoot = downloads;
        DiscoverLocations();
        ShowLocations();
    }

    private void DiscoverLocations()
    {
        _locations.Clear();
        var user = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        foreach (var name in new[] { "Desktop", "Downloads", "Documents", "Pictures", "Videos", "Music", "OneDrive" })
        {
            var p = Path.Combine(user, name);
            if (Directory.Exists(p))
                _locations.Add(new LocationRow(name, p, "User Folder", "-"));
        }

        int driveCount = 0;
        foreach (var d in DriveInfo.GetDrives().Where(x => x.IsReady))
        {
            driveCount++;
            var total = Math.Round(d.TotalSize / (1024d * 1024d * 1024d), 1);
            var free = Math.Round(d.AvailableFreeSpace / (1024d * 1024d * 1024d), 1);
            _locations.Add(new LocationRow($"Drive {d.Name}", d.RootDirectory.FullName, d.DriveType.ToString(), $"{free} / {total} GB free"));
        }
        KpiDrives.Text = driveCount.ToString();
    }

    private void ShowLocations()
    {
        PageHeading.Text = "Locations & Drives";
        MainGrid.ItemsSource = _locations;
    }

    private void ShowFiles()
    {
        PageHeading.Text = $"Files ({_activeRoot})";
        MainGrid.ItemsSource = _files;
    }

    private void NavOverview_Click(object sender, RoutedEventArgs e) => ShowLocations();
    private void NavLocations_Click(object sender, RoutedEventArgs e) { DiscoverLocations(); ShowLocations(); }
    private void NavFiles_Click(object sender, RoutedEventArgs e) => ShowFiles();

    private async void Scan_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = $"Scanning {_activeRoot}...";
        var rows = new List<FileRow>();
        long totalBytes = 0;
        var skipDirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "node_modules", ".git", "99_File_Management", "__pycache__", ".next", "dist", "build" };

        await Task.Run(() =>
        {
            var stack = new Stack<string>();
            stack.Push(_activeRoot);
            while (stack.Count > 0 && rows.Count < 5000)
            {
                var dir = stack.Pop();
                try
                {
                    foreach (var sub in Directory.EnumerateDirectories(dir))
                    {
                        if (!skipDirs.Contains(Path.GetFileName(sub)))
                            stack.Push(sub);
                    }
                    foreach (var f in Directory.EnumerateFiles(dir))
                    {
                        try
                        {
                            var fi = new FileInfo(f);
                            totalBytes += fi.Length;
                            rows.Add(new FileRow(fi.Name, fi.DirectoryName ?? "", fi.Extension, Math.Round(fi.Length / 1024d, 1), ClassifierService.Classify(fi.FullName), fi.LastWriteTime.ToString("yyyy-MM-dd HH:mm")));
                        }
                        catch { }
                    }
                }
                catch { }
            }
        });

        _files.Clear();
        foreach (var r in rows) _files.Add(r);
        KpiFiles.Text = rows.Count.ToString("N0");
        KpiSize.Text = $"{Math.Round(totalBytes / (1024d * 1024d), 1)} MB";
        StatusText.Text = $"Scan complete: {rows.Count:N0} files in {_activeRoot}";
        ShowFiles();
    }

    private void Monitor_Click(object sender, RoutedEventArgs e)
    {
        if (_watcher != null)
        {
            _watcher.Dispose();
            _watcher = null;
            MonitorBadge.Text = "Monitor: OFF";
            StatusText.Text = "FileSystemWatcher stopped.";
            return;
        }
        if (!Directory.Exists(_activeRoot)) return;
        _watcher = new FileSystemWatcher(_activeRoot) { IncludeSubdirectories = true, EnableRaisingEvents = true };
        void OnEvent(object s, FileSystemEventArgs ev) => Dispatcher.Invoke(() =>
        {
            _events++;
            KpiEvents.Text = _events.ToString();
            StatusText.Text = $"[{DateTime.Now:HH:mm:ss}] {ev.ChangeType}: {ev.Name}";
        });
        _watcher.Created += OnEvent;
        _watcher.Changed += OnEvent;
        _watcher.Deleted += OnEvent;
        _watcher.Renamed += (s, ev) => OnEvent(s, ev);
        MonitorBadge.Text = "Monitor: ON";
        StatusText.Text = $"FileSystemWatcher active on {_activeRoot}";
    }

    private void OpenSelected_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is FileRow fr)
        {
            var full = Path.Combine(fr.Location, fr.Name);
            if (File.Exists(full))
                Process.Start(new ProcessStartInfo(full) { UseShellExecute = true });
        }
        else if (MainGrid.SelectedItem is LocationRow lr && Directory.Exists(lr.Path))
        {
            _activeRoot = lr.Path;
            StatusText.Text = $"Selected workspace: {_activeRoot}";
        }
    }

    private void RevealSelected_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is FileRow fr)
        {
            var full = Path.Combine(fr.Location, fr.Name);
            if (File.Exists(full))
                Process.Start("explorer.exe", $"/select,\"{full}\"");
        }
        else if (MainGrid.SelectedItem is LocationRow lr && Directory.Exists(lr.Path))
        {
            Process.Start("explorer.exe", $"\"{lr.Path}\"");
        }
    }

    private void MainGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => OpenSelected_Click(sender, e);

    private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (SidebarCol == null || KpiGrid == null) return;
        double w = ActualWidth;
        if (w < 800)
        {
            SidebarCol.Width = new GridLength(160);
            KpiGrid.Columns = 2;
        }
        else if (w < 1200)
        {
            SidebarCol.Width = new GridLength(196);
            KpiGrid.Columns = 2;
        }
        else
        {
            SidebarCol.Width = new GridLength(224);
            KpiGrid.Columns = 4;
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _watcher?.Dispose();
        base.OnClosed(e);
    }
}
