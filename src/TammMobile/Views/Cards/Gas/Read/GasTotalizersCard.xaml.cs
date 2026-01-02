using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Read
{
    public partial class GasTotalizersCard : TrnCard
    {
        public GasTotalizersCard()
            : this(null)
        {
        }

        public GasTotalizersCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //VBRead
            if (UIDeviceRules.IsVBSupported(model))
            {
                var vbRead = new TrnEntry
                {
                    IsReadOnly = true,
                    //"{Binding VB, Converter={StaticResource cnv_ValueDescriptionWithUnitMeasure}, ConverterParameter={StaticResource CurrentVbWithUnitMeasureMask}}"
                };
                vbRead.SetBindingsFor("VB");
                vbRead.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(vbRead);
            }

            //VERead
            if (UIDeviceRules.IsVESupported(model))
            {
                var veRead = new TrnEntry
                {
                    IsReadOnly = true,
                    //"{Binding VE, Converter={StaticResource cnv_ValueDescriptionWithUnitMeasure}, ConverterParameter={StaticResource CurrentVeWithUnitMeasureMask}}"
                };
                veRead.SetBindingsFor("VE");
                veRead.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(veRead);
            }

            //VMRead
            if (UIDeviceRules.IsVMSupported(model))
            {
                var vmRead = new TrnEntry
                {
                    IsReadOnly = true,
                };
                vmRead.SetBindingsFor("VM");
                vmRead.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(vmRead);
            }

            //VMERead
            if (UIDeviceRules.IsVMESupported(model))
            {
                var vmeRead = new TrnEntry
                {
                    IsReadOnly = true,
                };
                vmeRead.SetBindingsFor("VME");
                vmeRead.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(vmeRead);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsVBSupported(model)
                || UIDeviceRules.IsVESupported(model)
                || UIDeviceRules.IsVMSupported(model) 
                || UIDeviceRules.IsVMESupported(model);
        }
    }
}