using HalconDotNet;
using MachineVision.Core.Extension;
using MachineVision.Core.shared;
using MachineVision.Core.TemplateMatch;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MachineVision.Core.NccModel
{
    public class NccTemplateMatchService :BindableBase, ITemplateMatchService
    {
        
        public NccTemplateMatchService()
        {
            ///初始化数据
            Info = new MethodInfo()
            {
                Method_Name = "find_ncc_model",
                Method_Description = "在图像中找到NCC模型的最佳匹配。",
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
                    new MethodParameters{Name="Column",Description="Column coordinate of the found instances of the model.",},
                    new MethodParameters{Name="Angle",Description="Rotation angle of the found instances of the model.",},
                    new MethodParameters{Name="Score",Description="Score of the found instances of the model.",}
                },
                Predecessors = new List<string>
                {
                    "create_ncc_model","read_ncc_model","set_ncc_model_origin"
                }


            };
            NccInput = new NccInputParameters();
            NccRun = new NccRunParameters();
            NccInput.DefaultParameter();
            NccRun.DefaultParameter();
            Setting = new IsDisplay();
            Result = new MatchResult(); 
            Result.Results = new System.Collections.ObjectModel.ObservableCollection<TemplateMatchResult>();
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
        private MatchResult result;

        public MatchResult Result
        {
            get { return result; }
            set { result = value;
                RaisePropertyChanged();
            }
        }

        private HTuple ModelId;
        public RoiParameters ROI { get; set; }
        private IsDisplay setting;

        public IsDisplay Setting
        {
            get { return setting; }
            set { setting = value;
                RaisePropertyChanged();
            }
        }

        public MethodInfo Info { get; set; }
        /// <summary>
        /// 相关性匹配输入参数
        /// </summary>
        private NccInputParameters nccInput;

        public NccInputParameters NccInput
        {
            get { return nccInput; }
            set { nccInput = value; RaisePropertyChanged(); }
        }
        /// <summary>
        /// 相关性匹配运行参数
        /// </summary>
        private NccRunParameters nccRun;

        public NccRunParameters NccRun
        {
            get { return nccRun; }
            set { nccRun = value;RaisePropertyChanged(); }
        }


        public async Task CreateTemplate(HObject image, HObject region)
        {
            if (region != null && image != null)
            {
                if (image == null || region == null)
                {
                    Result.Message = $"{DateTime.Now}:输入图像无效";
                    return;
                }
                HOperatorSet.ReduceDomain(image, region, out HObject ReducedImage);
                HOperatorSet.CropDomain(ReducedImage,out HObject CropImage);
                await Task.Run(() =>
                {
                    HOperatorSet.CreateNccModel(CropImage.ImageToGray(),
                        NccInput.NumLevels,
                        NccInput.AngleStart,
                        NccInput.AngleExtent,
                        NccInput.AngleStep,
                        NccInput.Metric, out ModelId);
                });
                Result.Message = $"{DateTime.Now}:创建模板成功";
            }
        }
        /// <summary>
        /// ncc匹配返回参数
        /// </summary>
        HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
        HTuple hv_Angle = new HTuple(), hv_Score = new HTuple();

        public void Run(HObject image)
        {
            Result.Results.Clear();
            
            if (ModelId == null)
            {
                Result.Message = $"{DateTime.Now}:输入模板格式错误";
                return ;
            }
            if (image != null)
            {
                Result.Results = new System.Collections.ObjectModel.ObservableCollection<TemplateMatchResult>();
                HOperatorSet.FindNccModel(image.ImageToGray(),ModelId,
                    NccRun.AngleStart,NccRun.AngleExtent,NccRun.MinScore,
                    NccRun.NumMatches,NccRun.MaxOVerlap,
                    NccRun.SubPixel,NccRun.NumLevels,out hv_Row,
                    out hv_Column,out hv_Angle,out hv_Score);
                for(int i = 0; i<hv_Score.Length;i++)
                {
                    Result.Results.Add(new TemplateMatchResult
                    {   Index = i + 1,
                        Row = hv_Row.DArr[i],
                        Column = hv_Column.DArr[i],
                        Score = hv_Score[i],
                        Angle = hv_Angle.DArr[i],
                        Contour = GetNccModelContours(ModelId, hv_Row.DArr[i],
                        hv_Column.DArr[i], hv_Angle.DArr[i], 0)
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
            else
            {
                Result.Message = "输入图片错误";
                return ;
            }
        }
        /// <summary>
        /// 获取相关性匹配的结果轮廓
        /// </summary>
        /// <param name="hv_ModelID"></param>
        /// <param name="hv_Row"></param>
        /// <param name="hv_Column"></param>
        /// <param name="hv_Angle"></param>
        /// <param name="hv_Model"></param>
        /// <returns></returns>
        public HObject GetNccModelContours(HTuple hv_ModelID, HTuple hv_Row, HTuple hv_Column, HTuple hv_Angle, HTuple hv_Model)
        {
            HObject ho_ModelRegion = null, ho_ModelContours = null;
            HObject ho_ContoursAffinTrans = null, ho_Cross = null;

            HTuple hv_NumMatches = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Match = new HTuple(), hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DRotate = new HTuple(), hv_HomMat2DTranslate = new HTuple();
            HTuple hv_RowTrans = new HTuple(), hv_ColTrans = new HTuple();
            HTuple hv_Model_COPY_INP_TMP = new HTuple(hv_Model);

            HOperatorSet.GenEmptyObj(out ho_ModelRegion);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            hv_NumMatches.Dispose();
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_NumMatches = new HTuple(hv_Row.TupleLength());
            }
            if ((int)(new HTuple(hv_NumMatches.TupleGreater(0))) != 0)
            {
                if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(0))) != 0)
                {
                    hv_Model_COPY_INP_TMP.Dispose();
                    HOperatorSet.TupleGenConst(hv_NumMatches, 0, out hv_Model_COPY_INP_TMP);
                }
                else if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                {
                    HTuple ExpTmpOutVar_0;
                    HOperatorSet.TupleGenConst(hv_NumMatches, hv_Model_COPY_INP_TMP, out ExpTmpOutVar_0);
                    hv_Model_COPY_INP_TMP.Dispose();
                    hv_Model_COPY_INP_TMP = ExpTmpOutVar_0;
                }
                for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_ModelID.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_ModelRegion.Dispose();
                        HOperatorSet.GetNccModelRegion(out ho_ModelRegion, hv_ModelID.TupleSelect(
                            hv_Index));
                    }
                    ho_ModelContours.Dispose();
                    HOperatorSet.GenContourRegionXld(ho_ModelRegion, out ho_ModelContours, "border_holes");
                    HTuple end_val13 = hv_NumMatches - 1;
                    HTuple step_val13 = 1;
                    for (hv_Match = 0; hv_Match.Continue(end_val13, step_val13); hv_Match = hv_Match.TupleAdd(step_val13))
                    {
                        if ((int)(new HTuple(hv_Index.TupleEqual(hv_Model_COPY_INP_TMP.TupleSelect(hv_Match)))) != 0)
                        {
                            hv_HomMat2DIdentity.Dispose();
                            HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_HomMat2DRotate.Dispose();
                                HOperatorSet.HomMat2dRotate(hv_HomMat2DIdentity, hv_Angle.TupleSelect(
                                    hv_Match), 0, 0, out hv_HomMat2DRotate);
                            }
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_HomMat2DTranslate.Dispose();
                                HOperatorSet.HomMat2dTranslate(hv_HomMat2DRotate, hv_Row.TupleSelect(hv_Match),
                                    hv_Column.TupleSelect(hv_Match), out hv_HomMat2DTranslate);
                            }
                            ho_ContoursAffinTrans.Dispose();
                            HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_ContoursAffinTrans, hv_HomMat2DTranslate);
                        }
                    }
                }
            }
            ho_ModelRegion.Dispose();
            ho_ModelContours.Dispose();

            hv_Model_COPY_INP_TMP.Dispose();
            hv_NumMatches.Dispose();
            hv_Index.Dispose();
            hv_Match.Dispose();
            hv_HomMat2DIdentity.Dispose();
            hv_HomMat2DRotate.Dispose();
            hv_HomMat2DTranslate.Dispose();
            hv_RowTrans.Dispose();
            hv_ColTrans.Dispose();

            return ho_ContoursAffinTrans;
        }
    }
}

