using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Core.shared
{

    public class MatchResult : BindableBase
    {
        //public MatchResult()
        //{
        //    DisPlay = new IsDisplay();
        //}
        private string message;

        public string Message
        {
            get { return message; }
            set { message = value; RaisePropertyChanged(); }
        }

        public bool IsSuccess => Results.Count > 0;
        public IsDisplay DisPlay;
        private ObservableCollection<TemplateMatchResult> results;
        public ObservableCollection<TemplateMatchResult> Results
        {
            get { return results; }
            set { results = value; RaisePropertyChanged(); }
        }
    }
    public class IsDisplay : BindableBase
    {
        /// <summary>
        /// 是否显示中点
        /// </summary>
        private bool isShowCenter;

        public bool IsShowCenter
        {
            get { return isShowCenter; }
            set
            {
                isShowCenter = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 是否显示文本
        /// </summary>
        private bool isShowDisplayText;

        public bool IsShowDisplayText
        {
            get { return isShowDisplayText; }
            set
            {
                isShowDisplayText = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// 是否显示检测范围
        /// </summary>
        private bool isShowMatchRange;

        public bool IsShowMatchRange
        {
            get { return isShowMatchRange; }
            set
            {
                isShowMatchRange = value;
                RaisePropertyChanged();
            }
        }



    }
}
