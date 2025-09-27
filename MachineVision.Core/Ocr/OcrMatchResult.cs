using MachineVision.Core.shared;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Core.Ocr
{
    public class OcrMatchResult :BindableBase
    {
        public OcrMatchResult()
        {
            DisPlay = new IsDisplay();
        } 
        private string message;

        public string Message
        {
            get { return message; }
            set { message = value; RaisePropertyChanged(); }
        }

        public bool IsSuccess => Results.Count > 0;
        public IsDisplay DisPlay;
        public ObservableCollection<TemplateMatchResult> Results { get; set; }
    
}
}
