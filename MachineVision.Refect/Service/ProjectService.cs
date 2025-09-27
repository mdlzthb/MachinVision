using AutoMapper;
using MachineVision.Shared.Extension;
using MachineVision.Shared.Models;
using MachineVision.Shared.Service;
using MachineVision.Shared.Service.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Refect.Service
{
    public class ProjectService : BaseService, IProjectService
    {
        public IAppMapper AppMapper { get; set; }
        public ProjectService(IAppMapper Mapper)
        {
            AppMapper = Mapper;
        }
        public async Task CreateOrUpdate(ProjectModel input)
        {
            var result = AppMapper.Map<Project>(input);
            if (result.Id > 0)
            {
              var count=  Sqlite.Select<Project>().FirstAsync(t=>t.Id== result.Id);
                if (count != null)
                {
                    result.UpdateTime = DateTime.Now;
                    result.CreateTime = DateTime.Now;
                    Sqlite.Update<Project>()
                        .SetDto(result)
                        .Where(t=>t.Id==count.Id).ExecuteAffrows();
                }
            }
            else
            {
                var count=await Sqlite.Select<Project>().FirstAsync(t=>t.Name.Equals(result.Name)||t.Id==result.Id);
                if (!count)
                {
                    result.UpdateTime = DateTime.Now;
                    result.CreateTime = DateTime.Now;
                   await Sqlite.Insert(result).ExecuteAffrowsAsync();
                      
                 }
            }
  
        }

        public  async Task Delete(int id)
        {
            if (id != null)
            {
               await Sqlite.Delete<Project>().Where(t=>t.Id==id).ExecuteAffrowsAsync();
            }
        }

        public  async Task<List<ProjectModel>> GetList(string filterName)
        {
            var results =await Sqlite.Select<Project>()
                .Where(t=>t.Name.Contains(filterName))
                .ToListAsync();
            return AppMapper.Map<List<ProjectModel>>(results);
        }

        public async Task<ProjectModel> GetProjectById(int id)
        {
               var result =await Sqlite.Select<Project>().Where(t=>t.Id==id).FirstAsync();
               return AppMapper.Map<ProjectModel>(result);
        }
    }
}
