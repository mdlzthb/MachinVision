using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Shared
{
    public enum ShapeType
    {
        Rectangle1,
        Rectangle2,
        Rectangle3,
        Circle,
        Ellipse,
        Region
    }
    public class DrawingInfo
    {
        public ShapeType Type {  get; set; }
        public HTuple[] Tuples { get; set; }
        public HObject HObject { get; set; }
    }
}
