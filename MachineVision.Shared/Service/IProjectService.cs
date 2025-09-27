
using MachineVision.Shared.Models;
using MachineVision.Shared.Service.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Shared.Service
{
    public interface IProjectService
    {
        Task<List<ProjectModel>> GetList(string filterName);
        Task<ProjectModel> GetProjectById(int id);
        Task CreateOrUpdate(ProjectModel input);
        Task Delete(int id);

    }
}
