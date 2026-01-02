using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.App;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using TammMobile.ViewModels;
using TammMobile.ViewModels.Devices.Electric.GME;
using TammMobile.ViewModels.Devices.Gas;
using TammMobile.ViewModels.Devices.Gas.Gateway;
using TammMobile.Views.Cards.Electric.GME.Read;
using TammMobile.Views.Cards.Gas.Read;
using TammMobile.Views.Cards.Gas.Read.Gateway;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Xamarin.Forms;

namespace TammMobile.Views
{
    public partial class StandAloneMainPage : TMContentPage
    {
        protected override void OnInitializeComponent()
        {
            InitializeComponent();
            RebuildCurrentSessionDownloadedDataControls();
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();
        }

        protected override void OnRefreshViewRequested(object sender, EventArgs e)
        {
            base.OnRefreshViewRequested(sender, e);
            RebuildCurrentSessionDownloadedDataControls();
        }

        private void RebuildCurrentSessionDownloadedDataControls()
        {
            if (ArchiveContent is null)
                return;

            var gasDataReadingCards = ArchiveContent.Children.Where(x => x.GetType() == typeof(GasCurrentSessionDownloadedDataCardViewFrame)).ToList();
            var gmeDataReadingCards = ArchiveContent.Children.Where(x => x.GetType() == typeof(GMECurrentSessionDownloadedDataCardViewFrame)).ToList();
            var gatewayReadingCards = ArchiveContent.Children.Where(x => x.GetType() == typeof(GatewayCurrentSessionDownloadedDataCardViewFrame)).ToList();

            List<View> readingCards = new List<View>();
            readingCards.AddRange(gasDataReadingCards);
            readingCards.AddRange(gmeDataReadingCards);
            readingCards.AddRange(gatewayReadingCards);

            readingCards.ForEach(x => ArchiveContent.Children.Remove(x));
            readingCards.ForEach(x => mainContent.Children.Remove(x));

            IDeviceModel model = UnitOfWork.Context.Stage.Device.Model;

            if (UIDeviceRules.IsDailyTotalizerDownloadedRecordsSupported(model))
            {
                var uiContent = new GasCurrentSessionDownloadedDataCardViewFrame
                {
                    CounterBackgroundColor = (Color)TMApplication.Current.Resources["TotalizerDownloadedRecordsBackgroundColor"],
                    SubTitle = "DailyTotalizers".GetClientResource(),
                };

                var showDataCommand = UIDeviceRules.IsDailyTotalizerTemplateFiorentiniSsmIcon250LteSupported(model) ?
                    nameof(GasHistoricalDataPageViewModel.ShowDailyTotalizerTemplateFiorentiniSsmIcon250LteViewCommand) :
                    nameof(GasHistoricalDataPageViewModel.ShowDailyTotalizerViewCommand);
                SetDataReadingBindingForGasProperties(uiContent,
                                                nameof(GasHistoricalDataPageViewModel.DailyTotalizerCount),
                                                nameof(GasHistoricalDataPageViewModel.DailyTotalizerLastDateTime),
                                                showDataCommand,
                                                nameof(GasHistoricalDataPageViewModel.NavigateToDataReadingsViewCommand));

                ArchiveContent.Children.Add(uiContent);
            }

            if (UIDeviceRules.IsEnergyBillingPeriodTotalizerDownloadedRecordsSupported(model))
            {
                var uiContent = new GMECurrentSessionDownloadedDataCardViewFrame()
                {
                    CounterBackgroundColor = (Color)TMApplication.Current.Resources["TotalizerDownloadedRecordsBackgroundColor"],
                    SubTitle = "EnergyBillingPeriodTotalizers".GetClientResource(),
                };

                SetDataReadingBindingForGMEProperties(uiContent,
                                                nameof(GMECurrentSessionDownloadedDataPageViewModel.BillingPeriodTotalizerCount),
                                                nameof(GMECurrentSessionDownloadedDataPageViewModel.BillingPeriodTotalizerLastDateTime),
                                                nameof(GMECurrentSessionDownloadedDataPageViewModel.ShowBillingPeriodTotalizerViewCommand),
                                                nameof(GMECurrentSessionDownloadedDataPageViewModel.NavigateToDataReadingsViewCommand));

                ArchiveContent.Children.Add(uiContent);
            }

            if (UIDeviceRules.IsHourlyTraceDownloadedRecordsSupported(model))
            {
                var uiContent = new GasCurrentSessionDownloadedDataCardViewFrame
                {
                    CounterBackgroundColor = (Color)TMApplication.Current.Resources["TraceDownloadedRecordsBackgroundColor"],
                    SubTitle = "HourlyTraces".GetClientResource()
                };

                SetDataReadingBindingForGasProperties(uiContent,
                                                    nameof(GasHistoricalDataPageViewModel.TraceHourConvertedFlowEntriesCount),
                                                    nameof(GasHistoricalDataPageViewModel.TraceHourConvertedFlowLastDateTime),
                                                    nameof(GasHistoricalDataPageViewModel.ShowHourlyQbTraceViewCommand),
                                                nameof(GasHistoricalDataPageViewModel.NavigateToDataReadingsViewCommand));

                ArchiveContent.Children.Add(uiContent);
            }

            if (UIDeviceRules.IsEnergyTraceDownloadedRecordsSupported(model))
            {
                var uiContent = new GMECurrentSessionDownloadedDataCardViewFrame()
                {
                    CounterBackgroundColor = (Color)TMApplication.Current.Resources["TraceDownloadedRecordsBackgroundColor"],
                    SubTitle = "EnergyTraces".GetClientResource(),
                };

                SetDataReadingBindingForGMEProperties(uiContent,
                                                nameof(GMECurrentSessionDownloadedDataPageViewModel.EnergyTraceCount),
                                                nameof(GMECurrentSessionDownloadedDataPageViewModel.EnergyTraceLastDateTime),
                                                nameof(GMECurrentSessionDownloadedDataPageViewModel.ShowEnergyTraceViewCommand),
                                                nameof(GMECurrentSessionDownloadedDataPageViewModel.NavigateToDataReadingsViewCommand));

                ArchiveContent.Children.Add(uiContent);
            }

            if (UIDeviceRules.IsMetrologicalEventDownloadedRecordsSupported(model))
            {
                var uiContent = new GasCurrentSessionDownloadedDataCardViewFrame
                {
                    CounterBackgroundColor = (Color)TMApplication.Current.Resources["EventDownloadedRecordsBackgroundColor"],
                    SubTitle = "MetrologicalEvents".GetClientResource(),
                };

                SetDataReadingBindingForGasProperties(uiContent,
                                                nameof(GasHistoricalDataPageViewModel.MetrologicalEventCount),
                                                nameof(GasHistoricalDataPageViewModel.MetrologicalEventLastDateTime),
                                                nameof(GasHistoricalDataPageViewModel.ShowMetrologicalEventViewCommand),
                                                nameof(GasHistoricalDataPageViewModel.NavigateToDataReadingsViewCommand));

                ArchiveContent.Children.Add(uiContent);
            }

            if (UIDeviceRules.IsNonMetrologicalEventDownloadedRecordsSupported(model))
            {
                switch (model.Service)
                {
                    case MdmServiceKind.Electric:
                        {
                            var uiContent = new GMECurrentSessionDownloadedDataCardViewFrame()
                            {
                                CounterBackgroundColor = (Color)TMApplication.Current.Resources["EventDownloadedRecordsBackgroundColor"],
                                SubTitle = "NonMetrologicalEvents".GetClientResource(),
                            };

                            SetDataReadingBindingForGMEProperties(uiContent,
                                                            nameof(GMECurrentSessionDownloadedDataPageViewModel.NonMetrologicalEventCount),
                                                            nameof(GMECurrentSessionDownloadedDataPageViewModel.NonMetrologicalEventLastDateTime),
                                                            nameof(GMECurrentSessionDownloadedDataPageViewModel.ShowNonMetrologicalEventViewCommand),
                                                            nameof(GMECurrentSessionDownloadedDataPageViewModel.NavigateToDataReadingsViewCommand));

                            ArchiveContent.Children.Add(uiContent);
                        }
                        break;

                    case MdmServiceKind.Gas:
                    default:
                        {
                            var uiContent = new GasCurrentSessionDownloadedDataCardViewFrame()
                            {
                                CounterBackgroundColor = (Color)TMApplication.Current.Resources["EventDownloadedRecordsBackgroundColor"],
                                SubTitle = "NonMetrologicalEvents".GetClientResource(),
                            };

                            SetDataReadingBindingForGasProperties(uiContent,
                                                            nameof(GasHistoricalDataPageViewModel.NonMetrologicalEventCount),
                                                            nameof(GasHistoricalDataPageViewModel.NonMetrologicalEventLastDateTime),
                                                            nameof(GasHistoricalDataPageViewModel.ShowNonMetrologicalEventViewCommand),
                                                            nameof(GasHistoricalDataPageViewModel.NavigateToDataReadingsViewCommand));

                            ArchiveContent.Children.Add(uiContent);
                        }
                        break;
                }

            }

            if (UIDeviceRules.IsAlarmEventDownloadedRecordsSupported(model))
            {
                var uiContent = new GasCurrentSessionDownloadedDataCardViewFrame()
                {
                    CounterBackgroundColor = (Color)TMApplication.Current.Resources["EventDownloadedRecordsBackgroundColor"],
                    SubTitle = "AlarmEvents".GetClientResource(),
                };

                SetDataReadingBindingForGasProperties(uiContent,
                                                nameof(GasHistoricalDataPageViewModel.AlarmEventCount),
                                                nameof(GasHistoricalDataPageViewModel.AlarmEventLastDateTime),
                                                nameof(GasHistoricalDataPageViewModel.ShowAlarmEventViewCommand),
                                                nameof(GasHistoricalDataPageViewModel.NavigateToDataReadingsViewCommand));

                ArchiveContent.Children.Add(uiContent);
            }

                if (UIDeviceRules.IsTracePHDownloadedRecordsSupported(model))
                {
                    var uiContent = new GasCurrentSessionDownloadedDataCardViewFrame()
                    {
                        CounterBackgroundColor = (Color)TMApplication.Current.Resources["TraceDownloadedRecordsBackgroundColor"],
                        SubTitle = "TraceHourlyPressure".GetClientResource(),
                    };

                    SetDataReadingBindingForGasProperties(uiContent,
                                                    nameof(GasHistoricalDataPageViewModel.TraceHourPressureEntriesCount),
                                                    nameof(GasHistoricalDataPageViewModel.TraceHourPressureLastDateTime),
                                                    nameof(GasHistoricalDataPageViewModel.ShowHourlyPressureTraceViewCommand),
                                                    nameof(GasHistoricalDataPageViewModel.NavigateToDataReadingsViewCommand));

                    ArchiveContent.Children.Add(uiContent);
                }

                if (UIDeviceRules.IsTraceQBHDownloadedRecordsSupported(model))
                {
                    var uiContent = new GasCurrentSessionDownloadedDataCardViewFrame()
                    {
                        CounterBackgroundColor = (Color)TMApplication.Current.Resources["TraceDownloadedRecordsBackgroundColor"],
                        SubTitle = "TraceHourlyQB".GetClientResource(),
                    };

                    SetDataReadingBindingForGasProperties(uiContent,
                                                    nameof(GasHistoricalDataPageViewModel.TraceHourConvertedFlowEntriesCount),
                                                    nameof(GasHistoricalDataPageViewModel.TraceHourConvertedFlowLastDateTime),
                                                    nameof(GasHistoricalDataPageViewModel.ShowHourlyQbTraceViewCommand),
                                                    nameof(GasHistoricalDataPageViewModel.NavigateToDataReadingsViewCommand));

                    ArchiveContent.Children.Add(uiContent);
                }

                if (UIDeviceRules.IsTraceQMHDownloadedRecordsSupported(model))
                {
                    var uiContent = new GasCurrentSessionDownloadedDataCardViewFrame()
                    {
                        CounterBackgroundColor = (Color)TMApplication.Current.Resources["TraceDownloadedRecordsBackgroundColor"],
                        SubTitle = "TraceHourlyQM".GetClientResource(),
                    };

                    SetDataReadingBindingForGasProperties(uiContent,
                                                    nameof(GasHistoricalDataPageViewModel.TraceHourNonConvertedFlowEntriesCount),
                                                    nameof(GasHistoricalDataPageViewModel.TraceHourNonConvertedFlowLastDateTime),
                                                    nameof(GasHistoricalDataPageViewModel.ShowHourlyQmTraceViewCommand),
                                                    nameof(GasHistoricalDataPageViewModel.NavigateToDataReadingsViewCommand));

                    ArchiveContent.Children.Add(uiContent);
                }

                if (UIDeviceRules.IsTraceTHDownloadedRecordsSupported(model))
                {
                    var uiContent = new GasCurrentSessionDownloadedDataCardViewFrame()
                    {
                        CounterBackgroundColor = (Color)TMApplication.Current.Resources["TraceDownloadedRecordsBackgroundColor"],
                        SubTitle = "TraceHourlyTemperature".GetClientResource(),
                    };

                    SetDataReadingBindingForGasProperties(uiContent,
                                                    nameof(GasHistoricalDataPageViewModel.TraceHourTemperatureEntriesCount),
                                                    nameof(GasHistoricalDataPageViewModel.TraceHourTemperatureLastDateTime),
                                                    nameof(GasHistoricalDataPageViewModel.ShowHourlyTemperatureTraceViewCommand),
                                                    nameof(GasHistoricalDataPageViewModel.NavigateToDataReadingsViewCommand));

                    ArchiveContent.Children.Add(uiContent);
                }

            if (UIDeviceRules.IsNotEnrolledDetectedListDownloadedRecordsSupported(model))
            {
                var uiContent = new GatewayCurrentSessionDownloadedDataCardViewFrame()
                {
                    CounterBackgroundColor = Color.Red,
                    SubTitle = "NotEnrolledDetectedList".GetClientResource(),
                };

                SetDataReadingBindingForGatewayProperties(uiContent,
                                                nameof(GatewayHistoricalDataPageViewModel.NotEnrolledListEntriesCount),
                                                nameof(GatewayHistoricalDataPageViewModel.NotEnrolledListLastDateTime),
                                                nameof(GatewayHistoricalDataPageViewModel.ShowNotEnrolledListCommand),
                                                nameof(GatewayHistoricalDataPageViewModel.NavigateToDataReadingsViewCommand));

                ArchiveContent.Children.Add(uiContent);
            }

            if (UIDeviceRules.IsEnrolledDetectedListDownloadedRecordsSupported(model))
            {
                var uiContent = new GatewayCurrentSessionDownloadedDataCardViewFrame()
                {
                    CounterBackgroundColor = (Color)TMApplication.Current.Resources["AndroidGreenColor"],
                    SubTitle = "EnrolledDetectedList".GetClientResource(),
                };

                SetDataReadingBindingForGatewayProperties(uiContent,
                                                nameof(GatewayHistoricalDataPageViewModel.EnrolledListEntriesCount),
                                                nameof(GatewayHistoricalDataPageViewModel.EnrolledListLastDateTime),
                                                nameof(GatewayHistoricalDataPageViewModel.ShowEnrolledListCommand),
                                                nameof(GatewayHistoricalDataPageViewModel.NavigateToDataReadingsViewCommand));

                ArchiveContent.Children.Add(uiContent);
            }

            if (UIDeviceRules.IsWhiteListDownloadedRecordsSupported(model))
            {
                var uiContent = new GatewayCurrentSessionDownloadedDataCardViewFrame()
                {
                    CounterBackgroundColor = (Color)TMApplication.Current.Resources["AndroidLimeColor"],
                    SubTitle = "WhiteList".GetClientResource(),
                };

                SetDataReadingBindingForGatewayProperties(uiContent,
                                                nameof(GatewayHistoricalDataPageViewModel.WhiteListEntriesCount),
                                                nameof(GatewayHistoricalDataPageViewModel.WhiteListLastDateTime),
                                                nameof(GatewayHistoricalDataPageViewModel.ShowWhiteListCommand),
                                                nameof(GatewayHistoricalDataPageViewModel.NavigateToDataReadingsViewCommand));

                ArchiveContent.Children.Add(uiContent);
            }

            if (UIDeviceRules.IsBlackListDownloadedRecordsSupported(model))
            {
                var uiContent = new GatewayCurrentSessionDownloadedDataCardViewFrame()
                {
                    CounterBackgroundColor = Color.Black,
                    SubTitle = "BlackList".GetClientResource(),
                };

                SetDataReadingBindingForGatewayProperties(uiContent,
                                                nameof(GatewayHistoricalDataPageViewModel.BlackListEntriesCount),
                                                nameof(GatewayHistoricalDataPageViewModel.BlackListLastDateTime),
                                                nameof(GatewayHistoricalDataPageViewModel.ShowBlackListCommand),
                                                nameof(GatewayHistoricalDataPageViewModel.NavigateToDataReadingsViewCommand));

                ArchiveContent.Children.Add(uiContent);
            }

            if (UIDeviceRules.IsWarningEnsureOpticalPortIsReadySupported(model))
            {
                if (!mainContent.Children.Any(child => child is WarningEnsureOpticalPortIsReadyFrame))
                    mainContent.Children.Insert(0, new WarningEnsureOpticalPortIsReadyFrame());
            }
        }

        private void SetDataReadingBindingForGasProperties(GasCurrentSessionDownloadedDataCardViewFrame dataReadingCardViewFrame,
            string titleBindingPath,
            string dateTimeBindingPath,
            string commandBindingPath,
            string commandDownloadPath)
        {
            dataReadingCardViewFrame.SetBinding(GasCurrentSessionDownloadedDataCardViewFrame.BindingContextProperty, nameof(StandAloneMainPageViewModel.GasDeviceReadings));
            dataReadingCardViewFrame.SetBinding(GasCurrentSessionDownloadedDataCardViewFrame.TitleProperty, titleBindingPath);
            dataReadingCardViewFrame.SetBinding(GasCurrentSessionDownloadedDataCardViewFrame.DateTimeAsStringProperty, dateTimeBindingPath);
            dataReadingCardViewFrame.SetBinding(GasCurrentSessionDownloadedDataCardViewFrame.CommandSearchProperty, commandBindingPath);
            dataReadingCardViewFrame.SetBinding(GasCurrentSessionDownloadedDataCardViewFrame.CommandDownloadProperty, commandDownloadPath);
        }

        private void SetDataReadingBindingForGMEProperties(GMECurrentSessionDownloadedDataCardViewFrame dataReadingCardViewFrame,
           string titleBindingPath,
           string dateTimeBindingPath,
           string commandBindingPath,
           string commandDownloadPath)
        {
            dataReadingCardViewFrame.SetBinding(GMECurrentSessionDownloadedDataCardViewFrame.BindingContextProperty, nameof(StandAloneMainPageViewModel.GMEDeviceReadings));
            dataReadingCardViewFrame.SetBinding(GMECurrentSessionDownloadedDataCardViewFrame.TitleProperty, titleBindingPath);
            dataReadingCardViewFrame.SetBinding(GMECurrentSessionDownloadedDataCardViewFrame.DateTimeAsStringProperty, dateTimeBindingPath);
            dataReadingCardViewFrame.SetBinding(GMECurrentSessionDownloadedDataCardViewFrame.CommandSearchProperty, commandBindingPath);
            dataReadingCardViewFrame.SetBinding(GMECurrentSessionDownloadedDataCardViewFrame.CommandDownloadProperty, commandDownloadPath);
        }

        private void SetDataReadingBindingForGatewayProperties(GatewayCurrentSessionDownloadedDataCardViewFrame dataReadingCardViewFrame,
            string titleBindingPath,
            string dateTimeBindingPath,
            string commandBindingPath,
            string commandDownloadPath)
        {
            dataReadingCardViewFrame.SetBinding(GatewayCurrentSessionDownloadedDataCardViewFrame.BindingContextProperty, nameof(StandAloneMainPageViewModel.GatewayDeviceReadings));
            dataReadingCardViewFrame.SetBinding(GatewayCurrentSessionDownloadedDataCardViewFrame.TitleProperty, titleBindingPath);
            dataReadingCardViewFrame.SetBinding(GatewayCurrentSessionDownloadedDataCardViewFrame.DateTimeAsStringProperty, dateTimeBindingPath);
            dataReadingCardViewFrame.SetBinding(GatewayCurrentSessionDownloadedDataCardViewFrame.CommandSearchProperty, commandBindingPath);
            dataReadingCardViewFrame.SetBinding(GatewayCurrentSessionDownloadedDataCardViewFrame.CommandDownloadProperty, commandDownloadPath);
        }
    }
}
