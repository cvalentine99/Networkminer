using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using NetworkMiner.Services;
using NetworkMiner.ViewModels;

namespace NetworkMiner.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (DataContext is MainWindowViewModel vm)
        {
            vm.FileDialogRequested += OnFileDialogRequested;
            vm.FolderDialogRequested += OnFolderDialogRequested;
            vm.AboutDialogRequested += OnAboutDialogRequested;
            vm.SaveVoipRequested += OnSaveVoipRequested;
            vm.SettingsDialogRequested += OnSettingsDialogRequested;
            vm.ExportRequested += OnExportRequested;
            vm.ClipboardCopyRequested += OnClipboardCopyRequested;
            vm.FocusFilterRequested += OnFocusFilterRequested;
            vm.GoToHostRequested += OnGoToHostRequested;
            vm.ExpandAllHostsRequested += OnExpandAllHostsRequested;
            vm.CollapseAllHostsRequested += OnCollapseAllHostsRequested;
        }
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            // Unsubscribe from events
            vm.FileDialogRequested -= OnFileDialogRequested;
            vm.FolderDialogRequested -= OnFolderDialogRequested;
            vm.AboutDialogRequested -= OnAboutDialogRequested;
            vm.SaveVoipRequested -= OnSaveVoipRequested;
            vm.SettingsDialogRequested -= OnSettingsDialogRequested;
            vm.ExportRequested -= OnExportRequested;
            vm.ClipboardCopyRequested -= OnClipboardCopyRequested;
            vm.FocusFilterRequested -= OnFocusFilterRequested;
            vm.GoToHostRequested -= OnGoToHostRequested;
            vm.ExpandAllHostsRequested -= OnExpandAllHostsRequested;
            vm.CollapseAllHostsRequested -= OnCollapseAllHostsRequested;

            // Dispose the ViewModel to clean up resources (PacketController, etc.)
            vm.Dispose();
        }
        base.OnUnloaded(e);
    }

    private void OnFocusFilterRequested(object? sender, EventArgs e)
    {
        // Focus the filter textbox for the current tab
        var tabIndex = MainTabControl?.SelectedIndex ?? 0;
        TextBox? filterBox = tabIndex switch
        {
            0 => HostFilterBox,
            1 => FileFilterBox,
            2 => ImageFilterBox,
            3 => CredentialFilterBox,
            4 => SessionFilterBox,
            5 => DnsFilterBox,
            6 => ParameterFilterBox,
            7 => KeywordFilterBox,
            8 => MessageFilterBox,
            9 => VoipFilterBox,
            _ => HostFilterBox
        };

        filterBox?.Focus();
        filterBox?.SelectAll();
    }

    private async void OnGoToHostRequested(object? sender, EventArgs e)
    {
        if (DataContext is not MainWindowViewModel vm)
            return;

        // Show a simple input dialog
        var dialog = new Window
        {
            Title = "Go to Host",
            Width = 400,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };

        var textBox = new TextBox
        {
            Watermark = "Enter IP address or hostname...",
            Margin = new Avalonia.Thickness(10)
        };

        var okButton = new Button { Content = "Go", Width = 80, Margin = new Avalonia.Thickness(5) };
        var cancelButton = new Button { Content = "Cancel", Width = 80, Margin = new Avalonia.Thickness(5) };

        okButton.Click += (s, args) => { dialog.Close(textBox.Text); };
        cancelButton.Click += (s, args) => { dialog.Close(null); };

        var buttonPanel = new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
            Margin = new Avalonia.Thickness(10, 0, 10, 10)
        };
        buttonPanel.Children.Add(cancelButton);
        buttonPanel.Children.Add(okButton);

        var mainPanel = new StackPanel();
        mainPanel.Children.Add(new TextBlock
        {
            Text = "Enter IP address or hostname to find:",
            Margin = new Avalonia.Thickness(10, 10, 10, 5)
        });
        mainPanel.Children.Add(textBox);
        mainPanel.Children.Add(buttonPanel);

        dialog.Content = mainPanel;

        // Handle Enter key
        textBox.KeyDown += (s, args) =>
        {
            if (args.Key == Avalonia.Input.Key.Enter)
                dialog.Close(textBox.Text);
            else if (args.Key == Avalonia.Input.Key.Escape)
                dialog.Close(null);
        };

        var result = await dialog.ShowDialog<string?>(this);

        if (!string.IsNullOrWhiteSpace(result))
        {
            // Switch to Hosts tab
            vm.SelectedTabIndex = 0;

            // Set the filter to find the host
            vm.HostFilter = result.Trim();
            vm.StatusText = $"Filtering hosts for: {result.Trim()}";

            // Focus the hosts tree
            HostsTreeView?.Focus();
        }
    }

    private async void OnFileDialogRequested(object? sender, EventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open PCAP File",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Capture Files") { Patterns = new[] { "*.pcap", "*.pcapng", "*.cap", "*.eth", "*.dmp" } },
                new FilePickerFileType("All Files") { Patterns = new[] { "*" } }
            }
        });

        if (files.Count > 0 && DataContext is MainWindowViewModel vm)
        {
            var path = files[0].TryGetLocalPath();
            if (!string.IsNullOrEmpty(path))
            {
                await vm.LoadPcapFile(path);
            }
        }
    }

    private async void OnFolderDialogRequested(object? sender, EventArgs e)
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select Folder Containing Capture Files",
            AllowMultiple = false
        });

        if (folders.Count > 0 && DataContext is MainWindowViewModel vm)
        {
            var path = folders[0].TryGetLocalPath();
            if (!string.IsNullOrEmpty(path))
            {
                await vm.LoadPcapFolder(path);
            }
        }
    }

    private async void OnAboutDialogRequested(object? sender, EventArgs e)
    {
        var aboutWindow = new AboutWindow();
        await aboutWindow.ShowDialog(this);
    }

    private async void OnSettingsDialogRequested(object? sender, EventArgs e)
    {
        var settingsWindow = new SettingsWindow();
        await settingsWindow.ShowDialog(this);
    }

    private async void OnSaveVoipRequested(object? sender, VoipCallItem call)
    {
        if (string.IsNullOrEmpty(call.WavFilePath) || !System.IO.File.Exists(call.WavFilePath))
            return;

        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save VoIP Audio",
            SuggestedFileName = $"VoIP_{call.From}_{call.To}.wav",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("WAV Audio") { Patterns = new[] { "*.wav" } }
            }
        });

        if (file != null)
        {
            var destPath = file.TryGetLocalPath();
            if (!string.IsNullOrEmpty(destPath))
            {
                try
                {
                    System.IO.File.Copy(call.WavFilePath, destPath, overwrite: true);
                    if (DataContext is MainWindowViewModel vm)
                    {
                        vm.StatusText = $"Saved audio to {destPath}";
                    }
                }
                catch (System.Exception ex)
                {
                    if (DataContext is MainWindowViewModel vm)
                    {
                        vm.StatusText = $"Error saving audio: {ex.Message}";
                    }
                }
            }
        }
    }

    private async void OnClipboardCopyRequested(object? sender, string text)
    {
        if (string.IsNullOrEmpty(text))
            return;

        try
        {
            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
            if (clipboard != null)
            {
                await clipboard.SetTextAsync(text);
                if (DataContext is MainWindowViewModel vm)
                {
                    vm.StatusText = $"Copied to clipboard: {text}";
                }
            }
        }
        catch (System.Exception ex)
        {
            if (DataContext is MainWindowViewModel vm)
            {
                vm.StatusText = $"Clipboard error: {ex.Message}";
            }
        }
    }

    private async void OnExportRequested(object? sender, ExportRequestEventArgs e)
    {
        if (DataContext is not MainWindowViewModel vm)
            return;

        var tabName = e.TabType.ToString();
        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = $"Export {tabName}",
            SuggestedFileName = $"NetworkMiner_{tabName}_{DateTime.Now:yyyyMMdd_HHmmss}",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("CSV") { Patterns = new[] { "*.csv" } },
                new FilePickerFileType("JSON") { Patterns = new[] { "*.json" } },
                new FilePickerFileType("XML") { Patterns = new[] { "*.xml" } }
            }
        });

        if (file == null)
            return;

        var path = file.TryGetLocalPath();
        if (string.IsNullOrEmpty(path))
            return;

        try
        {
            var extension = System.IO.Path.GetExtension(path).ToLowerInvariant();
            var format = extension switch
            {
                ".json" => ExportFormat.Json,
                ".xml" => ExportFormat.Xml,
                _ => ExportFormat.Csv
            };

            switch (e.TabType)
            {
                case ExportTabType.Hosts:
                    DataExporter.ExportHosts(vm.Hosts, path, format);
                    break;
                case ExportTabType.Files:
                    DataExporter.ExportFiles(vm.Files, path, format);
                    break;
                case ExportTabType.Credentials:
                    DataExporter.ExportCredentials(vm.Credentials, path, format);
                    break;
                case ExportTabType.Sessions:
                    DataExporter.ExportSessions(vm.Sessions, path, format);
                    break;
                case ExportTabType.Dns:
                    DataExporter.ExportDnsRecords(vm.DnsRecords, path, format);
                    break;
                case ExportTabType.Parameters:
                    DataExporter.ExportParameters(vm.Parameters, path, format);
                    break;
                case ExportTabType.Keywords:
                    DataExporter.ExportKeywords(vm.KeywordMatches, path, format);
                    break;
                case ExportTabType.Messages:
                    DataExporter.ExportMessages(vm.Messages, path, format);
                    break;
                case ExportTabType.VoIP:
                    DataExporter.ExportVoipCalls(vm.VoipCalls, path, format);
                    break;
            }

            vm.StatusText = $"Exported {tabName} to {System.IO.Path.GetFileName(path)}";
        }
        catch (System.Exception ex)
        {
            vm.StatusText = $"Export error: {ex.Message}";
        }
    }

    private void OnExpandAllHostsRequested(object? sender, EventArgs e)
    {
        // Find the TreeView in the Hosts tab and expand all nodes
        var hostTree = this.FindControl<TreeView>("HostTreeView");
        if (hostTree != null)
        {
            ExpandAllTreeNodes(hostTree);
        }
    }

    private void OnCollapseAllHostsRequested(object? sender, EventArgs e)
    {
        // Find the TreeView in the Hosts tab and collapse all nodes
        var hostTree = this.FindControl<TreeView>("HostTreeView");
        if (hostTree != null)
        {
            CollapseAllTreeNodes(hostTree);
        }
    }

    private void ExpandAllTreeNodes(TreeView treeView)
    {
        foreach (var item in treeView.Items)
        {
            if (item is HostNode node)
            {
                ExpandNodeRecursively(treeView, node);
            }
        }
    }

    private void CollapseAllTreeNodes(TreeView treeView)
    {
        foreach (var item in treeView.Items)
        {
            if (item is HostNode node)
            {
                CollapseNodeRecursively(treeView, node);
            }
        }
    }

    private void ExpandNodeRecursively(TreeView treeView, HostNode node)
    {
        var container = treeView.ContainerFromItem(node) as TreeViewItem;
        if (container != null)
        {
            container.IsExpanded = true;
        }

        foreach (var child in node.Children)
        {
            ExpandNodeRecursively(treeView, child);
        }
    }

    private void CollapseNodeRecursively(TreeView treeView, HostNode node)
    {
        foreach (var child in node.Children)
        {
            CollapseNodeRecursively(treeView, child);
        }

        var container = treeView.ContainerFromItem(node) as TreeViewItem;
        if (container != null)
        {
            container.IsExpanded = false;
        }
    }
}
