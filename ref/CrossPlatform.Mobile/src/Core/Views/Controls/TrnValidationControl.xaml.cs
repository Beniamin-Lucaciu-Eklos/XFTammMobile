using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Effects;
using Terranova.CrossPlatform.Mobile.Core.Events;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnValidationControl : Button
    {
        private static readonly DefaultResultsConverter DefaultResultsConverterInst = new DefaultResultsConverter();

        public TrnValidationControl()
        {
            InitializeComponent();

            if (Device.RuntimePlatform == Device.UWP)
            {
                Effects.Add(Effect.Resolve(TooltipEffect.EffectId));
            }
        }

        private void OnPropertyPathPropertyChanged(string newPropertyPath)
        {
            try
            {
                if (newPropertyPath.IsNullOrEmpty())
                    return;

                var b = new Binding($"Results[{newPropertyPath}]", mode: BindingMode.OneWay);
                SetBinding(ResultsProperty, b);
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }

        private static object CoerceResultsValue(BindableObject bindable, object value)
        {
            try
            {
                return DefaultResultsConverterInst.Convert(value, null, null, null);
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }

        public static BindableProperty PropertyProperty = BindableProperty.Create(
            nameof(Property),
            typeof(string),
            typeof(TrnValidationControl),
            propertyChanged: (b, o, n) => ((TrnValidationControl)b).OnPropertyPathPropertyChanged((string)n));

        public static BindableProperty ResultsProperty = BindableProperty.Create(
            nameof(Results),
            typeof(object),
            typeof(TrnValidationControl),
            coerceValue: CoerceResultsValue);

        public static BindableProperty ResultsConverterProperty = BindableProperty.Create(
            nameof(ResultsConverter),
            typeof(IValueConverter),
            typeof(TrnValidationControl),
            defaultValue: DefaultResultsConverterInst);

        public string Property
        {
            get => (string)GetValue(PropertyProperty);
            set => SetValue(PropertyProperty, value);
        }

        public object Results
        {
            get => GetValue(ResultsProperty);
            set => SetValue(ResultsProperty, value);
        }

        public IValueConverter ResultsConverter
        {
            get => (IValueConverter)GetValue(ResultsConverterProperty);
            set => SetValue(ResultsConverterProperty, value);
        }

        private class DefaultResultsConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                if (value is null)
                    return null;

                var results = (IList<TrnValidationResult>)value;
                var newResults = results.Where(r => r.Status != TrnValidationStatus.None
                                                 && r.Status != TrnValidationStatus.Ok).ToList();

                return newResults;
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }

        public TrnValidationResult Error
        {
            get => ((IList<TrnValidationResult>)Results)?.Where(err => err.Status != TrnValidationStatus.None).FirstOrDefault();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (Error is null)
                    return;

                TrnToastEvent.ResolveAndPublish(Error.Message);
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }
    }
}