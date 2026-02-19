using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using AppSwitcher.Core;
using AppSwitcher.Models;
using AppSwitcher.Win32;

namespace AppSwitcher
{
    public partial class OverlayWindow : Window
    {
        private readonly AppManager _appManager;

        public OverlayWindow(AppManager appManager)
        {
            InitializeComponent();
            _appManager = appManager;

            DataContext = _appManager;  // ⭐绑定数据上下文

            Width = SystemParameters.PrimaryScreenWidth * 0.6;
        }

        /* ========= 点击事件 ========= */

        // 点击下半候选 → 加入上半
        private void AvailableList_Click(object sender, MouseButtonEventArgs e)
        {
            if (TryGetClickedApp(e, out var app))
            {
                _appManager.AddToManaged(app);
            }
        }

        // 点击上半维护 → 移回下半
        private void ManagedList_Click(object sender, MouseButtonEventArgs e)
        {
            if (TryGetClickedApp(e, out var app))
            {
                _appManager.RemoveFromManaged(app);
            }
        }

        /* ========= 通用工具 ========= */

        private bool TryGetClickedApp(MouseButtonEventArgs e, out AppWindow app)
        {
            app = null;

            if (e.OriginalSource is FrameworkElement fe &&
                fe.DataContext is AppWindow aw)
            {
                app = aw;
                return true;
            }

            return false;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Hide();
                e.Handled = true;
            }
        }

        // 不需要 Update 方法，ObservableCollection 自动刷新 UI
    }
}