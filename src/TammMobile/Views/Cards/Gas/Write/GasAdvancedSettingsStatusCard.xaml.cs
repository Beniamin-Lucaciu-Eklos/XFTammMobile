using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using TammMobile.Views.Cards.Gas.Read;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasAdvancedSettingsStatusCard : TrnCard
    {
        public GasAdvancedSettingsStatusCard()
            : this(null)
        {
        }

        public GasAdvancedSettingsStatusCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //DeviceStatusWriteUserControl
            if (UIDeviceRules.IsDeviceStatusSupported(model))
            {
                var deviceStatusWrite = new TrnValidatedPicker
                {
                    Header = "DeviceStatus".GetClientResource(),
                    ValidationPath = "SelectedDeviceStatus"
                };
                deviceStatusWrite.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "DeviceStatusEntries");
                deviceStatusWrite.SetBinding(TrnValidatedPicker.SelectedItemProperty, "SelectedDeviceStatus");
                

                if (UIDeviceRules.IsSigilloHWEcorSupported(model))
                {
                    var buttonInfoSigilloHWEcor = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWEcor.SetBinding(Button.CommandProperty, "ShowSigilloHWEcorViewCommand");
                    AppendWithButtonInfoAtRight(deviceStatusWrite, buttonInfoSigilloHWEcor);
                }

                content.Children.Add(deviceStatusWrite);
            }

            //PM1OrfanoWriteUserControl
            if (UIDeviceRules.IsPM1OrfanoSupported(model))
            {
                var pm1OrfanoWrite = new TrnValidatedPicker
                {
                    Header = "StatoOrfano".GetClientResource(),
                    ValidationPath = "SelectedOrphanNetworkStatusMode"
                };
                pm1OrfanoWrite.SetBinding(TrnValidatedPicker.ItemsSourceProperty, "OrphanNetworkStatusModes");
                pm1OrfanoWrite.SetBinding(TrnValidatedPicker.SelectedItemProperty, "SelectedOrphanNetworkStatusMode");
                content.Children.Add(pm1OrfanoWrite);
            }


        }

        private void AppendWithButtonInfoAtRight(TrnValidatedPicker entry, GasReadButtonDialogInfo buttonInfo)
        {
            entry.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
            int totalColumnSpan = Grid.GetColumnSpan(entry.Children[0]);
            Grid.SetColumnSpan(entry.Children[0], totalColumnSpan);

            Grid.SetRow(buttonInfo, 1);
            Grid.SetColumn(buttonInfo, 2);
            entry.Children.Add(buttonInfo);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsDeviceStatusSupported(model)
                || UIDeviceRules.IsPM1OrfanoSupported(model);
        }
    }
}