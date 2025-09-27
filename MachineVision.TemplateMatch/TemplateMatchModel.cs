using MachineVision.TemplateMatch.ViewModels;
using MachineVision.TemplateMatch.Views;
using Prism.Ioc;
using Prism.Modularity;

namespace MachineVision.TemplateMatch
{
    public class TemplateMatchModel : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {

        }

        public void RegisterTypes(IContainerRegistry services)
        {
            ///注册导航
            services.RegisterForNavigation<ShapeView,ShapeViewModel>();
            services.RegisterForNavigation<DrawShapeView, DrawShapeViewModel>();
            services.RegisterForNavigation<NccView, NccViewModel>();
            services.RegisterForNavigation<LocalDeformableView, LocalDeformableViewModel>();
        }
    }
}
