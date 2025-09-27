using MachineVision.Refect.UI;
using MachineVision.Refect.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MachineVision.Refect.Views
{
    /// <summary>
    /// EditProjectView.xaml 的交互逻辑
    /// </summary>
    public partial class EditProjectView : System.Windows.Controls.UserControl
    {
        public EditProjectView()
        {
            InitializeComponent();
        }

        private void List_box_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(this.DataContext is EditProjectViewModel vm)
            {
                if(List_box.SelectedItem is ImageFile file)
                {
                    if (File.Exists(file.FilePath))
                    {
                        vm.Image = file.GetImage();
                    }
                }
            }
        }
    }
}
