using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Shared.Setting
{
    public class RectangleSetting :BindableBase
    {
		private double x1;

		public double X1
		{
			get { return x1; }
			set { x1 = value;
				RaisePropertyChanged();
			}
		}
        private double x2;

        public double X2
        {
            get { return x2; }
            set
            {
                x2 = value;
                RaisePropertyChanged();
            }
        }
        private double y2;

        public double Y2
        {
            get { return y2; }
            set
            {
                y2 = value;
                RaisePropertyChanged();
            }
        }
        private double y1;

        public double Y1
        {
            get { return y1; }
            set
            {
                y1 = value;
                RaisePropertyChanged();
            }
        }
        private double width;

        public double Width
        {
            get { return width; }
            set { width = value;
                RaisePropertyChanged();
            }
        }
        private double height;

        public double Height
        {
            get { return height; }
            set { height = value;
                RaisePropertyChanged();
            }
        }
        private double row;

        public double Row
        {
            get { return row; }
            set { row = value;
                RaisePropertyChanged();
            }
        }
        private double column;

        public double Column
        {
            get { return column; }
            set { column = value;
                RaisePropertyChanged();
            }
        }




    }
}
