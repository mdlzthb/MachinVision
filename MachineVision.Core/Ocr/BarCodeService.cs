using HalconDotNet;
using MachineVision.Core.shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MethodInfo = MachineVision.Core.shared.MethodInfo;

namespace MachineVision.Core.Ocr
{
    public class BarCodeService
    {
        public BarCodeService() 
        {
            HOperatorSet.CreateBarCodeModel(new HTuple(), new HTuple(), out hv_BarCodeHandle);
            Info = new shared.MethodInfo()
            {
                Method_Name = "find_bar_code",
                Method_Description = "Detect and read bar code symbols in an image.",
                Parameters = new List<MethodParameters>()
                {
                    new MethodParameters{Name="Image",Description="Input image. If the image has a reduced domain, the barcode search is reduced to that domain. This usually reduces the runtime of the operator. However, if the barcode is not fully inside the domain, the barcode cannot be decoded correctly.",},
                    new MethodParameters{Name="SymbolRegions",Description="Regions of the successfully decoded bar code symbols.",},
                    new MethodParameters{Name="BarCodeHandle",Description="Handle of the bar code model.",},
                    new MethodParameters{Name="CodeType ",Description="Type of the searched bar code",},
                    new MethodParameters{Name="DecodedDataStrings",Description="Data strings of all successfully decoded bar codes."}
                    },
                Predecessors = new List<string>
                {
                    "get_bar_code_result","get_bar_code_object","clear_bar_code_model"
                }


            };
        }
        public RoiParameters ROI { get; set; }
        HObject ho_SymbolRegions = null;
        HTuple hv_BarCodeHandle = new HTuple();
        HTuple hv_I = new HTuple(), hv_DecodedDataStrings = new HTuple();
        HTuple hv_Reference = new HTuple(), hv_String = new HTuple();
        HTuple hv_J = new HTuple(), hv_Char = new HTuple();
        public MethodInfo Info {  get; set; }
        public OcrMatchResult Run(HObject Image)
        {
            HOperatorSet.FindBarCode(Image, out ho_SymbolRegions, hv_BarCodeHandle, "Code 128", out hv_DecodedDataStrings);
            HOperatorSet.GetBarCodeResult(hv_BarCodeHandle, 0, "decoded_reference", out hv_Reference);
            hv_String.Dispose();
            hv_String = "";
            HTuple end_val15 = (hv_DecodedDataStrings.TupleStrlen()) - 1;
            HTuple step_val15 = 1;
            for (hv_J = 0; hv_J.Continue(end_val15, step_val15); hv_J = hv_J.TupleAdd(step_val15))
            {
                if ((int)(new HTuple(((((hv_DecodedDataStrings.TupleStrBitSelect(hv_J))).TupleOrd())).TupleLess(32))) != 0)
                {
                    hv_Char.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Char = "\\x" + (((((hv_DecodedDataStrings.TupleStrBitSelect(hv_J))).TupleOrd())).TupleString("02x"));
                    }
                }
                else
                {
                    hv_Char.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Char = hv_DecodedDataStrings.TupleStrBitSelect(hv_J);
                    }
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HTuple ExpTmpLocalVar_String = hv_String + hv_Char;
                    hv_String.Dispose();
                    hv_String = ExpTmpLocalVar_String;
                   
                }
            }
            if (!string.IsNullOrWhiteSpace(hv_String))
            {
                HOperatorSet.GenContourRegionXld(ho_SymbolRegions, out HObject contours, "border");
                return new OcrMatchResult
                {
                    Message = $"{DateTime.Now}:识别成功，结果为： " + hv_String,
                    
                    Results = new System.Collections.ObjectModel.ObservableCollection<TemplateMatchResult>()
                    {
                        new TemplateMatchResult{Contour=contours }
                    }
                };
            }
            else
            {
                return new OcrMatchResult { Message = "识别失败" };
            }
        }
    }
}
