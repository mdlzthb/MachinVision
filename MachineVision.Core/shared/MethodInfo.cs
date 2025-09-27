using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Core.shared
{
    /// <summary>
    /// 算子描述信息
    /// </summary>
    public class MethodInfo
    {
        /// <summary>
        /// 算子名称
        /// </summary>
        public string Method_Name { get; set; }
        /// <summary>
        /// 算子描述
        /// </summary>
        public string Method_Description { get; set; }
        /// <summary>
        /// 算子参数
        /// </summary>
        public List<MethodParameters> Parameters { get; set; }
        /// <summary>
        /// 相关算子
        /// </summary>
        public List<string> Predecessors { get; set; }
    }
    /// <summary>
    /// 算子参数信息
    /// </summary>
    public class MethodParameters
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string> Parameters { get; set; }
    }
}
