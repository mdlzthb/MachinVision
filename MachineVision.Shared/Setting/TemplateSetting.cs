using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace MachineVision.Shared.Setting
{
    public class TemplateSetting : RectangleSetting
    {
		/// <summary>
		/// 参考点模板文件
		/// </summary>
		private string templateFileName;

		public string TemplateFileName
		{
			get { return templateFileName; }
			set { templateFileName = value;
				RaisePropertyChanged();
			}
		}
		/// <summary>
		/// 参考点预览图象
		/// </summary>
		private string preViewFileName;

		public string PreViewFileName
		{
			get { return preViewFileName; }
			set { preViewFileName = value;
				RaisePropertyChanged();
			}
		}
		public HTuple ModelID;
		public void InitParameters()
		{
			if (!string.IsNullOrWhiteSpace(TemplateFileName))
			{
				if (File.Exists(TemplateFileName))
				{
					HOperatorSet.ReadNccModel(PreViewFileName,out ModelID);
				}
			}
		}

	}
}
