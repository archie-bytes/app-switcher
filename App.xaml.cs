using System;
using System.Windows;
using System.Windows.Interop;
using AppSwitcher.Core;
using AppSwitcher.Win32;

namespace AppSwitcher
{
    public partial class App : Application
    {
        private const int HOTKEY_ID_SHOW = 1;
        private const int HOTKEY_ID_HIDE = 2;
        private const int HOTKEY_ID_PREV = 3;
        private const int HOTKEY_ID_NEXT = 4;

        private Window _hiddenWindow;
        private HwndSource _hwndSource;

        private OverlayWindow _overlayWindow;
        
        private AppManager _appManager = new AppManager();

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            CreateHiddenWindow();
            RegisterHotKey();
            
            _overlayWindow = new OverlayWindow(_appManager);

        }

        protected override void OnExit(ExitEventArgs e)
        {
            UnregisterHotKey();
            base.OnExit(e);
        }

        private void CreateHiddenWindow()
        {
            _hiddenWindow = new Window
            {
                Width = 0,
                Height = 0,
                WindowStyle = WindowStyle.None,
                ShowInTaskbar = false,
                ShowActivated = false
            };

            _hiddenWindow.SourceInitialized += (_, __) =>
            {
                var hwnd = new WindowInteropHelper(_hiddenWindow).Handle;
                _hwndSource = HwndSource.FromHwnd(hwnd);
                _hwndSource.AddHook(WndProc);
            };

            _hiddenWindow.Show();
            _hiddenWindow.Hide();
        }

        private void RegisterHotKey()
        {
            var hwnd = new WindowInteropHelper(_hiddenWindow).Handle;

            var success1 = NativeMethods.RegisterHotKey(
                hwnd,
                HOTKEY_ID_SHOW,
                NativeMethods.MOD_CONTROL,
                NativeMethods.VK_UP
                );
            
            var success2 = NativeMethods.RegisterHotKey(
                hwnd, 
                HOTKEY_ID_HIDE,
                NativeMethods.MOD_CONTROL,
                NativeMethods.VK_DOWN
            );
            
            var success3 = NativeMethods.RegisterHotKey(
                hwnd,
                HOTKEY_ID_PREV,
                NativeMethods.MOD_CONTROL,
                NativeMethods.VK_LEFT
            );

            
            var success4 = NativeMethods.RegisterHotKey(
                hwnd,
                HOTKEY_ID_NEXT,
                NativeMethods.MOD_CONTROL,
                NativeMethods.VK_RIGHT
                );

            if (!success1 || !success2 || !success3 || !success4)
            {
                MessageBox.Show("注册快捷键失败（可能已被占用）");
            }
        }

        private void UnregisterHotKey()
        {
            var hwnd = new WindowInteropHelper(_hiddenWindow).Handle;
            NativeMethods.UnregisterHotKey(hwnd, HOTKEY_ID_SHOW);
        }
        
        private void HandleUp()
        {
            if (_overlayWindow.IsVisible)
            {
                _overlayWindow.Hide();
                return;
            }
            _overlayWindow.Show();
            _overlayWindow.Activate();
        }
        
        private void HandleDown()
        {
            if (_overlayWindow.IsVisible)
            {
                _overlayWindow.Hide();
            }
        }
        
        private void EnsureAppList()
        {
            var systemApps = WindowManager.GetAltTabWindows();
            _appManager.RefreshAvailableApps(systemApps);
        }


        private IntPtr WndProc(
            IntPtr hwnd,
            int msg,
            IntPtr wParam,
            IntPtr lParam,
            ref bool handled)
        {
            if (msg != NativeMethods.WM_HOTKEY)
                return IntPtr.Zero;

            int hotkeyId = wParam.ToInt32();

            switch (hotkeyId)
            {
                case HOTKEY_ID_SHOW:
                    EnsureAppList();
                    HandleUp();
                    handled = true;
                    break;
                
                case HOTKEY_ID_HIDE:
                    HandleDown();
                    handled = true;
                    break;
                
                case HOTKEY_ID_PREV:
                    EnsureAppList();
                    _appManager.Previous();
                    WindowActivator.Activate(_appManager.Current?.Handle ?? IntPtr.Zero);
                    handled = true;
                    break;

                case HOTKEY_ID_NEXT:
                    EnsureAppList();
                    _appManager.Next();
                    WindowActivator.Activate(_appManager.Current?.Handle ?? IntPtr.Zero);
                    handled = true;
                    break;
            }

            return IntPtr.Zero;
        }

    }
}
