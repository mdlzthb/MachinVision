using HalconDotNet;
using MachineVision.Core.Extension;
using MachineVision.Core.shared;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Core.Measure
{
    public class MeasureService :BindableBase
    {
		public MeasureService() 
		{
            Info = new shared.MethodInfo()
            {
                Method_Name = "find_circle",
                Method_Description = "Add a circle or a circular arc to a metrology model.",
                Parameters = new List<MethodParameters>()
                {
                   new MethodParameters(){ Name="MetrologyHandle", Description="Handle of the metrology model." },
                   new MethodParameters(){ Name="Row ", Description="Row coordinate (or Y) of the center of the circle or circular arc." },
                   new MethodParameters(){ Name="Column ", Description="Column (or X) coordinate of the center of the circle or circular arc." },
                   new MethodParameters(){ Name="Radius", Description="Radius of the circle or circular arc." },
                   new MethodParameters(){ Name="MeasureLength1 ", Description="Half length of the measure regions perpendicular to the boundary." },
                   new MethodParameters(){ Name="MeasureLength2", Description="Half length of the measure regions tangetial to the boundary." },
                   new MethodParameters(){ Name="MeasureSigma ", Description="Sigma of the Gaussian function for the smoothing." },
                   new MethodParameters(){ Name="MeasureThreshold", Description="Minimum edge amplitude." },
                   new MethodParameters(){ Name="GenParamName ", Description="Names of the generic parameters." },
                   new MethodParameters(){ Name="GenParamValue ", Description="Values of the generic parameters." },
                   new MethodParameters(){ Name="Index ", Description="Index of the created metrology object." },
                },
                Predecessors = new List<string>()
                {
                     "align_metrology_model",
                     "apply_metrology_model",
                }
            };
            RunParameters = new MeasureRunParameters();
			RunParameters.RunParameters();

		}
        private HWindow hwindow;

        public HWindow hWindow
        {
            get { return hwindow; }
            set { hwindow = value;RaisePropertyChanged(); }
        }


        public shared.MethodInfo Info {  get; set; }
		private MeasureRunParameters runParameters;

		public MeasureRunParameters RunParameters
		{
			get { return runParameters; }
			set { runParameters = value;RaisePropertyChanged(); }

		}
        HObject ho_Contour, ho_Contours;
        HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple(), hv_Row = new HTuple();
        HTuple hv_Parameter = new HTuple();
        HTuple hv_Row1 = new HTuple(), hv_Column1 = new HTuple();
        public void Run(HImage image)
        {
            if (image == null) return;
            if(RunParameters.Row==0|| RunParameters.Column==0) return;
            HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
            HOperatorSet.AddMetrologyObjectCircleMeasure
                (hv_MetrologyHandle,RunParameters.Row,RunParameters.Column,
                RunParameters.Radius,RunParameters.MeasureLenght1,
                RunParameters.MeasureLenght2,RunParameters.MeasureSigma,
                RunParameters.MeasureThreshold, new HTuple(), new HTuple(), out hv_Index);
            HOperatorSet.GetMetrologyObjectMeasures
                (out ho_Contour,hv_MetrologyHandle, "all", "all",out hv_Row1,out hv_Column1);
            HOperatorSet.ApplyMetrologyModel(image,hv_MetrologyHandle);
            HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, 0, "all", "result_type", "all_param", out hv_Parameter);
            HOperatorSet.GetMetrologyObjectResultContour(out ho_Contours, hv_MetrologyHandle, 0, "all", 1.5);
            if (hWindow != null)
            {
                HOperatorSet.SetColor(hWindow,"blue");
                hWindow.DispObj(ho_Contour);
                HOperatorSet.SetColor(hWindow,"green");
                hWindow.DispObj(ho_Contours);
                hwindow.Show_String($"查找结果：行坐标：{hv_Parameter.DArr[0]} 列坐标：{hv_Parameter.DArr[1]} 半径：{hv_Parameter.DArr[2]}", "image", 10, 10, "black", "true");
            }        
        }
	}
}
