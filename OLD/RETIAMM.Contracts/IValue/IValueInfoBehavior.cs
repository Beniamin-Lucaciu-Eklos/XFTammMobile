using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace TammMobile.Contracts.IValue
{
    public interface IValueInfoBehavior : ITrackingChanges, IClearable
    {
        IValueInfo Property { get; }
        string Description { get; set; }       
        SolidColorBrush Background { get; set; }
        SolidColorBrush Foreground { get; set; }
        string ErrorMessage { get; set; }
        string ToolTip { get; set; }
        string ErrorSymbol { get; set; }
        SolidColorBrush ErrorBackground { get; set; }
        SolidColorBrush ErrorForeground { get; set; }
        ImageSource ErrorBackgroundImage { get; set; }
        Visibility Visibility { get; set; }
        bool IsEarlyBehavior { get; set; }
        bool ApplyAlways { get; set; }
        void SetValuesFrom(IValueInfoBehavior other);
        void Update();
    }
}
