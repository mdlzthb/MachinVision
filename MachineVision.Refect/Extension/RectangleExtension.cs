using MachineVision.Refect.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Refect.Extension
{
    public static class RectangleExtension
    {
        /// <summary>
        /// 返回参考点的左上角坐标和右下角坐标
        /// </summary>
        /// <param name="Width"></param>
        /// <param name="Height"></param>
        /// <param name="Row"></param>
        /// <param name="Column"></param>
        /// <returns></returns>
        public static RectangleLocationModel GetLocation(double Width,double Height,double Row,double Column)
        {
            var X1 = Column - Width / 2;
            var Y1 = Row - Height / 2;
            var X2 = Column + Width / 2;
            var Y2 = Row + Height / 2;
            return new RectangleLocationModel { X1 = X1, Y1 = Y1, X2 = X2,Y2=Y2};
        }
    }
}
