using System.Drawing;
using System.Runtime.InteropServices;

namespace TaskbarDataDemo;

internal static class NativeMethods
{
    internal const int MA_NOACTIVATE = 3;
    internal const int WM_MOUSEACTIVATE = 0x0021;
    internal const int WS_EX_NOACTIVATE = 0x08000000;
    internal const int WS_EX_TOOLWINDOW = 0x00000080;
    internal const uint SWP_NOSIZE = 0x0001;
    internal const uint SWP_NOACTIVATE = 0x0010;
    internal const uint SWP_NOOWNERZORDER = 0x0200;
    internal const uint SWP_SHOWWINDOW = 0x0040;
    internal static readonly nint HWND_TOPMOST = -1;

    internal static bool TryPositionLeftOfNotificationArea(nint overlayHandle)
    {
        if (overlayHandle == nint.Zero || !TryGetWindowRectangle(overlayHandle, out var overlayBounds))
        {
            return false;
        }

        var taskbarHandle = FindWindow("Shell_TrayWnd", null);
        if (taskbarHandle == nint.Zero || !TryGetWindowRectangle(taskbarHandle, out var taskbarBounds))
        {
            return false;
        }

        var notificationAreaHandle = FindWindowEx(taskbarHandle, nint.Zero, "TrayNotifyWnd", null);
        var notificationAreaBounds = TryGetWindowRectangle(notificationAreaHandle, out var bounds)
            ? bounds
            : taskbarBounds;

        const int gap = 4;
        var isHorizontal = taskbarBounds.Width > taskbarBounds.Height;
        Point position;

        if (isHorizontal)
        {
            position = new Point(
                notificationAreaBounds.Left - overlayBounds.Width - gap,
                taskbarBounds.Top + Math.Max(0, (taskbarBounds.Height - overlayBounds.Height) / 2)
            );
        }
        else
        {
            position = new Point(
                taskbarBounds.Left + Math.Max(0, (taskbarBounds.Width - overlayBounds.Width) / 2),
                notificationAreaBounds.Top - overlayBounds.Height - gap
            );
        }

        return SetWindowPos(
            overlayHandle,
            HWND_TOPMOST,
            position.X,
            position.Y,
            0,
            0,
            SWP_NOSIZE | SWP_NOACTIVATE | SWP_NOOWNERZORDER | SWP_SHOWWINDOW
        );
    }

    private static bool TryGetWindowRectangle(nint handle, out Rectangle rectangle)
    {
        rectangle = Rectangle.Empty;
        if (handle == nint.Zero || !GetWindowRect(handle, out var nativeRectangle))
        {
            return false;
        }

        rectangle = Rectangle.FromLTRB(
            nativeRectangle.Left,
            nativeRectangle.Top,
            nativeRectangle.Right,
            nativeRectangle.Bottom
        );
        return true;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    internal static extern nint FindWindow(string className, string? windowName);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    internal static extern nint FindWindowEx(
        nint parentHandle,
        nint childAfterHandle,
        string className,
        string? windowName
    );

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowRect(nint handle, out NativeRectangle rectangle);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool SetWindowPos(
        nint handle,
        nint insertAfter,
        int x,
        int y,
        int width,
        int height,
        uint flags
    );

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRectangle
    {
        internal int Left;
        internal int Top;
        internal int Right;
        internal int Bottom;
    }
}
