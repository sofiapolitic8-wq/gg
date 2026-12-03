using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XLV.Models;
using XLV.Services;

namespace XLV.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly AdbService _adb = new();
    private readonly ScrcpyService _scrcpy = new();

    public AppSettings Settings { get; } = SettingsStore.Load();
    public ObservableCollection<DeviceInfo> Devices { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LaunchCommand))]
    [NotifyCanExecuteChangedFor(nameof(EnableWifiCommand))]
    private DeviceInfo? selectedDevice;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LaunchCommand))]
    [NotifyCanExecuteChangedFor(nameof(StopCommand))]
    private bool isStreaming;

    [ObservableProperty] private string status = "Idle";
    [ObservableProperty] private string log = "";
    [ObservableProperty] private string wifiAddress = "";
    [ObservableProperty] private string pairAddress = "";
    [ObservableProperty] private string pairCode = "";

    private const int MaxLogChars = 20000;

    private void Append(string line)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is null || dispatcher.HasShutdownStarted) return;

        void Do()
        {
            var text = Log + $"[{DateTime.Now:HH:mm:ss}] {line}{Environment.NewLine}";
            Log = text.Length > MaxLogChars ? text[^MaxLogChars..] : text;
        }

        if (dispatcher.CheckAccess()) Do();
        else dispatcher.BeginInvoke(Do);
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        Status = "Scanning…";
        try
        {
            await Task.Run(ToolPaths.EnsureTools);
            var list = await _adb.ListDevicesAsync();
            var previous = SelectedDevice?.Serial;
            Devices.Clear();
            foreach (var d in list) Devices.Add(d);
            SelectedDevice = Devices.FirstOrDefault(d => d.Serial == previous)
                             ?? Devices.FirstOrDefault(d => d.IsReady);
            Status = IsStreaming ? "Streaming" : (Devices.Count == 0 ? "No devices" : $"{Devices.Count} device(s)");
            Append($"Scan finished: {Devices.Count} device(s).");
        }
        catch (Exception ex)
        {
            Status = "adb unavailable";
            Append("Scan failed: " + ex.Message);
        }
    }

    /// <summary>Runs an adb action and reports failures in the log instead of crashing.</summary>
    private async Task GuardAsync(Func<Task> action)
    {
        try { await action(); }
        catch (Exception ex)
        {
            Status = "adb unavailable";
            Append("Error: " + ex.Message);
        }
    }

    private bool CanLaunch() => SelectedDevice is { IsReady: true } && !IsStreaming;

    [RelayCommand(CanExecute = nameof(CanLaunch))]
    private void Launch()
    {
        if (SelectedDevice is null) return;
        SettingsStore.Save(Settings);
        try
        {
            _scrcpy.Start(SelectedDevice.Serial, Settings, Append, code =>
            {
                var dispatcher = Application.Current?.Dispatcher;
                if (dispatcher is null || dispatcher.HasShutdownStarted) return;
                dispatcher.BeginInvoke(() =>
                {
                    IsStreaming = false;
                    Status = "Idle";
                    Append($"Session ended (exit code {code}).");
                });
            });
            IsStreaming = true;
            Status = "Streaming";
            Append($"Streaming {SelectedDevice.Model} ({SelectedDevice.Serial}).");
        }
        catch (Exception ex)
        {
            Append("Launch failed: " + ex.Message);
        }
    }

    [RelayCommand(CanExecute = nameof(IsStreaming))]
    private void Stop() => _scrcpy.Stop();

    private bool CanEnableWifi() => SelectedDevice is { IsReady: true };

    [RelayCommand(CanExecute = nameof(CanEnableWifi))]
    private async Task EnableWifiAsync()
    {
        if (SelectedDevice is null) return;
        var serial = SelectedDevice.Serial;
        Append("Reading Wi-Fi address…");
        await GuardAsync(async () =>
        {
            var ip = await _adb.GetWifiIpAsync(serial);
            if (ip is null) { Append("Could not find a Wi-Fi IP. Is the phone on Wi-Fi?"); return; }
            Append(await _adb.EnableTcpipAsync(serial));
            await Task.Delay(1500);
            Append(await _adb.ConnectAsync(ip));
            WifiAddress = ip;
            await RefreshAsync();
        });
    }

    [RelayCommand]
    private async Task ConnectAsync()
    {
        if (string.IsNullOrWhiteSpace(WifiAddress)) return;
        await GuardAsync(async () =>
        {
            Append(await _adb.ConnectAsync(WifiAddress.Trim()));
            await RefreshAsync();
        });
    }

    [RelayCommand]
    private async Task PairAsync()
    {
        if (string.IsNullOrWhiteSpace(PairAddress) || string.IsNullOrWhiteSpace(PairCode)) return;
        await GuardAsync(async () =>
            Append(await _adb.PairAsync(PairAddress.Trim(), PairCode.Trim())));
    }

    [RelayCommand]
    private async Task DisconnectAllAsync()
    {
        await GuardAsync(async () =>
        {
            Append(await _adb.DisconnectAllAsync());
            await RefreshAsync();
        });
    }

    public void Shutdown()
    {
        SettingsStore.Save(Settings);
        _scrcpy.Stop();
    }
}
