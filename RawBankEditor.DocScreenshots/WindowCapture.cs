using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace RawBankEditor.DocScreenshots;

/// <summary>
/// Snímka okna tak, ako ho vykreslí Windows – vrátane (tmavého) titulku, bez neviditeľných okrajov
/// a bez zaoblených rohov. DrawToBitmap by titulok vykreslil v klasickom vzhľade a Scintillu vynechal.
/// </summary>
internal static partial class WindowCapture
{
    private const uint PwRenderFullContent = 2;
    private const int DwmwaExtendedFrameBounds = 9;
    private const int DwmwaWindowCornerPreference = 33;
    private const int DwmwcpDoNotRound = 1;
    private const int WmNcActivate = 0x0086;

    public static void Save(Form form, string file)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        using var bitmap = Capture(form);
        bitmap.Save(file, ImageFormat.Png);
    }

    private static Bitmap Capture(Form form)
    {
        var hwnd = form.Handle;
        var corner = DwmwcpDoNotRound;
        _ = DwmSetWindowAttribute(hwnd, DwmwaWindowCornerPreference, ref corner, sizeof(int));
        // harness spusteny z konzoly nedostane popredie - titulok a menu by boli neaktivne (sede), snimka ma aktivne okno
        _ = SendMessage(hwnd, WmNcActivate, 1, IntPtr.Zero);
        Pump.Events();

        GetWindowRect(hwnd, out var window);
        if (DwmGetWindowAttribute(hwnd, DwmwaExtendedFrameBounds, out var frame, Marshal.SizeOf<Rect>()) != 0)
            frame = window;

        using var full = new Bitmap(window.Width, window.Height, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(full))
        {
            var hdc = g.GetHdc();
            var ok = PrintWindow(hwnd, hdc, PwRenderFullContent);
            g.ReleaseHdc(hdc);
            if (!ok)
                form.DrawToBitmap(full, new Rectangle(0, 0, window.Width, window.Height));
        }

        // orezanie na viditeľný rám okna
        var crop = new Rectangle(frame.Left - window.Left, frame.Top - window.Top, frame.Width, frame.Height);
        crop.Intersect(new Rectangle(0, 0, full.Width, full.Height));
        return full.Clone(crop, PixelFormat.Format24bppRgb);
    }

    /// <summary>
    /// Titulky viditeľných okien tohto procesu – pri zaseknutí ukážu, ktoré modálne okno čaká.
    /// </summary>
    public static List<string> ProcessWindowTitles()
    {
        var pid = (uint)Environment.ProcessId;
        var titles = new List<string>();
        EnumWindows((hwnd, param) =>
        {
            _ = GetWindowThreadProcessId(hwnd, out var owner);
            if (owner == pid && IsWindowVisible(hwnd))
            {
                var buffer = new char[256];
                var length = GetWindowText(hwnd, buffer, buffer.Length);
                titles.Add(new string(buffer, 0, length));
            }
            return true;
        }, IntPtr.Zero);
        return titles;
    }

    private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr param);

    // spatne volanie cez delegat [LibraryImport] nepodporuje
    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr param);

    [LibraryImport("user32.dll")]
    private static partial uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool IsWindowVisible(IntPtr hwnd);

    [LibraryImport("user32.dll", EntryPoint = "GetWindowTextW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int GetWindowText(IntPtr hwnd, [Out] char[] text, int maxCount);

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect
    {
        public int Left, Top, Right, Bottom;
        public readonly int Width => Right - Left;
        public readonly int Height => Bottom - Top;
    }

    [LibraryImport("user32.dll", EntryPoint = "SendMessageW")]
    private static partial IntPtr SendMessage(IntPtr hwnd, int msg, nint wParam, IntPtr lParam);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PrintWindow(IntPtr hwnd, IntPtr hdc, uint flags);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetWindowRect(IntPtr hwnd, out Rect rect);

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmGetWindowAttribute(IntPtr hwnd, int attribute, out Rect value, int size);

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}
