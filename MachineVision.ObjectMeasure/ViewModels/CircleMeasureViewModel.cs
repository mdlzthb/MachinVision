using HalconDotNet;
using MachineVision.Core;
using MachineVision.Core.Measure;
using MachineVision.Shared;
using Microsoft.Win32;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Animation;

namespace MachineVision.ObjectMeasure.ViewModels
{
    public class CircleMeasureViewModel : NavigationViewModel
    {
        public CircleMeasureViewModel(MeasureService service)
        {
            Service = service;
            Reclist = new ObservableCollection<DrawingInfo>();
            LoadedImageCommand = new DelegateCommand(LoadedImage);
            RunCommand = new DelegateCommand(Run);
            GetCommand = new DelegateCommand(Get);

        }
        public MeasureService Service { get; set; }
        #region 参数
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
        /// 绑定图像属性
        /// </summary>
        private HImage image;

        public HImage Image
        {
            get { return image; }
            set
            {
                image = value;
                RaisePropertyChanged();
            }
        }
        #endregion
        #region Command
        public DelegateCommand RunCommand { get; set; }
        public DelegateCommand LoadedImageCommand { get; set; }
        public DelegateCommand GetCommand { get; set; }
        #endregion
        #region Command_Method
        private void LoadedImage()
        {
           OpenFileDialog dialog = new OpenFileDialog();
           var File = dialog.ShowDialog();
            if ((bool)File)
            {
                HImage image = new HImage();
                image.ReadImage(dialog.FileName);
                Image = image;
            }
        }
        private void Run()
        {
            Service.Run(Image);
        }
        private void Get()
        {
            var Circle = Reclist.FirstOrDefault(t=>t.Type==ShapeType.Circle);
            if (Circle != null)
            {
                Service.RunParameters.Row = Circle.Tuples[0];
                Service.RunParameters.Column = Circle.Tuples[1];
                Service.RunParameters.Radius = Circle.Tuples[2];
            }
        }


        #endregion
    }
}
