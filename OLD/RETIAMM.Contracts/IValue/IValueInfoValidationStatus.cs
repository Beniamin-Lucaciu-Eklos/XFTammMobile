using TammMobile.Contracts.Apm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace TammMobile.Contracts.IValue
{
    public enum ValueInfoValidationResults
    {
        Success,
        Critical,
        Warning,
    }

    public interface IValueInfoValidationStatus : INotifyPropertyChanged
    {
        ValueExceptionBase ValueException { get; set; }
        bool IsValid { get; }
        bool IsExpected { get; set; }
        bool IsValidAndExpected { get; }
        ValueInfoValidationResults ValidationResults { get; }
        IValueInfoBehavior Behavior { get; }
        void SetValuesFromRule(IValueInfoRule rule);
    }
}
