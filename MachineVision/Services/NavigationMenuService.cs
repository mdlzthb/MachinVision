using MachineVision.Models;
using System.Collections.ObjectModel;

namespace MachineVision.Services
{
    public class NavigationMenuService : INavigationMenuService
    {
        public NavigationMenuService()
        {
            items = new ObservableCollection<NavigationItem>();
        }
        private ObservableCollection<NavigationItem> items;

        public ObservableCollection<NavigationItem> Items
        {
            get { return items; }
            set { items = value; }
        }

        public void InitMenu()
        {
            Items.Clear();
            Items.Add(new NavigationItem("", "首页", "DashBoardView"));
            Items.Add(           
                new NavigationItem("", "全部", "", new ObservableCollection<NavigationItem>()
            {
                 new NavigationItem("","模板匹配","",new ObservableCollection<NavigationItem>()
                 {
                      new NavigationItem("ShapeOutline","形状匹配","ShapeView"),
                      new NavigationItem("Clouds", "相似性匹配","NccView"),
                      new NavigationItem("ShapeOvalPlus","形变匹配","LocalDeformableView"),
                 }),
                 new NavigationItem("", "比较测量","",new ObservableCollection<NavigationItem>()
                 {

                      new NavigationItem("Circle","卡尺找圆","CircleMeasureView"),

                 }),
                 new NavigationItem("","字符识别","",new ObservableCollection<NavigationItem>()
                 {
                      new NavigationItem("Barcode", "一维码识别","BarCodeView"),
                      new NavigationItem("Qrcode","二维码识别","QrCodeView"),
                 }),
                  new NavigationItem("","字符识别","",new ObservableCollection<NavigationItem>()
                 {
                      new NavigationItem( "Crop","差分模型","DefectView"),
                 }),
            }));

            Items.Add(new NavigationItem("", "学习文档", ""));
            Items.Add(new NavigationItem("", "系统主题", "SettingView"));
            

        }
    }
}
