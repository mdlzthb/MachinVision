using MaterialDesignColors;
using MaterialDesignColors.ColorManipulation;
using MaterialDesignThemes.Wpf;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
namespace MachineVision.ViewModels
{
    public class SettingViewModel
    {
        public SettingViewModel()
        {
            ChangeHueCommand = new DelegateCommand<object>(ChangeHue);
        }
        
        public IEnumerable<ISwatch> Swatches { get; } = SwatchHelper.Swatches;
        private readonly PaletteHelper paletteHelper = new();
        public DelegateCommand<object> ChangeHueCommand { get; }
        private void ChangeHue(object? obj)
        {

            ITheme theme = paletteHelper.GetTheme();
            var color = (Color)obj;
            theme.PrimaryLight = new ColorPair(color.Lighten());
            theme.PrimaryMid = new ColorPair(color);
            theme.PrimaryDark = new ColorPair(color.Darken());
            paletteHelper.SetTheme(theme);

        }


    }
}
