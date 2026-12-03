using System.Text.RegularExpressions;
using XLV.Models;

namespace XLV.Services;

public sealed class AdbService
{
    public async Task<List<DeviceInfo>> ListDevicesAsync()
    {
        var (_, output) = await ToolPaths.RunAsync(ToolPaths.Adb, ["devices", "-l"]);
        var result = new List<DeviceInfo>();
        foreach (var raw in output.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var line = raw.Trim();
            if (line.StartsWith("List of") || line.StartsWith("*")) continue;
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) continue;

            var model = parts.FirstOrDefault(x => x.StartsWith("model:"))?.Substring(6).Replace('_', ' ');
            result.Add(new DeviceInfo
            {
                Serial = parts[0],
                State = parts[1],
                Model = string.IsNullOrWhiteSpace(model) ? "Android device" : model
            });
        }
        return result;
    }

    public async Task<string?> GetWifiIpAsync(string serial)
    {
        var (_, output) = await ToolPaths.RunAsync(ToolPaths.Adb, ["-s", serial, "shell", "ip", "route"]);
        foreach (var line in output.Split('\n').OrderByDescending(l => l.Contains("wlan")))
        {
            var m = Regex.Match(line, @"src (\d{1,3}(?:\.\d{1,3}){3})");
            if (m.Success) return m.Groups[1].Value;
        }
        return null;
    }

    public async Task<string> EnableTcpipAsync(string serial)
    {
        var (_, o) = await ToolPaths.RunAsync(ToolPaths.Adb, ["-s", serial, "tcpip", "5555"]);
        return o.Trim();
    }

    public async Task<string> ConnectAsync(string address)
    {
        address = address.Trim();
        if (!address.Contains(':')) address += ":5555";
        var (_, o) = await ToolPaths.RunAsync(ToolPaths.Adb, ["connect", address]);
        return o.Trim();
    }

    public async Task<string> PairAsync(string address, string code)
    {
        var (_, o) = await ToolPaths.RunAsync(ToolPaths.Adb, ["pair", address, code]);
        return o.Trim();
    }

    public async Task<string> DisconnectAllAsync()
    {
        var (_, o) = await ToolPaths.RunAsync(ToolPaths.Adb, ["disconnect"]);
        return o.Trim();
    }
}
