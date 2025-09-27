using HalconDotNet;
using MachineVision.Core.shared;
using MachineVision.Core.TemplateMatch;
using MachineVision.Shared.Extension;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace MachineVision.Shared.Controls
{
    public class ImageEditView : Control
    {


        public HSmartWindowControlWPF HSmart { get; set; }
        public HWindow Window { get; set; }
       public TextBlock txtmsg {  get; set; }

        #region 依赖属性


        /// <summary>
        /// 掩膜附加属性
        /// </summary>
        public HObject MaskHobject
        {
            get { return (HObject)GetValue(MaskHobjectProperty); }
            set { SetValue(MaskHobjectProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MaskHobject.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MaskHobjectProperty =
            DependencyProperty.Register("MaskHobject", typeof(HObject), typeof(ImageEditView), new PropertyMetadata(null));

        public HWindow HWindow
        {
            get { return (HWindow)GetValue(HWindowProperty); }
            set { SetValue(HWindowProperty, value); }
        }

        // Using a DependencyProperty as the backing store for HWindow.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty HWindowProperty =
            DependencyProperty.Register("HWindow", typeof(HWindow), typeof(ImageEditView), new PropertyMetadata(null));
        /// <summary>
        /// 定义依赖属性绑定绘制矩形的坐标
        /// </summary>
        public ObservableCollection<DrawingInfo> RecList
        {
            get { return (ObservableCollection<DrawingInfo>)GetValue(RecListProperty); }
            set { SetValue(RecListProperty, value); }
        }      
        public static readonly DependencyProperty RecListProperty =
            DependencyProperty.Register("RecList", typeof(ObservableCollection<DrawingInfo>), typeof(ImageEditView), new PropertyMetadata(new ObservableCollection<DrawingInfo>()));
        /// <summary>
        /// 定义依赖属性用于绑定图片
        /// </summary>
        public HObject Image
        {
            get { return (HObject)GetValue(ImageProperty); }
            set { SetValue(ImageProperty, value); }
        }
        public static readonly DependencyProperty ImageProperty =
            DependencyProperty.Register("Image", typeof(HObject), typeof(ImageEditView), new PropertyMetadata(ImageChanged));
        #endregion
        /// <summary>
        /// Image属性改变后触发显示图像
        /// </summary>
        /// <param name="d"></param>
        /// <param name="e"></param>
        private static void ImageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ImageEditView view && e.NewValue != null)
            {
                view.ShowImage((HObject)e.NewValue);
            }
        }
        /// <summary>
        /// 显示图片
        /// </summary>
        /// <param name="image"></param>
        private void ShowImage(HObject image)
        {
            Window.DispObj(image);
            Window.SetPart(0, 0, -2, -2);
        }

        public override void OnApplyTemplate()
        {
            txtmsg = (TextBlock)GetTemplateChild("Part_Text");
            Debug.WriteLine("OnApplyTemplate 被调用");
            if (GetTemplateChild("Part_Window") is HSmartWindowControlWPF hsmart)
            {
                this.HSmart = hsmart;
                HSmart.Loaded += HSmart_Loaded;
                Debug.WriteLine($"Halcon 控件可见性: {HSmart.Visibility}");
                Debug.WriteLine($"Halcon 控件实际高度: {HSmart.ActualHeight}");
                Debug.WriteLine($"Halcon 控件实际宽度: {HSmart.ActualWidth}");
            }
            ///绘制矩形命令添加
            if (GetTemplateChild("Part_Rec") is MenuItem Btn)
                Btn.Click += Draw_Rectangle;
            ///绘制圆形命令添加
            if(GetTemplateChild("Part_Circle")is MenuItem Circle_Btn)
                Circle_Btn.Click += Draw_Circle;
            ///绘制椭圆命令添加
            if(GetTemplateChild("Part_Ellipse")is MenuItem Ellipse_Btn)
                Ellipse_Btn.Click += Draw_Ellipse;
            if(GetTemplateChild("Part_Region")is MenuItem Region_Btn)
                Region_Btn.Click += Draw_Region;
            ///清空命令
            if(GetTemplateChild("Part_Clear")is MenuItem Clear_Btn)
                Clear_Btn.Click += Clear;
            if(GetTemplateChild("Part_Mask")is MenuItem Mask_Btn)
                Mask_Btn.Click += Draw_Region;
            base.OnApplyTemplate();
        }

        private void Draw_Region(object sender, RoutedEventArgs e)
        {
            Draw(ShapeType.Region);
        }

        private void Clear(object sender, RoutedEventArgs e)
        {
            if (RecList != null)
            {
                RecList.Clear();
            }
            Window.ClearWindow();
            ShowImage(Image);
        }

        /// <summary>
        /// 绘制椭圆逻辑
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <exception cref="NotImplementedException"></exception>
        private async void Draw_Ellipse(object sender, RoutedEventArgs e)
        {
            Draw(ShapeType.Ellipse,new HTuple[5]);
        }

        /// <summary>
        /// 绘制圆形逻辑
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void Draw_Circle(object sender, RoutedEventArgs e)
        {
            Draw(ShapeType.Circle, new HTuple[3]);
        }

        /// <summary>
        /// 绘制矩形逻辑
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void Draw_Rectangle(object sender, RoutedEventArgs e)
        {
           Draw(ShapeType.Rectangle1,new HTuple[4]);
        }
        /// <summary>
        /// 绘制图像封装
        /// </summary>
        /// <param name="Type"></param>
        /// <param name="Tuple"></param>
        private async void Draw(ShapeType Type,params HTuple[] Tuple)
        {
            ///绘制的时候不允许缩放
            HSmart.HZoomContent = HSmartWindowControlWPF.ZoomContent.Off;
            HObject Hobject;
            HOperatorSet.GenEmptyObj(out Hobject);
            HOperatorSet.SetColor(Window, "red");
            if (RecList == null)
            {
                RecList = new ObservableCollection<DrawingInfo>();
            }
            txtmsg.Text = "长按左键绘制，右键结束。";
            switch (Type)
            {
                case ShapeType.Rectangle1:
                    {
                       await Task.Run(() =>
                        {
                            HOperatorSet.DrawRectangle1(Window,out Tuple[0],out Tuple[1],out Tuple[2],out Tuple[3]);
                            HOperatorSet.GenRectangle1(out Hobject, Tuple[0], Tuple[1], Tuple[2],  Tuple[3]);
                        });
                        break;
                    }
                case ShapeType.Circle:
                    {
                        await Task.Run(() =>
                        {
                            HOperatorSet.DrawCircle(Window, out Tuple[0], out Tuple[1], out Tuple[2]);
                            HOperatorSet.GenCircle(out Hobject, Tuple[0], Tuple[1], Tuple[2]);
                        });
                        break;
                    }
                case ShapeType.Ellipse:
                    {
                        await Task.Run(() => 
                        {
                          HOperatorSet.DrawEllipse(Window, out Tuple[0], out Tuple[1], out Tuple[2], out Tuple[3],out Tuple[4]);
                          HOperatorSet.GenEllipse(out Hobject,  Tuple[0],Tuple[1], Tuple[2], Tuple[3],  Tuple[4]);
                        });
                       
                        break;
                    }
                case ShapeType.Region:
                    {
                        await Task.Run(() =>
                        {
                            HOperatorSet.DrawRegion(out Hobject, Window);
                          
                        });
                        break;
                    }
            }
            txtmsg.Text = string.Empty;
            //绘制完成运行缩放a
            HSmart.HZoomContent = HSmartWindowControlWPF.ZoomContent.WheelForwardZoomsIn;
            HTuple area = new HTuple();
            HOperatorSet.AreaCenter(Hobject, out area, out _, out _);
            if (Type == ShapeType.Region)
                MaskHobject = Hobject;
           else if(area>(double)1) 
            {
                RecList.Add(new DrawingInfo
                {
                    Type = Type,
                    Tuples = Tuple,
                    HObject = Hobject,
                });
                HOperatorSet.GenContourRegionXld(Hobject,out Hobject,"border");
                HOperatorSet.DispObj(Hobject, Window);
            }

        }
        /// <summary>
        /// 初始化Halcon窗口
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void HSmart_Loaded(object sender, RoutedEventArgs e)
        {
            Window = HSmart.HalconWindow;
            HWindow = Window;
        }
    }
}
