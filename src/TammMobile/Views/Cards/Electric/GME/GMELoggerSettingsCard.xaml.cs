using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Electric.GME
{
    public partial class GMELoggerSettingsCard : TrnCard
    {
        public GMELoggerSettingsCard()
            : this(null)
        {
        }

        public GMELoggerSettingsCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (GMELoggerSettingsCewePrometerWrite.Supports(model))
                content.Children.Add(new GMELoggerSettingsCewePrometerWrite());

            if (GMELoadProfileSettingsISKRAMT880Write.Supports(model))
                content.Children.Add(new GMELoadProfileSettingsISKRAMT880Write());
        }

        public static bool Supports(IDeviceModel model)
        {
            return GMELoggerSettingsCewePrometerWrite.Supports(model)
                || GMELoadProfileSettingsISKRAMT880Write.Supports(model);
        }
    }
}