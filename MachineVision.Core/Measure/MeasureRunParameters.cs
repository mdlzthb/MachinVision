using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Core.Measure
{
    public class MeasureRunParameters : BindableBase
    {
        private double row, column, radius, measureLenght1, measureLenght2;
        private int measureSigma, measureThreshold;
        public double Row
        {
            get { return row; }
            set { row = value; RaisePropertyChanged(); }
        }
        public double Column
        {
            get { return column; }
            set { column = value; RaisePropertyChanged(); }
        }
        public double Radius
        {
            get { return radius; }
            set { radius = value; RaisePropertyChanged(); }
        }
        public double MeasureLenght1
        {
            get { return measureLenght1; }
            set { measureLenght1 = value; RaisePropertyChanged(); }}
        public double MeasureLenght2
        {
            get { return measureLenght2; }
            set { measureLenght2 = value;RaisePropertyChanged(); }

        }
        public int MeasureSigma { get { return measureSigma; }
            set { measureSigma = value; RaisePropertyChanged(); }}
        public int MeasureThreshold
        {
            get { return measureThreshold; }
            set { measureThreshold = value; RaisePropertyChanged(); }
        }
        public void RunParameters()
        {
            MeasureSigma = 1;
            MeasureThreshold = 30;
            MeasureLenght1 = 40;
            MeasureLenght2 = 5;
        }
    }
}
