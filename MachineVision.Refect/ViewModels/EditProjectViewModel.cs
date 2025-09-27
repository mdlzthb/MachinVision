using HalconDotNet;
using MachineVision.Core;
using MachineVision.Refect.Service;
using MachineVision.Refect.UI;
using MachineVision.Shared.Models;
using Prism.Commands;
using Prism.Modularity;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Refect.ViewModels
{
    public class EditProjectViewModel : NavigationViewModel
    {
        private bool isModelChanged;

        public bool IsModelChanged
        {
            get { return isModelChanged; }
            set { isModelChanged = value;
                RaisePropertyChanged();
            }
        }
        private HImage image;

        public HImage Image
        {
            get { return image; }
            set { image = value;RaisePropertyChanged(); }
        }

        private ProjectModel models;

        public ProjectModel Models
        {
            get { return models; }
            set { models = value;
                RaisePropertyChanged();
            }
        }

        public EditProjectViewModel(TargetService targetService)
        {   ///命令初始化
            ImageResult = new ObservableCollection<ImageFile>();
            LoadedCommand = new DelegateCommand(Loaded);
            GetModelCommand = new DelegateCommand(GetModel);
            TargetService = targetService;
        }
        public TargetService TargetService { get; set; }
        private ObservableCollection<ImageFile> imageResult;

        public ObservableCollection<ImageFile> ImageResult
        {
            get { return imageResult; }
            set { imageResult = value;RaisePropertyChanged(); }
        }

        #region Command
        public DelegateCommand LoadedCommand { get; set; }
        public DelegateCommand GetModelCommand { get; set; }

        #endregion
        #region Command_Method
        /// <summary>
        /// 获取参考点信息
        /// </summary>
        private void GetModel()
        {
            //HObject image = new HObject();
            //HOperatorSet.Rgb1ToGray(Image,out image);
            //TargetService.Refer(image,Models);
            //IsModelChanged = !IsModelChanged;
        }
        private void Loaded()
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "请选择加载图像";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var files = new DirectoryInfo(dialog.SelectedPath).GetFiles();
                ImageResult.Clear();
                foreach (var file in files)
                {
                    ImageResult.Add(new ImageFile
                    {
                        FileName = file.Name,
                        FilePath = file.FullName,
                    });
                }
            }
        }

        #endregion
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            if (navigationContext.Parameters.ContainsKey("Value"))
            {
                Models = navigationContext.Parameters.GetValue<ProjectModel>("Value");
            }
            base.OnNavigatedTo(navigationContext);
        }
    }
}
