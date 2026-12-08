using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public static class WndShake
{
    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left, Top, Right, Bottom;
    }

    [SupportedOSPlatform("Windows")]
    [DllImport("kernel32.dll")]
    static extern nint GetConsoleWindow();

    [SupportedOSPlatform("Windows")]
    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(nint hwnd, out RECT rect);

    [SupportedOSPlatform("Windows")]
    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(
        nint hwnd, nint hWndInsertAfter, int X, int Y, int cx, int cy, uint flags);

    extension(Console)
    {
        public static void Shake(int durationMs, int delayMs, int strength)
        {
            // todo: x11 support
            if (!OperatingSystem.IsWindows()) return;

            nint hwnd = GetConsoleWindow();

            if (hwnd == 0 || !GetWindowRect(hwnd, out RECT rect)) return;

            int width = rect.Right - rect.Left;
            int height = rect.Bottom - rect.Top;

            Random random = Random.Shared;
            Stopwatch stopwatch = Stopwatch.StartNew();

            while (stopwatch.ElapsedMilliseconds < durationMs)
            {
                int x = rect.Left + random.Next(-strength, strength + 1);
                int y = rect.Top + random.Next(-strength, strength + 1);
                SetWindowPos(hwnd, 0, x, y, width, height, 0x0010);
                int remaining = durationMs - (int)stopwatch.ElapsedMilliseconds;
                if (remaining <= 0) break;

                Thread.Sleep(Math.Min(delayMs, remaining));
            }

            SetWindowPos(hwnd, 0, rect.Left, rect.Top, width, height, 0x0010);
        }
    }
}