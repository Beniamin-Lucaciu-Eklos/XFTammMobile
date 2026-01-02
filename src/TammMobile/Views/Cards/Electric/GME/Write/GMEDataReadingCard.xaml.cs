using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Electric.GME
{
    public partial class GMEDataReadingCard : TrnCard
    {
        public GMEDataReadingCard()
            : this(null)
        {
        }

        public GMEDataReadingCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;
            
            if (UIDeviceRules.IsEnergyTraceDownloadRecordsWithRangeSupported(model))
            {
                AddSwitchDateRangeView("EnergyTraces".GetClientResource(), "EnergyTraceDateTimeRange");
            }

            if (UIDeviceRules.IsEnergyTraceDownloadRecordsSupported(model))
            {
                AddSwitchView("EnergyTraces".GetClientResource(), "IsEnergyTracesToBeDownloaded");
            }

            if (UIDeviceRules.IsEnergyBillingPeriodTotalizerDownloadRecordsWithRangeSupported(model))
            {
                AddSwitchDateRangeView("EnergyBillingPeriodTotalizers".GetClientResource(),"BillingPeriodTotalizerDateTimeRange", true);
            }

            if (UIDeviceRules.IsEnergyBillingPeriodTotalizerDownloadRecordsSupported(model))
            {
                AddSwitchView("EnergyBillingPeriodTotalizers".GetClientResource(), "IsBillingPeriodTotalizerToBeDownloaded");
            }

            if (UIDeviceRules.IsNonMetrologicalEventDownloadRecordsWithRangeSupported(model))
            {
                AddSwitchDateTimeRangeView("NonMetrologicalEventDownloadableRecords".GetClientResource(), "NonMetrologicalEventDateTimeRange");
            }

            if (UIDeviceRules.IsNonMetrologicalEventDownloadRecordsSupported(model))
            {
                AddSwitchView("NonMetrologicalEvents".GetClientResource(), "IsNonMetrologicalEventsToBeDownloaded");
            }
        }

        private void AddSwitchView(string header, string bindingPath)
        {
            var switchView = new TrnValidatedSwitch
            {
                Header = header,
                ValidationPath = bindingPath
            };

            switchView.SetBinding(TrnValidatedSwitch.IsToggledProperty, bindingPath);
            content.Children.Add(switchView);
        }

        private void AddSwitchDateRangeView(string header, string bindingPath)
            => AddSwitchDateRangeView(header, bindingPath, false);

        private void AddSwitchDateRangeView(string header, string bindingPath, bool showMonthYearOnly)
        {
            StackLayout container = new StackLayout();
            container.SetBinding(StackLayout.BindingContextProperty, bindingPath);
            container.SetDynamicResource(StackLayout.SpacingProperty, Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Margins.DefaultItemSpacingKey);

            var trnSwitch = new TrnValidatedSwitch { Header = header };
            trnSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsToggled");
            container.Children.Add(trnSwitch);

            var startDateTimeEntryDate = new TrnValidatedEntryDate
            {
                Header = "From".GetClientResource(),
                DisplayAsDatePicker = true,
                ValidationPath = "StartDateTime",
                ShowMonthYearOnlyPicker = showMonthYearOnly,
                Format = showMonthYearOnly ? "MM/yyyy" : "dd/MM/yyyy"
            };
            startDateTimeEntryDate.SetBinding(TrnValidatedEntryDate.DateProperty, "StartDateTime", BindingMode.TwoWay);
            startDateTimeEntryDate.SetBinding(TrnValidatedEntryDate.IsEditableProperty, "IsToggled");
            startDateTimeEntryDate.SetBinding(TrnValidatedEntryDate.IsVisibleProperty, "IsToggled");
            container.Children.Add(startDateTimeEntryDate);

            var endDateTimeEntryDate = new TrnValidatedEntryDate
            {
                Header = "To".GetClientResource(),
                DisplayAsDatePicker = true,
                ValidationPath = "EndDateTime",
                ShowMonthYearOnlyPicker = showMonthYearOnly,
                Format = showMonthYearOnly ? "MM/yyyy" : "dd/MM/yyyy"
            };
            endDateTimeEntryDate.SetBinding(TrnValidatedEntryDate.DateProperty, "EndDateTime", BindingMode.TwoWay);
            endDateTimeEntryDate.SetBinding(TrnValidatedEntryDate.IsEditableProperty, "IsToggled");
            endDateTimeEntryDate.SetBinding(TrnValidatedEntryDate.IsVisibleProperty, "IsToggled");
            container.Children.Add(endDateTimeEntryDate);

            content.Children.Add(container);
        }

        private void AddSwitchDateTimeRangeView(string header, string bindingPath)
        {
            StackLayout container = new StackLayout();
            container.SetBinding(StackLayout.BindingContextProperty, bindingPath);
            container.SetDynamicResource(StackLayout.SpacingProperty, Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Margins.DefaultItemSpacingKey);

            var trnSwitch = new TrnValidatedSwitch { Header = header };
            trnSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsToggled");
            container.Children.Add(trnSwitch);

            var startDateTimeEntryDate = new TrnValidatedInlineDateTimePicker
            {
                Header = "From".GetClientResource(),
                TimeFormat = "HH:mm:ss",
                ValidationPath = "StartDateTime"
            };
            startDateTimeEntryDate.SetBinding(TrnValidatedInlineDateTimePicker.SelectedDateTimeProperty, "StartDateTime", BindingMode.TwoWay);
            startDateTimeEntryDate.SetBinding(TrnValidatedInlineDateTimePicker.IsEditableProperty, "IsToggled");
            startDateTimeEntryDate.SetBinding(TrnValidatedInlineDateTimePicker.IsVisibleProperty, "IsToggled");
            container.Children.Add(startDateTimeEntryDate);

            var endDateTimeEntryDate = new TrnValidatedInlineDateTimePicker
            {
                Header = "To".GetClientResource(),
                TimeFormat = "HH:mm:ss",
                ValidationPath = "EndDateTime"
            };
            endDateTimeEntryDate.SetBinding(TrnValidatedInlineDateTimePicker.SelectedDateTimeProperty, "EndDateTime", BindingMode.TwoWay);
            endDateTimeEntryDate.SetBinding(TrnValidatedInlineDateTimePicker.IsEditableProperty, "IsToggled");
            endDateTimeEntryDate.SetBinding(TrnValidatedInlineDateTimePicker.IsVisibleProperty, "IsToggled");
            container.Children.Add(endDateTimeEntryDate);

            content.Children.Add(container);
        }

        //TMBL [CR] check if all the following items are supported by GME models
        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsEnergyTraceDownloadRecordsSupported(model)
                || UIDeviceRules.IsEnergyTraceDownloadRecordsWithRangeSupported(model)
                || UIDeviceRules.IsEnergyBillingPeriodTotalizerDownloadRecordsSupported(model)
                || UIDeviceRules.IsEnergyBillingPeriodTotalizerDownloadRecordsWithRangeSupported(model)
                || UIDeviceRules.IsNonMetrologicalEventDownloadRecordsWithRangeSupported(model)
                || UIDeviceRules.IsNonMetrologicalEventDownloadRecordsSupported(model);
        }
    }
}