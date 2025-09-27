using MachineVision.Core;
using MachineVision.Models;
using MachineVision.Services;
using Prism.Commands;
using Prism.Regions;
using System.Diagnostics.Eventing.Reader;
using System.Xml.Linq;

namespace MachineVision.ViewModels
{
    public class MainViewModel : NavigationViewModel
    {
        public MainViewModel(IRegionManager manager, INavigationMenuService navigationMenuService)
        {
            NavigationMenuService = navigationMenuService;
            NavigationMenuService.InitMenu();
            ///全部下拉框命令
            TotalCommand = new DelegateCommand<NavigationItem>(Total);
            Manager = manager;

        }
        /// <summary>
        /// 区域管理接口
        /// </summary>
        public IRegionManager Manager { get; set; }
        public INavigationMenuService NavigationMenuService { get; set; }
        #region 全部选项控制命令
        /// <summary>
        /// 控制全部下拉框字段
        /// </summary>
        private bool isTotalOpen;

        public bool IsTotalOpen
        {
            get { return isTotalOpen; }
            set
            {
                isTotalOpen = value;
                RaisePropertyChanged();
            }
        }

        /// <summary>
        /// 全部下拉框命令
        /// </summary>
        public DelegateCommand<NavigationItem> TotalCommand { get; set; }
        private void Total(NavigationItem item)
        {
            if (item == null) return;
            Open(item);
        }
        /// <summary>
        /// 首页导航栏功能
        /// </summary>
        /// <param name="PageName"></param>
        private void Open(NavigationItem name)
        {
            if (name.Name.Equals("全部"))
            {
                IsTotalOpen = true;
            }
            else
            {
                Manager.Regions["MainRegion"].RequestNavigate(name.PageName);
                IsTotalOpen = false;
            }
        }
      
        #endregion
        #region 导航方法

        #endregion


    }
}
