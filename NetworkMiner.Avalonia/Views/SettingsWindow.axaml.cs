using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using NetworkMiner.ViewModels;

namespace NetworkMiner.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        DataContext = new SettingsViewModel();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (DataContext is SettingsViewModel vm)
        {
            vm.FolderDialogRequested += OnFolderDialogRequested;
            vm.DnsWhitelistDialogRequested += OnDnsWhitelistDialogRequested;
            vm.SaveRequested += OnSaveRequested;
            vm.CancelRequested += OnCancelRequested;
        }
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm)
        {
            vm.FolderDialogRequested -= OnFolderDialogRequested;
            vm.DnsWhitelistDialogRequested -= OnDnsWhitelistDialogRequested;
            vm.SaveRequested -= OnSaveRequested;
            vm.CancelRequested -= OnCancelRequested;
        }
        base.OnUnloaded(e);
    }

    private async void OnFolderDialogRequested(object? sender, EventArgs e)
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select Output Directory",
            AllowMultiple = false
        });

        if (folders.Count > 0 && DataContext is SettingsViewModel vm)
        {
            var path = folders[0].TryGetLocalPath();
            if (!string.IsNullOrEmpty(path))
            {
                vm.SetOutputDirectory(path);
            }
        }
    }

    private async void OnDnsWhitelistDialogRequested(object? sender, EventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select DNS Whitelist File",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Text Files") { Patterns = new[] { "*.txt", "*.list", "*.conf" } },
                new FilePickerFileType("All Files") { Patterns = new[] { "*" } }
            }
        });

        if (files.Count > 0 && DataContext is SettingsViewModel vm)
        {
            var path = files[0].TryGetLocalPath();
            if (!string.IsNullOrEmpty(path))
            {
                vm.SetDnsWhitelistPath(path);
            }
        }
    }

    private void OnSaveRequested(object? sender, EventArgs e)
    {
        Close(true);
    }

    private void OnCancelRequested(object? sender, EventArgs e)
    {
        Close(false);
    }
}
