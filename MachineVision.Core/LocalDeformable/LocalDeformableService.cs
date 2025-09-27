using HalconDotNet;
using MachineVision.Core.Extension;
using MachineVision.Core.shared;
using MachineVision.Core.TemplateMatch;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;

namespace MachineVision.Core.LocalDeformable
{
    public class LocalDeformableService : BindableBase,ITemplateMatchService
    {
        public LocalDeformableService()
        {
            Info = new MethodInfo()
            {
                Method_Name = "find_local_deformable_model",
                Method_Description = "Find the best matches of a local deformable model in an image.",
                Parameters = new List<MethodParameters>()
                {
                   new MethodParameters(){ Name="Image", Description="Input image in which the model should be found." },
                   new MethodParameters(){ Name="ImageRectified", Description="Rectified image of the found model." },
                   new MethodParameters(){ Name="VectorField", Description="Vector field of the rectification transformation." },
                   new MethodParameters(){ Name="DeformedContours", Description="Contours of the found instances of the model." },
                   new MethodParameters(){ Name="ModelID", Description="Handle of the model." },
                   new MethodParameters(){ Name="AngleStart", Description="Smallest rotation of the model." },
                   new MethodParameters(){ Name="AngleExtent", Description="Extent of the rotation angles." },
                   new MethodParameters(){ Name="ScaleRMin", Description="Minimum scale of the model in row direction." },
                   new MethodParameters(){ Name="ScaleRMax", Description="Maximum scale of the model in row direction." },
                   new MethodParameters(){ Name="ScaleCMin", Description="Minimum scale of the model in column direction." },
                   new MethodParameters(){ Name="ScaleCMax", Description="Maximum scale of the model in column direction." },
                   new MethodParameters(){ Name="MinScore", Description="Minumum score of the instances of the model to be found." },
                   new MethodParameters(){ Name="NumMatches", Description="Number of instances of the model to be found (or 0 for all matches)." },
                   new MethodParameters(){ Name="MaxOverlap", Description="Maximum overlap of the instances of the model to be found." },
                   new MethodParameters(){ Name="NumLevels", Description="Number of pyramid levels used in the matching." },
                   new MethodParameters(){ Name="Greediness", Description="“Greediness” of the search heuristic (0: safe but slow; 1: fast but matches may be missed)." },
                   new MethodParameters(){ Name="ResultType", Description="Switch for requested iconic result." },
                   new MethodParameters(){ Name="GenParamName", Description="The general parameter names." },
                   new MethodParameters(){ Name="GenParamValue", Description="Values of the general parameters." },
                },
                Predecessors = new List<string>()
                {
                     "create_local_deformable_model",
                     "create_local_deformable_model_xld",
                     "read_deformable_model",
                },
            };
            RunParameters = new LocalDeformableRunParameters();
            InputParameters = new LocalDeformableInputParameters();
            Setting = new IsDisplay();
            InputParameters.Default();
            RunParameters.Defalut();
            
            MatchResult = new MatchResult();
            MatchResult.Results = new System.Collections.ObjectModel.ObservableCollection<TemplateMatchResult>();
        }
        private HWindow hWindow;

        public HWindow HWindow
        {
            get { return hWindow; }
            set { hWindow = value;
                RaisePropertyChanged();
            }
        }

        public RoiParameters ROI { get; set; }
        public IsDisplay Setting { get; set ; }
        public MethodInfo Info { get; set; }
        /// <summary>
        /// 绑定返回结果
        /// </summary>
        private MatchResult matchResult;

        public MatchResult MatchResult
        {
            get { return matchResult; }
            set { matchResult = value; RaisePropertyChanged(); }
        }
        /// <summary>
        /// 运行参数绑定对象
        /// </summary>
        private LocalDeformableRunParameters runParameters;

        public LocalDeformableRunParameters RunParameters
        {
            get { return runParameters; }
            set { runParameters = value
                    ;RaisePropertyChanged(); }
        }
        /// <summary>
        /// 输入参数绑定对象
        /// </summary>
        private LocalDeformableInputParameters inputParameters;

        public LocalDeformableInputParameters InputParameters
        {
            get { return inputParameters; }
            set { inputParameters = value;
                RaisePropertyChanged();
            }
        }
        public HTuple ModelId;

        public HObject Crop_Region;

        public async Task CreateTemplate(HObject image, HObject hObject)
        {
            HOperatorSet.ReduceDomain(image, hObject,out HObject reduce);
            HOperatorSet.CropDomain(reduce, out Crop_Region);
            await Task.Run(() =>
            {
                HOperatorSet.CreateLocalDeformableModel(Crop_Region,
                    InputParameters.NumLevels,
                    InputParameters.AngleStart,
                    InputParameters.AngleExtent,
                    InputParameters.AngleStep,
                    InputParameters.ScaleRmin,
                    InputParameters.ScaleRmax,
                    InputParameters.ScaleRstep,
                    InputParameters.ScaleCmin,
                    InputParameters.ScaleCmax,
                    InputParameters.ScaleCstep,
                    InputParameters.Optimization,
                    InputParameters.Metric,
                InputParameters.Contrast,
                    InputParameters.MinContrast, new HTuple(), new HTuple(), out ModelId);

            });
            MatchResult.Message = $"{DateTime.Now}:创建模板成功";
        }

        public void Run(HObject image)
        {
            if (image == null)
            {
                MatchResult.Message = "输入图像无效";
                return;
            }

            if (ModelId == null)
            {
                MatchResult.Message = "输入模板无效";
                return;
            }
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Score = new HTuple();
            HOperatorSet.FindLocalDeformableModel(image,
               out RunParameters.ImageRectified,
               out RunParameters.VectorField,
               out RunParameters.DeformedContours,
               ModelId,
               RunParameters.AngleStart,
               RunParameters.AngleExtent,
               RunParameters.ScaleRmin,
               RunParameters.ScaleRmax,
               RunParameters.ScaleCmin,
               RunParameters.ScaleCmax,
               RunParameters.MinScore,
               RunParameters.NumMatches,
               RunParameters.MaxOverlap,
               RunParameters.NumLevels,
               RunParameters.Greediness,
               ((new HTuple("image_rectified"))
               .TupleConcat("vector_field"))
               .TupleConcat("deformed_contours"),
               new HTuple(),
               new HTuple(), out hv_Score, out hv_Row, out hv_Column);
            for(int i = 0; i < hv_Score.Length; i++)
            {
                MatchResult.Results.Add(new TemplateMatchResult
                {
                    Index = i+1,
                    Row = hv_Row.DArr[i],
                    Column = hv_Column.DArr[i],
                    Score = hv_Score[i]

                });
            }
            if (MatchResult.Results != null)
            {
                MatchResult.Message = $"{DateTime.Now}:匹配成功，匹配个数为: {MatchResult.Results.Count} 个";
                foreach (var item in MatchResult.Results)
                {
                    ///判断是否展示中点，文本以及轮廓
                    if (Setting.IsShowCenter)
                        HWindow.DispCross(item.Row, item.Column, 50, item.Angle);
                    if (Setting.IsShowDisplayText)
                        HWindow.Show_String($"{Math.Round(item.Column, 2)},{Math.Round(item.Row, 2)}", "image", item.Row, item.Column, "red", "true");
                }
            }
            else
            {
                MatchResult.Message = "输入图片错误";
            }
        }
    }
    
}
