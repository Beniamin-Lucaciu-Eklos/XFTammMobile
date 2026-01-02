using System;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public class TrnValidationView : Grid
    {
        protected TrnBusy MaskedChanges { get; } = new TrnBusy();

        public IDisposable MaskChanges() => MaskedChanges.Hold();

        public static readonly BindableProperty HeaderProperty = BindableProperty.Create(nameof(Header), typeof(string), typeof(TrnValidationView), default(string));

        public static readonly BindableProperty ValidationPathProperty = BindableProperty.Create(nameof(ValidationPath), typeof(string), typeof(TrnValidationView), default(string));

        public static readonly BindableProperty IsEditableProperty = BindableProperty.Create(nameof(IsEditable), typeof(bool), typeof(TrnValidationView), true);

        public string Header
        {
            get { return (string)GetValue(HeaderProperty); }
            set { SetValue(HeaderProperty, value); }
        }

        public string ValidationPath
        {
            get { return (string)GetValue(ValidationPathProperty); }
            set { SetValue(ValidationPathProperty, value); }
        }

        public bool IsEditable
        {
            get { return (bool)GetValue(IsEditableProperty); }
            set { SetValue(IsEditableProperty, value); }
        }
    }
}
