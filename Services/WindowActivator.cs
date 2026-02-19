using System;
using System.Runtime.InteropServices;
using AppSwitcher.Models;

namespace AppSwitcher.Win32
{public static class WindowActivator
    {
        public static void Activate(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero)
                return;

            // 只有最小化时才还原
            if (NativeMethods.IsIconic(hwnd))
            {
                NativeMethods.ShowWindow(hwnd, NativeMethods.SW_RESTORE);
            }

            NativeMethods.SetForegroundWindow(hwnd);
        }
    }
}