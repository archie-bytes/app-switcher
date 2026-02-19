using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using AppSwitcher.Models;

namespace AppSwitcher.Win32
{
    public static class WindowManager
    {
        /// <summary>
        /// 获取当前 Alt+Tab 窗口列表
        /// </summary>
        public static List<AppWindow> GetAltTabWindows()
        {
            var result = new List<AppWindow>();

            NativeMethods.EnumWindows((hWnd, lParam) =>
            {
                if (!IsAltTabWindow(hWnd))
                    return true;

                result.Add(new AppWindow
                {
                    Handle = hWnd,
                    Title = NativeMethods.GetWindowTitle(hWnd),
                    Icon = GetWindowIcon(hWnd)
                });

                return true;
            }, IntPtr.Zero);

            return result;
        }

        /// <summary>
        /// 判断是否属于 Alt+Tab 显示的窗口
        /// </summary>
        private static bool IsAltTabWindow(IntPtr hWnd)
        {
            if (!NativeMethods.IsWindowVisible(hWnd))
                return false;

            if (NativeMethods.GetWindowTextLength(hWnd) == 0)
                return false;

            int exStyle = NativeMethods.GetWindowLong(hWnd, NativeMethods.GWL_EXSTYLE);

            if ((exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0)
                return false;

            IntPtr owner = NativeMethods.GetWindow(hWnd, NativeMethods.GW_OWNER);
            if (owner != IntPtr.Zero &&
                (exStyle & NativeMethods.WS_EX_APPWINDOW) == 0)
                return false;

            if (NativeMethods.DwmGetWindowAttribute(
                    hWnd,
                    NativeMethods.DWMWA_CLOAKED,
                    out int cloaked,
                    sizeof(int)) == 0)
            {
                if (cloaked != 0)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// 获取窗口图标（HICON → ImageSource）
        /// </summary>
        private static ImageSource? GetWindowIcon(IntPtr hWnd)
        {
            try
            {
                // 尝试 WM_GETICON
                IntPtr hIcon = NativeMethods.SendMessage(hWnd, NativeMethods.WM_GETICON, NativeMethods.ICON_SMALL2, 0);

                // 再尝试窗口类小图标
                if (hIcon == IntPtr.Zero)
                    hIcon = NativeMethods.GetClassLongPtr(hWnd, NativeMethods.GCL_HICONSM);

                // 最后尝试 exe 图标
                if (hIcon == IntPtr.Zero)
                    hIcon = GetExeIcon(hWnd);

                if (hIcon == IntPtr.Zero)
                    return null;

                // 转 WPF ImageSource
                return Imaging.CreateBitmapSourceFromHIcon(
                    hIcon,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromWidthAndHeight(60, 60));
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 获取窗口所属 exe 的图标（HICON）
        /// </summary>
        private static IntPtr GetExeIcon(IntPtr hWnd)
        {
            try
            {
                NativeMethods.GetWindowThreadProcessId(hWnd, out uint pid);
                var process = Process.GetProcessById((int)pid);
                string exePath = process.MainModule.FileName;

                NativeMethods.SHFILEINFO shinfo = new NativeMethods.SHFILEINFO();
                IntPtr hImg = NativeMethods.SHGetFileInfo(
                    exePath,
                    0,
                    ref shinfo,
                    (uint)Marshal.SizeOf(shinfo),
                    NativeMethods.SHGFI_ICON | NativeMethods.SHGFI_SMALLICON);

                return shinfo.hIcon;
            }
            catch
            {
                return IntPtr.Zero;
            }
        }
    }
}
