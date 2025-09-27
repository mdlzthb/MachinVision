using MachineVision.Core.LocalDeformable;
using MachineVision.Core.TemplateMatch;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Ioc;
using System.IO;
using MachineVision.Core;
using HalconDotNet;
using Prism.Commands;
using Microsoft.Win32;
using System.Windows.Documents;
using MachineVision.Shared;
using System.Collections.ObjectModel;
namespace MachineVision.TemplateMatch.ViewModels
{
    public class LocalDeformableViewModel :NavigationViewModel
    {
        public LocalDeformableViewModel()
        {
            Service = ContainerLocator.Current.Resolve<ITemplateMatchService>(nameof(TemplateType.LocalDeformable));
            Reclist = new ObservableCollection<DrawingInfo>();
            ///命令初始化
            RunCommand = new DelegateCommand(Run);
            LoadedImageCommand = new DelegateCommand(LoadedImage);
            CreateTemplateCommand = new DelegateCommand(CreateTemplate);
        }
        public ITemplateMatchService Service { get; set; }
        /// <summary>
        /// 存储绘制对象列表
        /// </summary>
        private ObservableCollection<DrawingInfo> recList;

        public ObservableCollection<DrawingInfo> Reclist
        {
            get { return recList; }
            set
            {
                recList = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 绑定加载的图片
        /// </summary>
        private HObject image;

        public HObject Image
        {
            get { return image; }
            set { image = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 绑定掩膜对象
        /// </summary>
        private HObject maskHObject;

        public HObject MaskHObject
        {
            get { return maskHObject; }
            set { maskHObject = value; RaisePropertyChanged(); }
        }
        #region Command
        public DelegateCommand LoadedImageCommand { get; set; }
        public DelegateCommand RunCommand { get; set; }
        public DelegateCommand CreateTemplateCommand { get; set; }

        #endregion
        #region Command_Method
        private void LoadedImage()
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            HImage image = new HImage();
            var file = fileDialog.ShowDialog();
            if ((bool)file)
            {
                image.ReadImage(fileDialog.FileName);
                Image = image;
            }
        }
        private void Run()
        {
            Service.Run(Image);
        }
        private void CreateTemplate()
        {
            var Hobject = Reclist.FirstOrDefault();
            if (Hobject != null)
            {
                if (MaskHObject == null)
                {
                    Service.CreateTemplate(Image, Hobject.HObject);
                }
                else
                {
                    HOperatorSet.Difference(Hobject.HObject, MaskHObject, out HObject regionDifference);
                    Service.CreateTemplate(Image, regionDifference);
                }
            }
        }
        #endregion

    }
}
