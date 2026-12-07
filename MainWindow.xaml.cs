using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace HuorongNetBlock
{
    public partial class MainWindow : Window
    {
        private static readonly Regex AbsoluteWindowsPath =
            new Regex(@"^(?:[A-Za-z]:[\\/]|[\\/]{2}[^\\/]+[\\/][^\\/]+)");

        private static readonly Brush DropBackground = new SolidColorBrush(Color.FromRgb(234, 243, 255));
        private static readonly Brush DropBorder = new SolidColorBrush(Color.FromRgb(0, 113, 227));
        private static readonly Brush IdleBorder = new SolidColorBrush(Color.FromRgb(216, 216, 222));
        private readonly ObservableCollection<Executable> files = new ObservableCollection<Executable>();
        private bool busy;

        public MainWindow()
        {
            InitializeComponent();
            Files.ItemsSource = files;
            AddHandler(PreviewDragEnterEvent, new DragEventHandler(OnFileDrag), true);
            AddHandler(PreviewDragOverEvent, new DragEventHandler(OnFileDrag), true);
            AddHandler(PreviewDragLeaveEvent, new DragEventHandler(OnFileDragLeave), true);
            AddHandler(PreviewDropEvent, new DragEventHandler(DropFiles), true);
            Closing += (sender, e) => e.Cancel = busy;
            UpdateControls();
        }

        private void ChooseFiles(object sender, RoutedEventArgs e)
        {
            SetBusy(true);
            try
            {
                var dialog = new OpenFileDialog
                {
                    Title = TextsExtension.Get("OpenTitle"),
                    Multiselect = true,
                    Filter = TextsExtension.Get("ExeFilter") + " (*.exe)|*.exe"
                };
                if (dialog.ShowDialog(this) == true)
                    AddFiles(dialog.FileNames);
            }
            catch (Exception ex)
            {
                StatusLabel.Text = TextsExtension.Format("OpenError", ex.Message);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void OnFileDrag(object sender, DragEventArgs e)
        {
            bool acceptsFiles = !busy && e.Data.GetDataPresent(DataFormats.FileDrop)
                && (e.AllowedEffects & DragDropEffects.Copy) != 0;
            e.Effects = acceptsFiles ? DragDropEffects.Copy : DragDropEffects.None;
            ShowDropTarget(acceptsFiles);
            e.Handled = true;
        }

        private void OnFileDragLeave(object sender, DragEventArgs e)
        {
            ShowDropTarget(false);
        }

        private void DropFiles(object sender, DragEventArgs e)
        {
            ShowDropTarget(false);
            e.Handled = true;
            e.Effects = DragDropEffects.None;
            if (busy || (e.AllowedEffects & DragDropEffects.Copy) == 0)
                return;

            try
            {
                var paths = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (AddFiles(paths ?? new string[0]))
                    e.Effects = DragDropEffects.Copy;
            }
            catch (Exception ex)
            {
                StatusLabel.Text = TextsExtension.Format("DropError", ex.Message);
                UpdateControls();
            }
        }

        private void ShowDropTarget(bool active)
        {
            DropHint.Text = TextsExtension.Get(active ? "DropActive" : "DropHint");
            DropArea.Background = active ? DropBackground : Brushes.White;
            DropArea.BorderBrush = active ? DropBorder : IdleBorder;
        }

        private bool AddFiles(IEnumerable<string> paths)
        {
            var knownPaths = new HashSet<string>(files.Select(file => file.FullPath), StringComparer.OrdinalIgnoreCase);
            int added = 0, duplicates = 0, invalid = 0;
            foreach (string path in paths)
            {
                if (string.IsNullOrEmpty(path) || !AbsoluteWindowsPath.IsMatch(path) || !File.Exists(path)
                    || !string.Equals(Path.GetExtension(path), ".exe", StringComparison.OrdinalIgnoreCase))
                {
                    invalid++;
                    continue;
                }

                string fullPath = Path.GetFullPath(path);
                if (!knownPaths.Add(fullPath))
                {
                    duplicates++;
                    continue;
                }

                files.Add(new Executable(fullPath));
                added++;
            }

            var messages = new List<string>();
            messages.Add(TextsExtension.Format("Added", added));
            if (duplicates > 0)
                messages.Add(TextsExtension.Format("Duplicates", duplicates));
            if (invalid > 0)
                messages.Add(TextsExtension.Format("Invalid", invalid));
            StatusLabel.Text = added + duplicates + invalid == 0
                ? TextsExtension.Get("DropLocal")
                : string.Join(" ", messages);
            UpdateControls();
            return added + duplicates > 0;
        }

        private void RemoveSelected(object sender, RoutedEventArgs e)
        {
            var selected = Files.SelectedItems.Cast<Executable>().ToArray();
            foreach (var file in selected)
                files.Remove(file);

            StatusLabel.Text = TextsExtension.Format("Removed", selected.Length);
            UpdateControls();
        }

        private void ClearFiles(object sender, RoutedEventArgs e)
        {
            files.Clear();
            StatusLabel.Text = TextsExtension.Get("Cleared");
            UpdateControls();
        }

        private void SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RemoveButton.IsEnabled = !busy && Files.SelectedItems.Count > 0;
        }

        private async void ExportRules(object sender, RoutedEventArgs e)
        {
            if (busy || files.Count == 0)
                return;

            SetBusy(true);
            try
            {
                var downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                var dialog = new SaveFileDialog
                {
                    Title = TextsExtension.Get("SaveTitle"),
                    FileName = DateTimeOffset.UtcNow.ToString("yyyy-MM-dd'T'HH-mm-ss'Z.json'", CultureInfo.InvariantCulture),
                    InitialDirectory = Directory.Exists(downloads) ? downloads : string.Empty,
                    DefaultExt = ".json",
                    OverwritePrompt = true,
                    Filter = TextsExtension.Get("JsonFilter") + " (*.json)|*.json"
                };
                if (dialog.ShowDialog(this) != true)
                    return;

                string path = dialog.FileName;
                if (!string.Equals(Path.GetExtension(path), ".json", StringComparison.OrdinalIgnoreCase))
                {
                    StatusLabel.Text = TextsExtension.Get("RequireJson");
                    return;
                }

                await RuleExporter.SaveAsync(path, files.ToArray());
                StatusLabel.Text = TextsExtension.Format("Exported", files.Count, path);
            }
            catch (Exception ex)
            {
                StatusLabel.Text = TextsExtension.Format("ExportError", ex.Message);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void SetBusy(bool value)
        {
            busy = value;
            UpdateControls();
        }

        private void UpdateControls()
        {
            bool hasFiles = files.Count > 0;
            CountLabel.Text = TextsExtension.Format("Count", files.Count);
            EmptyMessage.Visibility = hasFiles ? Visibility.Collapsed : Visibility.Visible;
            Files.Visibility = hasFiles ? Visibility.Visible : Visibility.Collapsed;
            Files.IsEnabled = ChooseButton.IsEnabled = !busy;
            ClearButton.IsEnabled = ExportButton.IsEnabled = !busy && hasFiles;
            RemoveButton.IsEnabled = !busy && Files.SelectedItems.Count > 0;
        }
    }
}
