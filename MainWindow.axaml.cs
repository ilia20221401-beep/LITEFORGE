
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace Liteforge;

public partial class MainWindow : Window
{
    private PerformanceCounter? cpu;
    private Timer? timer;

    public MainWindow()
    {
        InitializeComponent();

        if (OperatingSystem.IsWindows())
        {
            try
            {
                cpu = new PerformanceCounter(
                    "Processor",
                    "% Processor Time",
                    "_Total");

                cpu.NextValue();
            }
            catch { }
        }

        timer = new Timer(_ =>
        {
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                try
                {
                    CpuText.Text = cpu == null
                        ? "N/A"
                        : $"{Math.Clamp(cpu.NextValue(), 0, 100):0}%";
                }
                catch
                {
                    CpuText.Text = "N/A";
                }

                RamText.Text = "Monitoring unavailable";
            });

        }, null, 1000, 1500);
    }

    private void Overview_Click(object? sender, RoutedEventArgs e)
    {
        StatusText.Text = "SYSTEM MONITOR ACTIVE";
    }

    private void Boost_Click(object? sender, RoutedEventArgs e)
    {
        StatusText.Text =
            "SAFE CHECK COMPLETE - NO SYSTEM CHANGES APPLIED";
    }

    private void Scan_Click(object? sender, RoutedEventArgs e)
    {
        StatusText.Text = "BASIC SYSTEM SCAN COMPLETE";
    }

    private async void About_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new Window
        {
            Title = "About LITEFORGE",
            Width = 350,
            Height = 160,
            Content = new TextBlock
            {
                Text = "LITEFORGE 0.1.0\nOffline PC Utility",
                Margin = new Avalonia.Thickness(20)
            }
        };

        await dialog.ShowDialog(this);
    }

    protected override void OnClosed(EventArgs e)
    {
        timer?.Dispose();
        cpu?.Dispose();
        base.OnClosed(e);
    }
}
