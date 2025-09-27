using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MachineVision.Core.shared;

namespace MachineVision.Core.TemplateMatch
{
    public interface ITemplateMatchService 
    {
        public RoiParameters ROI { get; set; }
        public IsDisplay Setting { get; set; }
        public MethodInfo Info { get; set; }
        /// <summary>
        /// 创建模板方法
        /// </summary>
        /// <param name="reduce_image"></param>
        /// <param name="hObject"></param>
        /// <returns></returns>
        Task CreateTemplate(HObject info, HObject hObject);
        /// <summary>
        /// 模板匹配方法
        /// </summary>
        /// <param name="image"></param>
        void Run(HObject image);
    }
}
