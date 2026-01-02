using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasWakeUpCard : TrnCard
    {
        public GasWakeUpCard()
            : this(null, false)
        {
        }

        public GasWakeUpCard(ITMContext context)
            : this(context, false)
        {
        }

        public GasWakeUpCard(ITMContext context, bool isSACCommunicationEnabledNeeded)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context, isSACCommunicationEnabledNeeded);
        }

        private void CreateControls(ITMContext context, bool isSACCommunicationEnabledNeeded)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (IsWakeUpsSupported(model))
            {
                AddWakeUpsToContent(model);
            }

            //WakeUpDurationWriteControl
            if (UIDeviceRules.IsWakeUpDurationSupported(model))
            {
                var wakeUpDuration = new TrnValidatedEntry
                {
                    Header = "WakeUpDurationMinutes".GetClientResource(),
                    ValidationPath = "WakeUpDurationMinutes"
                };
                wakeUpDuration.SetBinding(TrnValidatedEntry.TextAsIntProperty, "WakeUpDurationMinutes");
                content.Children.Add(wakeUpDuration);
            }

            //WakeUpRandomisationStartIntervalWriteUserControl
            if (UIDeviceRules.IsWakeUpRandomisationStartIntervalSupported(model))
            {
                var wakeUpRandomisationStartInterval = new TrnValidatedNullableTimePicker
                {
                    Header = "RandomAwakeningWindow".GetClientResource(),
                    ValidationPath = "RandomisationStartInterval",
                    TimeFormat = "HH:mm"
                };
                wakeUpRandomisationStartInterval.SetBinding(TrnValidatedNullableTimePicker.TimeProperty, "RandomisationStartInterval");
                content.Children.Add(wakeUpRandomisationStartInterval);
            }

            if (isSACCommunicationEnabledNeeded && UIDeviceRules.IsEnableSACCommunicationSupported(model))
            {
                var sacCommunicationEnabledNeeded = new TrnValidatedSwitch
                {
                    Header = "EnableSACCommunication".GetClientResource(),
                    ValidationPath = "SACCommunicationEnabled"
                };
                sacCommunicationEnabledNeeded.SetBinding(TrnValidatedSwitch.IsToggledProperty, "SACCommunicationEnabled");
                content.Children.Add(sacCommunicationEnabledNeeded);
            }
        }

        private void AddWakeUpsToContent(IDeviceModel model)
        {
            var wakeUpsStackLayout = new StackLayout();
            wakeUpsStackLayout.SetBinding(StackLayout.BindingContextProperty, "WakeUps");
            wakeUpsStackLayout.SetDynamicResource(StackLayout.SpacingProperty,
                Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Margins.DefaultItemSpacingKey);

            var lblAwakeningTime = new Label
            {
                Text = "AwakeningTime".GetClientResource(),
                Style = (Style)Application.Current.Resources["FormLabelStyle"],
            };
            wakeUpsStackLayout.Children.Add(lblAwakeningTime);

            if (UIDeviceRules.IsWakeUp1Supported(model))
            {
                var awakeningTime1 = new TrnValidatedNullableTimePicker
                {
                    IsHeaderVisible = false,
                    ValidationPath = "AwakeningTime1",
                    TimeFormat = "HH:mm",
                };
                awakeningTime1.SetBinding(TrnValidatedNullableTimePicker.TimeProperty, "AwakeningTime1");
                wakeUpsStackLayout.Children.Add(awakeningTime1);
            }

            if (UIDeviceRules.IsWakeUp2Supported(model))
            {
                var awakeningTime2 = new TrnValidatedNullableTimePicker
                {
                    IsHeaderVisible = false,
                    ValidationPath = "AwakeningTime2",
                    TimeFormat = "HH:mm",
                };
                awakeningTime2.SetBinding(TrnValidatedNullableTimePicker.TimeProperty, "AwakeningTime2");
                wakeUpsStackLayout.Children.Add(awakeningTime2);
            }

            if (UIDeviceRules.IsWakeUp3Supported(model))
            {
                var awakeningTime3 = new TrnValidatedNullableTimePicker
                {
                    IsHeaderVisible = false,
                    ValidationPath = "AwakeningTime3",
                    TimeFormat = "HH:mm",
                };
                awakeningTime3.SetBinding(TrnValidatedNullableTimePicker.TimeProperty, "AwakeningTime3");
                wakeUpsStackLayout.Children.Add(awakeningTime3);
            }

            if (UIDeviceRules.IsWakeUp4Supported(model))
            {
                var awakeningTime4 = new TrnValidatedNullableTimePicker
                {
                    IsHeaderVisible = false,
                    ValidationPath = "AwakeningTime4",
                    TimeFormat = "HH:mm",
                };
                awakeningTime4.SetBinding(TrnValidatedNullableTimePicker.TimeProperty, "AwakeningTime4");
                wakeUpsStackLayout.Children.Add(awakeningTime4);
            }

            content.Children.Add(wakeUpsStackLayout);
        }

        public static bool Supports(IDeviceModel model)
        {
            return Supports(model, false);
        }

        public static bool Supports(IDeviceModel model, bool isSACCommunicationEnabledNeeded)
        {
            return IsWakeUpsSupported(model)
                   || UIDeviceRules.IsWakeUpDurationSupported(model)
                   || UIDeviceRules.IsWakeUpRandomisationStartIntervalSupported(model)
                   || (isSACCommunicationEnabledNeeded && UIDeviceRules.IsEnableSACCommunicationSupported(model));
        }

        private static bool IsWakeUpsSupported(IDeviceModel model)
            => UIDeviceRules.IsWakeUp1Supported(model)
            || UIDeviceRules.IsWakeUp2Supported(model)
            || UIDeviceRules.IsWakeUp3Supported(model)
            || UIDeviceRules.IsWakeUp4Supported(model);
    }
}