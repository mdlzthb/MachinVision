using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;

namespace MachineVision.Core
{
    public class DialogViewModel : BindableBase, IDialogAware
    {
        public DialogViewModel()
        {
            SaveCommand = new DelegateCommand(Save);
            CancelCommand = new DelegateCommand(Cancel);
        }

        public void Cancel()
        {
            RequestClose.Invoke(new DialogResult(ButtonResult.Cancel));
        }

        public virtual void Save()
        {
            RequestClose.Invoke(new DialogResult(ButtonResult.OK));
        }

        public string Title { get; set; }
        public DelegateCommand SaveCommand { get; set; }
        public DelegateCommand CancelCommand { get; set; }

        public event Action<IDialogResult> RequestClose;
        /// <summary>
        /// 是否能关闭对话框
        /// </summary>
        /// <returns></returns>
        public virtual bool CanCloseDialog()
        {
            return true;
        }
        /// <summary>
        /// 关闭对话框执行
        /// </summary>
        public virtual void OnDialogClosed()
        {

        }
        /// <summary>
        /// 打开对话框执行
        /// </summary>
        /// <param name="parameters"></param>
        public virtual void OnDialogOpened(IDialogParameters parameters)
        {

        }
        
    }
}
