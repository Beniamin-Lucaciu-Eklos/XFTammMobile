using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Read
{
    public partial class GasMeasuresCard : TrnCard
    {
        public GasMeasuresCard()
            : this(null)
        {
        }

        public GasMeasuresCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsQMSupported(model))
            {
                var uiEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "PortataMisurataMC".GetClientResource()
                };
                uiEntry.SetBindingsFor("QM");
                content.Children.Add(uiEntry);
            }

            if (UIDeviceRules.IsQMHSupported(model))
            {
                var uiEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "PortataMediaMisurataMC".GetClientResource()
                };
                uiEntry.SetBindingsFor("AverageHourNotConvertedFlow");
                content.Children.Add(uiEntry);
            }

            if (UIDeviceRules.IsQBSupported(model))
            {
                var uiEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "PortataConvertitaMC".GetClientResource()
                };
                uiEntry.SetBindingsFor("QB");
                content.Children.Add(uiEntry);
            }

            if (UIDeviceRules.IsQBHSupported(model))
            {
                var uiEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "PortataMediaConvertitaMC".GetClientResource()
                };
                uiEntry.SetBindingsFor("AverageHourConvertedFlow");
                content.Children.Add(uiEntry);
            }

            if (UIDeviceRules.IsPSupported(model))
            {
                var uiEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "PressureBar".GetClientResource()
                };
                uiEntry.SetBindingsFor("CurrentPressure");
                content.Children.Add(uiEntry);
            }

            if (UIDeviceRules.IsPPsiSupported(model))
            {
                var uiEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "PressurePsi".GetClientResource()
                };
                uiEntry.SetBindingsFor("CurrentPressure");
                content.Children.Add(uiEntry);
            }

            if (UIDeviceRules.IsPHSupported(model))
            {
                var uiEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "PressioneMediaBar".GetClientResource()
                };
                uiEntry.SetBindingsFor("AverageHourPressure");
                content.Children.Add(uiEntry);
            }

            if (UIDeviceRules.IsTSupported(model))
            {
                var uiEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "Temperatura".GetClientResource()
                };
                uiEntry.SetBindingsFor("CurrentTemp");
                content.Children.Add(uiEntry);
            }

            if (UIDeviceRules.IsTCelsiusSupported(model))
            {
                var uiEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "TemperaturaInCelsius".GetClientResource()
                };
                uiEntry.SetBindingsFor("CurrentTemp");
                content.Children.Add(uiEntry);
            }

            if (UIDeviceRules.IsTHSupported(model))
            {
                var uiEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "TemperaturaMedia".GetClientResource()
                };
                uiEntry.SetBindingsFor("AverageHourTemp");
                content.Children.Add(uiEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsQBHSupported(model)
                || UIDeviceRules.IsQMHSupported(model)
                || UIDeviceRules.IsPHSupported(model)
                || UIDeviceRules.IsTHSupported(model)
                || UIDeviceRules.IsQBSupported(model)
                || UIDeviceRules.IsQMSupported(model)
                || UIDeviceRules.IsPSupported(model)
                || UIDeviceRules.IsPPsiSupported(model)
                || UIDeviceRules.IsTSupported(model)
                || UIDeviceRules.IsTCelsiusSupported(model);
        }
    }
}
