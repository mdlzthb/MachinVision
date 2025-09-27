using HalconDotNet;
using MachineVision.Shared.Models;
using MachineVision.Shared.Setting;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using HalconDotNet;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Diagnostics;

namespace MachineVision.Shared.Controls
{
    public class RefectEditView :Control
    {
        public HSmartWindowControlWPF HSmart { get; set; }
        public HWindow Window { get; set; }
        public TextBlock txtmsg { get; set; }
        #region 依赖属性


        public bool IsModelChanged
        {
            get { return (bool)GetValue(IsModelChangedProperty); }
            set { SetValue(IsModelChangedProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsModelChanged.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsModelChangedProperty =
            DependencyProperty.Register("IsModelChanged", typeof(bool), typeof(RefectEditView), new PropertyMetadata(IsModelChangedCallBack));

        private static void IsModelChangedCallBack(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ModelChange(d, e);
        }

        public ObservableCollection<HDrawingObjectInfo> DrawingInfos
        {
            get { return (ObservableCollection<HDrawingObjectInfo>)GetValue(DrawingInfosProperty); }
            set { SetValue(DrawingInfosProperty, value); }
        }

        // Using a DependencyProperty as the backing store for DrawingInfos.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty DrawingInfosProperty =
            DependencyProperty.Register("DrawingInfos", typeof(ObservableCollection<HDrawingObjectInfo>), typeof(RefectEditView), new PropertyMetadata(new ObservableCollection<HDrawingObjectInfo>() ));


        public ProjectModel Model
        {
            get { return (ProjectModel)GetValue(ModelProperty); }
            set { SetValue(ModelProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Model.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ModelProperty =
            DependencyProperty.Register("Model", typeof(ProjectModel), typeof(RefectEditView), new PropertyMetadata(ModelChange));

        private static void ModelChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if(d is RefectEditView Rev)
            {   
                var refer = Rev.Model.ReferSetting;
                if (Rev.Image == null || Rev.Model == null) return;
                HTuple[] htuples = new HTuple[4];
                htuples[0] = refer.Y1;
                htuples[1] = refer.X1;
                htuples[2] = refer.Y2;
                htuples[3] = refer.X2;
                Rev.RefreshObjectParameters(htuples);
            }
        }

        public HWindow HWindow
        {
            get { return (HWindow)GetValue(HWindowProperty); }
            set { SetValue(HWindowProperty, value); }
        }

        // Using a DependencyProperty as the backing store for HWindow.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty HWindowProperty =
            DependencyProperty.Register("HWindow", typeof(HWindow), typeof(RefectEditView), new PropertyMetadata(null));

        public HObject Image
        {
            get { return (HObject)GetValue(ImageProperty); }
            set { SetValue(ImageProperty, value); }
        }
        public static readonly DependencyProperty ImageProperty =
            DependencyProperty.Register("Image", typeof(HObject), typeof(RefectEditView), new PropertyMetadata(ImageChanged));

        /// <summary>
        /// 定义依赖属性绑定绘制矩形的坐标
        /// </summary>
        public ObservableCollection<DrawingInfo> RecList
        {
            get { return (ObservableCollection<DrawingInfo>)GetValue(RecListProperty); }
            set { SetValue(RecListProperty, value); }
        }
        public static readonly DependencyProperty RecListProperty =
            DependencyProperty.Register("RecList", typeof(ObservableCollection<DrawingInfo>), typeof(RefectEditView), new PropertyMetadata(new ObservableCollection<DrawingInfo>()));
        /// <summary>
        /// <summary>
        /// Image属性改变后触发显示图像
        /// </summary>
        /// <param name="d"></param>
        /// <param name="e"></param>
        private static void ImageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is RefectEditView view && e.NewValue != null)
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
#endregion
        public MenuItem Menu_Refect;
        private async Task<HTuple[]> Draw()
        {
            var htuples = new HTuple[4];
            ///绘制的时候不允许缩放
            HSmart.HZoomContent = HSmartWindowControlWPF.ZoomContent.Off;
            HObject Hobject;
            HOperatorSet.GenEmptyObj(out Hobject);
            HOperatorSet.SetColor(Window, "green");
            if (RecList == null)
            {
                RecList = new ObservableCollection<DrawingInfo>();
            }
            
            await Task.Run(() =>
            {
                HOperatorSet.DrawRectangle1(Window, out htuples[0], out htuples[1], out htuples[2], out htuples[3]);
                HOperatorSet.GenRectangle1(out Hobject, htuples[0], htuples[1], htuples[2], htuples[3]);
            });
                        
            
            //绘制完成运行缩放a
            HSmart.HZoomContent = HSmartWindowControlWPF.ZoomContent.WheelForwardZoomsIn;
            HTuple area = new HTuple();
            HOperatorSet.AreaCenter(Hobject, out area, out _, out _);
            if(area > (double)1)
            {
                RecList.Add(new DrawingInfo
                {
                    Type = ShapeType.Rectangle1,
                    Tuples = htuples,
                    HObject = Hobject,
                });
                RefreshObjectParameters(htuples);
            }
            return htuples;
        }
        public void RefreshObjectParameters(params HTuple[] tuples)
        {///参看点信息
            var setting = Model.ReferSetting;
            if (setting == null) return;
            ///绘制参考对象
            var drawingobject =  HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE1, new HTuple[]
            {tuples[0],tuples[1],tuples[2],tuples[3]
            });
            if(drawingobject != null)
            {
                drawingobject.SetDrawingObjectParams("color","green");
                ///缓存参考对象
                DrawingInfos.Add(new HDrawingObjectInfo
                {
                    Color = "green",
                    DrawingObject = drawingobject,
                    HTuples = tuples
                });
                //将参考对象附加到window上
                Window.AttachDrawingObjectToWindow(drawingobject);
            }
        }
        public override void OnApplyTemplate()
        {
            if (GetTemplateChild("Part_Window") is HSmartWindowControlWPF hsmart)
            {
                this.HSmart = hsmart;
                HSmart.Loaded += HSmart_Loaded;
            }
            Menu_Refect =(MenuItem)GetTemplateChild("Part_Rec");
            Menu_Refect.Click += async (s, e) =>
            {
                var htuples = await Draw();
                if (Model != null)
                {
                    var setting = Model.ReferSetting;
                    setting.Y1 = htuples[0];
                    setting.X1 = htuples[1];
                    setting.Y2 = htuples[2];
                    setting.X2 = htuples[3];
                }
                
            };
            base.OnApplyTemplate();
        }
        private void HSmart_Loaded(object sender, RoutedEventArgs e)
        {
            Window = HSmart.HalconWindow;
            HWindow = Window;
        }
    }
}
