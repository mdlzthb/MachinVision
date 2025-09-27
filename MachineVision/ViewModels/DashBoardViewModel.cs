using MachineVision.Core;
using MachineVision.Models;
using MachineVision.Services;
using Prism.Commands;
using Prism.Regions;

namespace MachineVision.ViewModels
{
    public class DashBoardViewModel : NavigationViewModel
    {
        public DashBoardViewModel(IRegionManager manager, INavigationMenuService navigationMenuService)
        {   ///获取区域管理接口
            Manager = manager;
            ///获取初始化数据
            NavigationMenuService = navigationMenuService;
            //导航命令
            NavigationCommand = new DelegateCommand<NavigationItem>(Navigation);
        }
        /// <summary>
        /// 区域管理接口
        /// </summary>
        public IRegionManager Manager { get; set; }
        public INavigationMenuService NavigationMenuService { get; }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            NavigationMenuService.InitMenu();
            base.OnNavigatedTo(navigationContext);
        }
        /// <summary>
        /// 主页导航命令绑定
        /// </summary>
        #region 功能导航跳转
        public DelegateCommand<NavigationItem> NavigationCommand { get; set; }
        private void Navigation(NavigationItem item)
        {
            Manager.Regions["MainRegion"].RequestNavigate(item.PageName);
        }

        #endregion

    }
}
