using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Core.shared
{
    /// <summary>
    /// 模板匹配结果模型
    /// </summary>
    public class TemplateMatchResult
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 行坐标
        /// </summary>
        public double Row { get; set; }
        /// <summary>
        /// 列坐标
        /// </summary>
        public double Column { get; set; }
        /// <summary>
        /// 匹配角度
        /// </summary>
        public double Angle { get; set; }
        /// <summary>
        ///  匹配分数
        /// </summary>
        public double Score { get; set; }
        /// <summary>
        /// 匹配轮廓
        /// </summary>
        public HObject Contour { get; set; }
    }
}
