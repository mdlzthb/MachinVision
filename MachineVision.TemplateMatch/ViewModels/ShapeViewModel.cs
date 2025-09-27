using MachineVision.Core.TemplateMatch;
using System;
using Prism.Ioc;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Commands;
using HalconDotNet;
using System.Collections.ObjectModel;
using MachineVision.Core;
using Microsoft.Win32;
using MachineVision.Shared;
using MachineVision.Core.shared;

namespace MachineVision.TemplateMatch.ViewModels
{
    public class ShapeViewModel: NavigationViewModel
    {
        public ITemplateMatchService MatchService { get; set; }
        public ShapeViewModel()
        {
            
            MatchService = ContainerLocator.Current.Resolve<ITemplateMatchService>(nameof(TemplateType.ShapeModel));
            ///初始化命令
            RunCommand = new DelegateCommand(Run);
            LoadedImageCommand = new DelegateCommand(LoadedImage);
            SetROICommand = new DelegateCommand(SetROI);
            CreateTemplateCommand = new DelegateCommand(CreateTemplate);
            //初始化绘制对象列表
            Reclist = new ObservableCollection<DrawingInfo>();
            
        }
        /// <summary>
        /// 绑定掩膜对象
        /// </summary>
        private HObject maskHObject;

        public HObject MaskHObject
        {
            get { return maskHObject; }
            set { maskHObject = value;RaisePropertyChanged(); }
        }



        /// <summary>
        /// 绑定图像属性
        /// </summary>
        private HImage image;

        public HImage Image
        {
            get { return image; }
            set { image = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 存储绘制对象列表
        /// </summary>
        private ObservableCollection<DrawingInfo> recList;

        public ObservableCollection<DrawingInfo> Reclist
        {
            get { return recList; }
            set { recList = value;
                RaisePropertyChanged();
            }
        }


        #region Command_Method
        private void CreateTemplate()
        {   
            var Hobject = Reclist.FirstOrDefault();

                if (Hobject != null)
                {
                    if (MaskHObject == null)
                    {
                        MatchService.CreateTemplate(Hobject.HObject, Image);
                    }
                    else
                    {
                        HOperatorSet.Difference(Hobject.HObject, MaskHObject, out HObject regionDifference);
                        MatchService.CreateTemplate(regionDifference, Image);
                    }  
                }

        }

        private void SetROI()
        {
            var Hobject = Reclist.FirstOrDefault();
            if (Hobject != null && Hobject.Type==ShapeType.Rectangle1)
            {
                MatchService.ROI = new RoiParameters
                {
                    Row1 = Hobject.Tuples[0],
                    Column1 = Hobject.Tuples[1],
                    Row2 = Hobject.Tuples[2],
                    Column2 = Hobject.Tuples[3]
                };
            }

        }

        private void LoadedImage()
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            var file = fileDialog.ShowDialog();
            if ((bool)file)
            {
                HImage image = new HImage();
                image.ReadImage(fileDialog.FileName);
                Image = image;
            }
        }


        private void Run()
         {
            MatchService.Run(Image);
          
        }
        private string message;

        public string Message
        {
            get { return message; }
            set { message = value;
                RaisePropertyChanged();
            }
        }

        #endregion


        #region Command
        public DelegateCommand RunCommand { get; set; }
            public DelegateCommand LoadedImageCommand { get; set; }
            public DelegateCommand SetROICommand { get; set; }
            public DelegateCommand CreateTemplateCommand { get; set; }
        #endregion
        
        
    }
}
