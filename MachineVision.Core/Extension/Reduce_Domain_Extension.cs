using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Core.Extension
{
    public static class Reduce_Domain_Extension
    {
        public static HObject Reduce_Domain(this HObject Image,double Row1,double Column1,double Row2,double Column2)
        {
            HOperatorSet.GenRectangle1(out HObject Rectangle,Row1,Column1,Row2,Column2);
            HOperatorSet.ReduceDomain(Image,Rectangle,out HObject ImageReduced);
            return ImageReduced;
        }
        public static HObject ImageToGray(this HObject Image)
        {
            HOperatorSet.Rgb1ToGray(Image,out HObject GrayImage);
            return GrayImage;
        }

    }
}
