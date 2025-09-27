using MachineVision.Shared.Setting;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Shared.Models
{
    public class ProjectModel
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime UpdateDate { get; set; }
        /// <summary>
        /// 参考点数据
        /// </summary>
        public TemplateSetting ReferSetting {  get; set; }
        public string ReferParameter {  set; get; }
        public void InitParameter()
        {
            if (!string.IsNullOrWhiteSpace(ReferParameter))
            {
                ReferSetting = JsonConvert.DeserializeObject<TemplateSetting>(ReferParameter);
                ReferSetting.InitParameters();
            }
            else
            {
                ReferSetting = new TemplateSetting();
            }
        }


    }
}
