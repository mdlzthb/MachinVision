using HalconDotNet;
using MachineVision.Core.Extension;
using MachineVision.Core.shared;
using MachineVision.Core.TemplateMatch;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MachineVision.Core.ShapeModel
{
    public class TemplateMatchService : BindableBase, ITemplateMatchService
    {
        private MatchResult result;

        public MatchResult Result
        {
            get { return result; }
            set { result = value;
                RaisePropertyChanged();
            }
        }

        public TemplateMatchService()
        {
            Info = new MethodInfo()
            {
                Method_Name = "find_shape_model",
                Method_Description = "查找图像中形状模型的最佳匹配项",
                Parameters = new List<MethodParameters>()
                {
                    new MethodParameters{Name="Image",Description="Input image in which the model should be found.",},
                    new MethodParameters{Name="ModelID",Description="Handle of the model.",},
                    new MethodParameters{Name="AngleStart",Description="Smallest rotation of the model.",},
                    new MethodParameters{Name="AngleExtent ",Description="Extent of the rotation angles.",},
                    new MethodParameters{Name="MinScore ",Description="Minimum score of the instances of the model to be found.",},
                    new MethodParameters{Name="NumMatches ",Description="Number of instances of the model to be found (or 0 for all matches).",},
                    new MethodParameters{Name="MaxOverlap ",Description="Maximum overlap of the instances of the model to be found.",},
                    new MethodParameters{Name="SubPixel ",Description="Subpixel accuracy if not equal to 'none'.",},
                    new MethodParameters{Name="NumLevels ",Description="Number of pyramid levels used in the matching (and lowest pyramid level to use if |NumLevels| = 2).",},
                    new MethodParameters{Name="Greediness ",Description="“Greediness” of the search heuristic (0: safe but slow; 1: fast but matches may be missed).",},
                    new MethodParameters{Name="Row ",Description="Row coordinate of the found instances of the model.",},
                    new MethodParameters{Name="Column",Description="Column coordinate of the found instances of the model.",},
                    new MethodParameters{Name="Angle",Description="Rotation angle of the found instances of the model.",},
                    new MethodParameters{Name="Score",Description="Score of the found instances of the model.",}
                },
                Predecessors = new List<string>
                {
                    "create_shape_model","read_shape_model","set_model_origin"
                }


            };
            ///初始化模板参数和运行参数
            RunParameters = new RunTemplateParameters();
            TemplateParemeters = new InputTemplateParemeters();
            RunParameters.DefaultParameter();
            TemplateParemeters.DefaultParameter();
            Setting = new IsDisplay();
            Result = new MatchResult()
            {
                Results = new System.Collections.ObjectModel.ObservableCollection<TemplateMatchResult>(),

            };

        }
        private IsDisplay setting;

        public IsDisplay Setting
        {
            get { return setting; }
            set
            {
                setting = value;
                RaisePropertyChanged();
            }
        }
        private HWindow hWindow;

        public HWindow HWindow
        {
            get { return hWindow; }
            set
            {
                hWindow = value;
                RaisePropertyChanged();
            }
        }

        /// <summary>
        /// 模板参数
        /// </summary>
        private InputTemplateParemeters templateParameters;

        public InputTemplateParemeters TemplateParemeters
        {
            get { return templateParameters; }
            set
            {
                templateParameters = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 运行参数
        /// </summary>
        private RunTemplateParameters runParameters;

        public RunTemplateParameters RunParameters
        {
            get { return runParameters; }
            set
            {
                runParameters = value;
                RaisePropertyChanged();
            }
        }
     
        public RoiParameters ROI { get; set; }
        public MethodInfo Info { get; set; }
        HTuple ModelID = new HTuple();
        /// <summary>
        /// 创建模板方法
        /// </summary>
        /// <param name="reduce_image"></param>
        /// <param name="hObject"></param>
        /// <returns></returns>

        public async Task CreateTemplate(HObject info, HObject hObject)
        {
            if (info == null || hObject == null)
            {
                Result.Message = $"{DateTime.Now}:输入图像无效";
                return;
            }
            HOperatorSet.ReduceDomain(hObject, info, out HObject Reduce_Image);
            HOperatorSet.CropDomain(Reduce_Image,out HObject CropImage);
            await Task.Run(() =>
            {
                HOperatorSet.CreateShapeModel(CropImage, TemplateParemeters.NumLevels, TemplateParemeters.AngleStart, TemplateParemeters.AngleExtent, TemplateParemeters.AngleStep, TemplateParemeters.Optimization,
        TemplateParemeters.Metric, TemplateParemeters.Contrast, TemplateParemeters.MinContrast, out ModelID);

            });
            Result.Message = $"{DateTime.Now}:创建模板成功";
        }
        /// <summary>
        /// 模板匹配方法
        /// </summary>
        /// <param name="image"></param>
        HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
        HTuple hv_Angle = new HTuple(), hv_Score = new HTuple();
        public void Run(HObject image)
        {
            Result.Results.Clear();
            //运行时检查图片和模板
            if (image == null)
            {
                Result.Message = $"{DateTime.Now}:输入图像格式错误";
                return;
            }
            if (ModelID.Length == (double)0)
            {
                Result.Message = $"{DateTime.Now}:输入模板格式错误";
                return;
            }
            HObject new_Image;
            HOperatorSet.GenEmptyObj(out new_Image);
            if (ROI != null)
            {
                var Reduce_Image = image.Reduce_Domain(ROI.Row1, ROI.Column1, ROI.Row2, ROI.Column2);
                new_Image = Reduce_Image;
            }
            else
            {
                new_Image = image;
            }
            HOperatorSet.FindShapeModel(new_Image, ModelID, RunParameters.AngleStart, RunParameters.AngleExtent, RunParameters.MinScore, RunParameters.NumMatches,
            RunParameters.MaxOVerlap, RunParameters.SubPixel, RunParameters.NumLevels, RunParameters.Greediness, out hv_Row, out hv_Column, out hv_Angle, out hv_Score);

            HOperatorSet.GetShapeModelContours(out HObject modelContours, ModelID, 1);
            for (int i = 0; i < hv_Score.Length; i++)
            {
                HOperatorSet.VectorAngleToRigid(0, 0, 0, hv_Row.DArr[i], hv_Column.DArr[i], hv_Angle.DArr[i], out HTuple homMat2D);
                HOperatorSet.AffineTransContourXld(modelContours, out HObject TransContour, homMat2D);
                Result.Results.Add(new TemplateMatchResult
                {
                    Index = i + 1,
                    Score = hv_Score.DArr[i],
                    Angle = hv_Angle.DArr[i],
                    Row = hv_Row.DArr[i],
                    Column = hv_Column.DArr[i],
                    Contour = TransContour,

                });
            }
            if (Result.Results != null)
            {
                Result.Message = $"{DateTime.Now}:匹配成功，匹配个数为: {Result.Results.Count} 个";
                foreach (var item in Result.Results)
                {
                    ///判断是否展示中点，文本以及轮廓
                    if (Setting.IsShowCenter)
                        HWindow.DispCross(item.Row, item.Column, 50, item.Angle);
                    if (Setting.IsShowDisplayText)
                        HWindow.Show_String($"{Math.Round(item.Column, 2)},{Math.Round(item.Row, 2)}", "image", item.Row, item.Column, "red", "true");
                    if (Setting.IsShowMatchRange)
                        HWindow.DispObj(item.Contour);
                }
            }

        }
    }
   
}
