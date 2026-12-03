using System.Diagnostics;
using System.IO;
using System.IO.Compression;

namespace XLV.Services;

public static class ToolPaths
{
    private const string BundleName = "scrcpy-bundle.zip";

    // scrcpy + adb are embedded in XLV.exe and unpacked once to %LOCALAPPDATA%\XLV\tools.
    private static readonly Lazy<string?> ToolsDir = new(ExtractBundle);

    /// <summary>Unpacks the embedded scrcpy + adb on first use. Safe to call from any thread.</summary>
    public static void EnsureTools() => _ = ToolsDir.Value;

    private static string? ExtractBundle()
    {
        try
        {
            var asm = typeof(ToolPaths).Assembly;
            using var res = asm.GetManifestResourceStream(BundleName);
            if (res is null) return null;                       // dev build without a bundle

            var key = $"{asm.GetName().Version}-{res.Length}";
            var root = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "XLV", "tools");
            var target = Path.Combine(root, key);
            if (File.Exists(Path.Combine(target, "adb.exe"))) return target;

            Directory.CreateDirectory(root);
            var temp = Path.Combine(root, key + ".tmp-" + Guid.NewGuid().ToString("N"));
            using (var zip = new ZipArchive(res, ZipArchiveMode.Read))
                zip.ExtractToDirectory(temp, overwriteFiles: true);

            try { Directory.Move(temp, target); }
            catch (IOException)                                  // another instance won the race
            {
                try { Directory.Delete(temp, true); } catch { }
            }
            return File.Exists(Path.Combine(target, "adb.exe")) ? target : null;
        }
        catch
        {
            return null;
        }
    }

    private static string Resolve(string file)
    {
        var dir = ToolsDir.Value;
        if (dir is not null && File.Exists(Path.Combine(dir, file))) return Path.Combine(dir, file);

        var beside = Path.Combine(AppContext.BaseDirectory, "bin", "scrcpy", file);   // dev layout
        return File.Exists(beside) ? beside : file;                                   // else PATH
    }

    public static string Scrcpy => Resolve("scrcpy.exe");
    public static string Adb => Resolve("adb.exe");

    public static async Task<(int Code, string Output)> RunAsync(string exe, string[] args, int timeoutMs = 15000)
    {
        var psi = new ProcessStartInfo(exe)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        foreach (var a in args) psi.ArgumentList.Add(a);
        using var p = Process.Start(psi) ?? throw new InvalidOperationException("Could not start " + exe);
        var stdout = p.StandardOutput.ReadToEndAsync();
        var stderr = p.StandardError.ReadToEndAsync();
        using var cts = new CancellationTokenSource(timeoutMs);
        try
        {
            await p.WaitForExitAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            try { p.Kill(true); } catch { }
            return (-1, "Timed out.");
        }
        return (p.ExitCode, (await stdout) + (await stderr));
    }
}
