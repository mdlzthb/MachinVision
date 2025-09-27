using AutoMapper;
using MachineVision.Shared.Models;
using MachineVision.Shared.Service.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Refect
{
    public class DefectProfile : Profile
    {
        public DefectProfile() 
        {
            CreateMap<Project, ProjectModel>().ReverseMap();
        }
    }
}
