using HalconDotNet;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Refect.UI
{
    public class ImageFile : BindableBase
    {
		private string fileName;

		public string FileName
		{
			get { return fileName; }
			set { fileName = value;RaisePropertyChanged(); }
		}
		private string filePath;

		public string FilePath
		{
			get { return filePath; }
			set { filePath = value;
				RaisePropertyChanged();
			}
		}
		public HImage GetImage()
		{
			var image = new HImage();
			image.ReadImage(FilePath);
			return image;
		}


	}
}
