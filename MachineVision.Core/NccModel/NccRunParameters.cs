using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Core.NccModel
{
    public class NccRunParameters:BindableBase
    {
        private double angleStart;
        private double angleExtent;
        private double minScore;
        private int numMatches;
        private double maxOVerlap;
        private string subPixel;
        private int numLevels;
        /// <summary>
        /// 模板旋转起始角度
        /// </summary>
        public double AngleStart
        {
            get { return angleStart; }
            set
            {
                angleStart = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 模板旋转角度范围
        /// </summary>
        public double AngleExtent
        {
            get { return angleExtent; }
            set
            {
                angleExtent = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 最小匹配分数
        /// </summary>
        public double MinScore
        {
            get { return minScore; }
            set
            {
                minScore = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 匹配个数
        /// </summary>
        public int NumMatches
        {
            get { return numMatches; }
            set
            {
                numMatches = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 重叠率
        /// </summary>
        public double MaxOVerlap
        {
            get { return maxOVerlap; }
            set
            {
                maxOVerlap = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 精度设置
        /// </summary>
        public string SubPixel
        {
            get { return subPixel; }
            set
            {
                subPixel = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 金字塔层数
        /// </summary>
        public int NumLevels
        {
            get { return numLevels; }
            set
            {
                numLevels = value;
                RaisePropertyChanged();
            }
        }

        public  void DefaultParameter()
        {
            AngleStart = 0;
            AngleExtent = 360*(Math.PI/180);
            MinScore = 0.5;
            NumMatches = 10;
            MaxOVerlap = 0.5;
            SubPixel = "true";
            NumLevels = 0;
        }
    }
}
