using MachineVision.Core;
using MachineVision.Shared.Models;
using MachineVision.Shared.Service;
using Prism.Commands;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Refect.ViewModels
{
    public class DefectViewModel:NavigationViewModel
    {
        public IDialogService DialogService { get; set; }
        public IProjectService Service { get; set; }
        public IRegionManager Manager { get; set; }
        public DefectViewModel(IProjectService service,IDialogService dialogService,IRegionManager manager)
        {
            FilterName = string.Empty;
            DialogService  = dialogService;
            Manager = manager;
            Service = service;
            Models = new ObservableCollection<ProjectModel>();
            CreateCommand = new DelegateCommand(Create);
            SearchCommand = new DelegateCommand(Search);
            DeleteCommand = new DelegateCommand<ProjectModel>(Delete);
            EditCommand = new DelegateCommand<ProjectModel>(Edit);

        }

        
        #region Command_Method
         private void Edit(ProjectModel project)
          {
            project.InitParameter();
            NavigationParameters parameters = new NavigationParameters();
            parameters.Add("Value",project);
            Manager.Regions["MainRegion"].RequestNavigate("EditProjectView",parameters);
          }

        private async void Delete(ProjectModel model)
        {
           await Service.Delete(model.Id);
        }

        private async void Search()
        {
            await GetList();
        }

        private void Create()
        {
            DialogService.ShowDialog("CreateProjectView");
        }
        #endregion
        #region Binding_Property

        
        private ObservableCollection<ProjectModel> models;

        public ObservableCollection<ProjectModel> Models
        {
            get { return models; }
            set { models = value;RaisePropertyChanged(); }
        }
        private string filterName;

        public string FilterName
        {
            get { return filterName; }
            set { filterName = value;
                RaisePropertyChanged();
            }
        }

        #endregion
        #region Command
        public DelegateCommand<ProjectModel> EditCommand { get; set; }
        public DelegateCommand CreateCommand { get; set; }
        public DelegateCommand SearchCommand { get; set; }
        public DelegateCommand<ProjectModel> DeleteCommand { get; set; }
        #endregion
        public override async void OnNavigatedTo(NavigationContext navigationContext)
        {
            await GetList();
            base.OnNavigatedTo(navigationContext);
        }
        private async Task GetList()
        {
           var list =  await Service.GetList(FilterName);
            Models.Clear();
            foreach(var item in list)
            {
                Models.Add(item);
            }
        }
    }
}
