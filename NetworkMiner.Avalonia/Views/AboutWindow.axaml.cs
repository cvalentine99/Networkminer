using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace NetworkMiner.Views;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        
        var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
        VersionText.Text = $"Version {version?.ToString(3) ?? "3.0"} - Avalonia Edition";

        WebsiteLink.PointerPressed += (_, _) =>
        {
            try
            {
                SharedUtils.SystemHelper.TryOpenWebsite("https://www.netresec.com");
            }
            catch (Exception ex)
            {
                SharedUtils.Logger.Log("Failed to open website: " + ex.Message, SharedUtils.Logger.EventLogEntryType.Error);
            }
        };
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
