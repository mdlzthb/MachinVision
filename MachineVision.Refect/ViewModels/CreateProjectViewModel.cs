using MachineVision.Core;
using MachineVision.Shared.Models;
using MachineVision.Shared.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Refect.ViewModels
{
    public class CreateProjectViewModel : DialogViewModel
    {
		public CreateProjectViewModel(IProjectService service)
		{
			Service = service;
		}
		public IProjectService Service { get; set; }
		private string name;

		public string Name
		{
			get { return name; }
			set { name = value;
				RaisePropertyChanged();
			}
			
		}
        public override async void Save()
        {
			await Service.CreateOrUpdate(new ProjectModel { Name = Name });
            base.Save();
        }

    }
}
