using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using AppSwitcher.Models;
using AppSwitcher.Win32;

namespace AppSwitcher.Core
{
    public class AppManager
    {
        // 上半维护列表
        public ObservableCollection<AppWindow> ManagedApps { get; } = new();

        // 下半候选列表
        public ObservableCollection<AppWindow> AvailableApps { get; } = new();

        private int _currentIndex = 0;

        /// <summary>
        /// 当前激活的 App
        /// </summary>
        public AppWindow Current =>
            ManagedApps.Count == 0 ? null : ManagedApps[_currentIndex];

        /// <summary>
        /// 添加到上半区
        /// </summary>
        public void AddToManaged(AppWindow app)
        {
            if (ManagedApps.Any(a => a.Handle == app.Handle)) return;

            ManagedApps.Add(app);
            AvailableApps.Remove(app);

            // 设置为 active
            if (ManagedApps.Count == 1)
            {
                _currentIndex = ManagedApps.Count - 1;
                UpdateActive();
                WindowActivator.Activate(this.Current.Handle);
            }
        }

        /// <summary>
        /// 从上半区移回下半
        /// </summary>
        public void RemoveFromManaged(AppWindow app)
        {
            if (!ManagedApps.Contains(app)) return;
            ManagedApps.Remove(app);
            AvailableApps.Add(app);

            if (app.IsActive)
            {
                app.IsActive = false;
                if (ManagedApps.Count > 0)
                {
                    ManagedApps[0].IsActive = true;
                    _currentIndex = 0;
                }
            }

            UpdateActive();
        }

        /// <summary>
        /// 刷新系统候选列表
        /// </summary>
        public void RefreshAvailableApps(List<AppWindow> systemApps)
        {
            var toAdd = systemApps
                .Where(w => !ManagedApps.Any(m => m.Handle == w.Handle)
                            && !AvailableApps.Any(a => a.Handle == w.Handle))
                .ToList();

            foreach (var app in toAdd)
                AvailableApps.Add(app);
        }

        /// <summary>
        /// 切换到下一个 app
        /// </summary>
        public void Next()
        {
            if (ManagedApps.Count == 0) return;
            var targetIndex = (_currentIndex + 1) % ManagedApps.Count;
            if (targetIndex > _currentIndex)
            {
                _currentIndex = targetIndex;
                UpdateActive();
            }
        }

        /// <summary>
        /// 切换到上一个 app
        /// </summary>
        public void Previous()
        {
            if (ManagedApps.Count == 0) return;
            var targetIndex = (_currentIndex - 1 + ManagedApps.Count) % ManagedApps.Count;
            if (targetIndex < _currentIndex)
            {
                _currentIndex = targetIndex;
                UpdateActive();
            }
        }

        /// <summary>
        /// 更新 ManagedApps 中每个 AppWindow 的 IsActive
        /// </summary>
        private void UpdateActive()
        {
            for (int i = 0; i < ManagedApps.Count; i++)
            {
                ManagedApps[i].IsActive = i == _currentIndex;
            }
        }
    }
}
