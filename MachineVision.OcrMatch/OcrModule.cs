using MachineVision.OcrMatch.ViewModels;
using MachineVision.OcrMatch.Views;
using Prism.Ioc;
using Prism.Modularity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.OcrMatch
{
    public class OcrModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
       
        }

        public void RegisterTypes(IContainerRegistry service)
        {
            service.RegisterForNavigation<BarCodeView, BarCodeViewModel>();
            service.RegisterForNavigation<QrCodeView, QrCodeViewModel>();
        }
    }
}
