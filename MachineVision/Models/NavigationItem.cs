using Prism.Mvvm;
using System.Collections.ObjectModel;

namespace MachineVision.Models
{/// <summary>
/// 菜单模型
/// </summary>
    public class NavigationItem : BindableBase
    {
        public NavigationItem(string icon, string name, string pagename,
            ObservableCollection<NavigationItem> items = null)
        {
            Items = items;
            Name = name;
            Icon = icon;
            PageName = pagename;
        }

        private ObservableCollection<NavigationItem> items;

        public ObservableCollection<NavigationItem> Items
        {
            get { return items; }
            set
            {
                items = value;
                RaisePropertyChanged();
            }
        }

        /// <summary>
        /// 图标
        /// </summary>
        private string icon;

        public string Icon
        {
            get { return icon; }
            set
            {
                icon = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 页名称
        /// </summary>
        private string pageName;

        public string PageName
        {
            get { return pageName; }
            set
            {
                pageName = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 菜单名称
        /// </summary>
        private string name;

        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                RaisePropertyChanged();
            }
        }



    }
}
