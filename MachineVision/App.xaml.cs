using MachineVision.Core.LocalDeformable;
using MachineVision.Core.Measure;
using MachineVision.Core.NccModel;
using MachineVision.Core.Ocr;
using MachineVision.Core.ShapeModel;
using MachineVision.Core.TemplateMatch;
using MachineVision.ObjectMeasure;
using MachineVision.OcrMatch;
using MachineVision.Refect;
using MachineVision.Services;
using MachineVision.Shared.Extension;
using MachineVision.TemplateMatch;
using MachineVision.ViewModels;
using MachineVision.Views;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Modularity;
using System.Windows;

namespace MachineVision
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        /// <summary>
        /// 设置启动窗口
        /// </summary>
        /// <returns></returns>
        protected override Window CreateShell()
        {
            return Container.Resolve<MainView>();
        }
        protected override void OnInitialized()
        {
            base.OnInitialized();
        }


        protected override void RegisterTypes(IContainerRegistry service)
        {
            ///注入AutoMapper
            service.Register<IAppMapper,AppMapper>();
            ///注册窗口
            service.RegisterForNavigation<SettingView, SettingViewModel>();
            service.RegisterForNavigation<DashBoardView, DashBoardViewModel>();
            ///注入服务
            service.RegisterSingleton<INavigationMenuService, NavigationMenuService>();
            service.RegisterSingleton<ITemplateMatchService,TemplateMatchService>(nameof(TemplateType.ShapeModel));
            service.RegisterSingleton<ITemplateMatchService,NccTemplateMatchService>(nameof(TemplateType.NccModel));
            service.RegisterSingleton<ITemplateMatchService, LocalDeformableService>(nameof(TemplateType.LocalDeformable));
            service.Register<BarCodeService>();
            service.Register<QrCodeService>();
            service.Register<MeasureService>();
        }
        protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
        {
            ///注入模板匹配模块
            moduleCatalog.AddModule<TemplateMatchModel>();
            //注入Ocr模块
            moduleCatalog.AddModule<OcrModule>();
            moduleCatalog.AddModule<ObjectMeasureModule>();
            moduleCatalog.AddModule<DefectModule>();
            base.ConfigureModuleCatalog(moduleCatalog);
        }
    }

}
