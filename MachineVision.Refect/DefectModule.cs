using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MachineVision.Refect.Service;
using MachineVision.Refect.ViewModels;
using MachineVision.Refect.Views;
using MachineVision.Shared.Service;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Modularity;
namespace MachineVision.Refect
{
    public class DefectModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            
        }

        public void RegisterTypes(IContainerRegistry service)
        {
            service.RegisterForNavigation<DefectView,DefectViewModel>();
            service.Register<IProjectService, ProjectService>();
            service.RegisterDialog<CreateProjectView, CreateProjectViewModel>();
            service.RegisterForNavigation<EditProjectView, EditProjectViewModel>();
            service.Register<TargetService>();
        }
    }
}
