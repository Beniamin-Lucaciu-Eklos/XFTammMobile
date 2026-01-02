//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Windows;
//using TammMobile.Core;

//namespace TammMobile.Contracts.IValue
//{
//    public interface IValueInfoBehavior : ITrackingChanges, IClearable
//    {
//        IValueInfo Property { get; }
//        string Description { get; set; }
//        Color Background { get; set; }
//        Color Foreground { get; set; }
//        string ErrorMessage { get; set; }
//        string ToolTip { get; set; }
//        string ErrorSymbol { get; set; }
//        Color ErrorBackground { get; set; }
//        Color ErrorForeground { get; set; }
//        string ErrorBackgroundImage { get; set; }
//        bool Visibility { get; set; }
//        bool IsEarlyBehavior { get; set; }
//        bool ApplyAlways { get; set; }
//        void SetValuesFrom(IValueInfoBehavior other);
//        void Update();
//    }
//}
