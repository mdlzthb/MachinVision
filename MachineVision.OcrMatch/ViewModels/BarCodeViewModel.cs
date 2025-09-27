using MachineVision.Core.Ocr;
using MachineVision.Core.shared;
using MachineVision.Core;
using MachineVision.Shared;
using Microsoft.Win32;
using HalconDotNet;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.OcrMatch.ViewModels
{
    public class BarCodeViewModel : NavigationViewModel
    {
        public BarCodeService Service { get; set; }
        public BarCodeViewModel(BarCodeService service)
        {
            Service = service;
            ///初始化命令
            RunCommand = new DelegateCommand(Run);
            LoadedImageCommand = new DelegateCommand(LoadedImage);
            SetROICommand = new DelegateCommand(SetROI);
        }
        /// <summary>
        /// 存储匹配结果列表
        /// </summary>
        private OcrMatchResult matchResult;

        public OcrMatchResult MatchResult
        {
            get { return matchResult; }
            set { matchResult = value; RaisePropertyChanged(); }
        }
        /// <summary>
        /// 存储加载图像
        /// </summary>
        private HObject image;

        public HObject Image
        {
            get { return image; }
            set
            {
                image = value;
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
            set
            {
                recList = value;
                RaisePropertyChanged();
            }
        }
        #region Command
        public DelegateCommand RunCommand { get; set; }
        public DelegateCommand LoadedImageCommand { get; set; }
        public DelegateCommand SetROICommand { get; set; }
        #endregion
        #region Command_Method
        private void SetROI()
        {
            var Hobject = Reclist.FirstOrDefault();
            if (Hobject != null && Hobject.Type == ShapeType.Rectangle1)
            {
                Service.ROI = new RoiParameters
                {
                    Row1 = Hobject.Tuples[0],
                    Column1 = Hobject.Tuples[1],
                    Row2 = Hobject.Tuples[2],
                    Column2 = Hobject.Tuples[3]
                };
                MatchResult.Message = $"{DateTime.Now}:ROI已创建";
            }
            else
            {
                MatchResult.Message = $"{DateTime.Now}:绘制完区域后点击‘设置识别范围’即可设置识别区域   注:设置识别范围只能为矩形";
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
            MatchResult = Service.Run(Image);
        }
        #endregion

    }
}
