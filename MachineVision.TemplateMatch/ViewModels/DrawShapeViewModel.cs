using HalconDotNet;
using MachineVision.Core;
using MachineVision.Shared;
using Microsoft.Win32;
using Prism.Commands;
using System.Collections.ObjectModel;

namespace MachineVision.TemplateMatch.ViewModels
{
    public class DrawShapeViewModel : NavigationViewModel
    {
        public DrawShapeViewModel()
        {
            //加载图像命令
            OpenImageCommand = new DelegateCommand(OpenImage);
        }

        /// <summary>
        /// 用于绑定自定义控件图像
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
        /// 用于绑定自定义图像绘制矩形
        /// </summary>

        private ObservableCollection<DrawingInfo> recList;

        public ObservableCollection<DrawingInfo> RecList
        {
            get { return recList; }
            set { recList = value;
                RaisePropertyChanged();
            }
        }


        /// <summary>
        /// 加载图像命令
        /// </summary>
        public DelegateCommand OpenImageCommand { get; set; }
        private void OpenImage()
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            var FileName = fileDialog.ShowDialog();
            if ((bool)FileName)
            {
                HImage Himage = new HImage();
                Himage.ReadImage(fileDialog.FileName);
                Image = Himage;
            }
        }
    }
}
