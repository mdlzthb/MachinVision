using HalconDotNet;
using MachineVision.Refect.Extension;
using MachineVision.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Refect.Service
{
    public class TargetService
    {
        private int angleStart = 0, angleExtend = 0;
        private double minScore = 0.7;
        private int numMatches = 1;
        private double maxOverlap = 0.5;
        private string subPixel = "true";
        private int numLevels = 0;

        private HTuple hv_Row = new HTuple();
        private HTuple hv_Column = new HTuple();
        private HTuple hv_Angle = new HTuple();
        private HTuple hv_Score = new HTuple();

        public void Refer(HObject image,ProjectModel Model)
        {   var refer = Model.ReferSetting;
            if (image == null &&refer.ModelID) return;
            HOperatorSet.FindNccModel(image, refer.ModelID, angleStart, angleExtend,
                minScore, numMatches, maxOverlap,
                subPixel, numLevels, out hv_Row, out hv_Column, out hv_Angle, out hv_Score);
            if (hv_Score.Length > 0)
            {
                ///获取参考点的坐标信息
                var Location = RectangleExtension.GetLocation(refer.Width,refer.Height,refer.Row,refer.Column);
                refer.X1 = Location.X1;
                refer.Y1 = Location.Y1;
                refer.X2 = Location.X2;
                refer.Y2 = Location.Y2;
            }
        }
    }
}
