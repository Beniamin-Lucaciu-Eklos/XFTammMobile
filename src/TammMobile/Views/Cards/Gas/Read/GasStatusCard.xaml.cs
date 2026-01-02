using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Read
{
    public partial class GasStatusCard : TrnCard
    {
        public GasStatusCard()
            : this(null)
        {
        }

        public GasStatusCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;
            var resources = context.Resources;

            if (UIDeviceRules.IsDeviceStatusSupported(model))
            {
                var deviceStatusRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "DeviceStatus".GetClientResource()
                };
                deviceStatusRead.SetBindingsFor("DeviceStatus");
                content.Children.Add(deviceStatusRead);
            }

            if (UIDeviceRules.IsMetrologicalEventDownloadableRecordsSupported(model))
            {
                var metrologicalEventDownloadableRecords = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "MetrologicalEventDownloadableRecords".GetClientResource()
                };
                metrologicalEventDownloadableRecords.SetBindingsFor("MetrologicalEventDownloadableRecords");
                content.Children.Add(metrologicalEventDownloadableRecords);
            }

            if (UIDeviceRules.IsNonMetrologicalEventDownloadableRecordsSupported(model))
            {
                var nonMetrologicalEventDownloadableRecords = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "NonMetrologicalEventDownloadableRecords".GetClientResource()
                };
                nonMetrologicalEventDownloadableRecords.SetBindingsFor("NonMetrologicalEventDownloadableRecords");
                content.Children.Add(nonMetrologicalEventDownloadableRecords);
            }

            if (UIDeviceRules.IsAlarmEventDownloadableRecordsSupported(model))
            {
                var standardAlarmLogbookRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "StandardLogbookAlarms".GetClientResource()
                };
                standardAlarmLogbookRead.SetBindingsFor("AlarmLogbookEntriesInUse");
                content.Children.Add(standardAlarmLogbookRead);
            }

            if (UIDeviceRules.IsCurrentDiagnosticUnitsMeterSupported(model))
            {
                var currentDiagnosticsStackLayout = new StackLayout();
                var captionLabelForCurrentDiagnostics = new Label { Text = "CurrentDiagnostics".GetClientResource() };
                captionLabelForCurrentDiagnostics.SetDynamicResource(Label.StyleProperty, Styles.FormLabelStyleKey);
                currentDiagnosticsStackLayout.Children.Add(captionLabelForCurrentDiagnostics);

                var trnNoCurrentDiagnosticsIssues = new TrnEntry { IsReadOnly = true, IsHeaderVisible = false, EntryTextColor = Color.Black };
                trnNoCurrentDiagnosticsIssues.SetBindingsFor("NoCurrentDiagnosticsIssues");
                currentDiagnosticsStackLayout.Children.Add(trnNoCurrentDiagnosticsIssues);

                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ClockSynchronizationFailed", resources.GetConstantResource(CurrentDiagnosticsValue.ClockSynchronizationFailed));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MetrologicalEventLogComplete", resources.GetConstantResource(CurrentDiagnosticsValue.MetrologicalEventLogComplete));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MetrologicalEventLogEqualOrMoreThan90Percent", resources.GetConstantResource(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MeasurementAlgorithmInError", resources.GetConstantResource(CurrentDiagnosticsValue.MeasurementAlgorithmInError));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GenericFailureOrSevereSoftwareError", resources.GetConstantResource(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("OverOrReverseFlow", resources.GetConstantResource(CurrentDiagnosticsValue.OverOrReverseFlow));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MemoryError", resources.GetConstantResource(CurrentDiagnosticsValue.MemoryError));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("BatteryLevelLessThan10Percent", resources.GetConstantResource(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("BatteryLevelCritical", resources.GetConstantResource(CurrentDiagnosticsValue.BatteryLevelCritical));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("TamperingDetected", resources.GetConstantResource(CurrentDiagnosticsValue.TamperingDetected));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ValveError", resources.GetConstantResource(CurrentDiagnosticsValue.ValveError));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GasFlowRateAboveMaximum", resources.GetConstantResource(CurrentDiagnosticsValue.GasFlowRateAboveMaximum));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GasFlowRateBelowMinimum", resources.GetConstantResource(CurrentDiagnosticsValue.GasFlowRateBelowMinimum));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GasPressureApplicationLimitAboveMaximum", resources.GetConstantResource(CurrentDiagnosticsValue.GasPressureApplicationLimitAboveMaximum));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GasPressureApplicationLimitBelowMinimum", resources.GetConstantResource(CurrentDiagnosticsValue.GasPressureApplicationLimitBelowMinimum));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GasTemperatureApplicationLimitAboveMaximum", resources.GetConstantResource(CurrentDiagnosticsValue.GasTemperatureApplicationLimitAboveMaximum));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GasTemperatureApplicationLimitBelowMinimum", resources.GetConstantResource(CurrentDiagnosticsValue.GasTemperatureApplicationLimitBelowMinimum));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GenericFailure", resources.GetConstantResource(CurrentDiagnosticsValue.GenericFailure));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MeasureOutOfPhysicalWorkingRange", resources.GetConstantResource(CurrentDiagnosticsValue.MeasureOutOfPhysicalWorkingRange));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("SensorBroken", resources.GetConstantResource(CurrentDiagnosticsValue.SensorBroken));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("PowerMainPowerOutage", resources.GetConstantResource(CurrentDiagnosticsValue.PowerMainPowerOutage));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("RemoteCommunicationModuleFailure", resources.GetConstantResource(CurrentDiagnosticsValue.RemoteCommunicationModuleFailure));
                
                content.Children.Add(currentDiagnosticsStackLayout);
            }

            if (UIDeviceRules.IsCurrentDiagnosticFiorentiniSsmIcon250LteMeterSupported(model))
            {
                var currentDiagnosticsStackLayout = new StackLayout();
                var captionLabelForCurrentDiagnostics = new Label { Text = "CurrentDiagnostics".GetClientResource() };
                captionLabelForCurrentDiagnostics.SetDynamicResource(Label.StyleProperty, Styles.FormLabelStyleKey);
                currentDiagnosticsStackLayout.Children.Add(captionLabelForCurrentDiagnostics);

                var trnNoCurrentDiagnosticsIssues = new TrnEntry { IsReadOnly = true, IsHeaderVisible = false, EntryTextColor = Color.Black };
                trnNoCurrentDiagnosticsIssues.SetBindingsFor("NoCurrentDiagnosticsIssues");
                currentDiagnosticsStackLayout.Children.Add(trnNoCurrentDiagnosticsIssues);

                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ClockSynchronizationFailed", resources.GetConstantResource(CurrentDiagnosticsValue.ClockSynchronizationFailed));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MetrologicalEventLogComplete", resources.GetConstantResource(CurrentDiagnosticsValue.MetrologicalEventLogComplete));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MetrologicalEventLogEqualOrMoreThan90Percent", resources.GetConstantResource(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MeasurementAlgorithmInError", resources.GetConstantResource(CurrentDiagnosticsValue.MeasurementAlgorithmInError));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GenericFailureOrSevereSoftwareError", resources.GetConstantResource(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("OverOrReverseFlow", resources.GetConstantResource(CurrentDiagnosticsValue.OverOrReverseFlow));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MemoryError", resources.GetConstantResource(CurrentDiagnosticsValue.MemoryError));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("BatteryLevelLessThan10Percent", resources.GetConstantResource(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("BatteryLevelCritical", resources.GetConstantResource(CurrentDiagnosticsValue.BatteryLevelCritical));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("TamperingDetected", resources.GetConstantResource(CurrentDiagnosticsValue.TamperingDetected));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("NoConnectionWithConverter", resources.GetConstantResource(CurrentDiagnosticsValue.NoConnectionWithConverter));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MisalignedClock", resources.GetConstantResource(CurrentDiagnosticsValue.MisalignedClock));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GeneralAlarm", resources.GetConstantResource(CurrentDiagnosticsValue.GeneralAlarm));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("PowerMainPowerOutage", resources.GetConstantResource(CurrentDiagnosticsValue.PowerMainPowerOutage));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ConverterAlarm", resources.GetConstantResource(CurrentDiagnosticsValue.ConverterAlarm));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("TempOutOfRange", resources.GetConstantResource(CurrentDiagnosticsValue.TempOutOfRange));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("PressureOutOfRange", resources.GetConstantResource(CurrentDiagnosticsValue.PressureOutOfRange));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("FlowOutOfRange", resources.GetConstantResource(CurrentDiagnosticsValue.FlowOutOfRange));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ValveError", resources.GetConstantResource(CurrentDiagnosticsValue.ValveError));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ValveErrorClosing", resources.GetConstantResource(CurrentDiagnosticsValue.ValveErrorClosing));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ValveErrorOpening", resources.GetConstantResource(CurrentDiagnosticsValue.ValveErrorOpening));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("AirInGasPipe", resources.GetConstantResource(CurrentDiagnosticsValue.AirInGasPipe));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ClockSynchronizationOngoing", resources.GetConstantResource(CurrentDiagnosticsValue.ClockSynchronizationOngoing));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("EarthquakeEvent", resources.GetConstantResource(CurrentDiagnosticsValue.EarthquakeEvent));

                content.Children.Add(currentDiagnosticsStackLayout);
            }

            if (UIDeviceRules.IsCurrentDiagnosticCTRSupported(model))
            {
                var currentDiagnosticsStackLayout = new StackLayout();
                var captionLabelForCurrentDiagnostics = new Label { Text = "CurrentDiagnostics".GetClientResource() };
                captionLabelForCurrentDiagnostics.SetDynamicResource(Label.StyleProperty, Styles.FormLabelStyleKey);
                currentDiagnosticsStackLayout.Children.Add(captionLabelForCurrentDiagnostics);

                var trnNoCurrentDiagnosticsIssues = new TrnEntry { IsReadOnly = true, IsHeaderVisible = false, EntryTextColor = Color.Black };
                trnNoCurrentDiagnosticsIssues.SetBindingsFor("NoCurrentDiagnosticsIssues");
                currentDiagnosticsStackLayout.Children.Add(trnNoCurrentDiagnosticsIssues);

                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("PowerMainPowerOutage", resources.GetConstantResource(CurrentDiagnosticsValue.PowerMainPowerOutage));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("BatteryLevelCritical", resources.GetConstantResource(CurrentDiagnosticsValue.BatteryLevelCritical));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MetrologicalEventLogEqualOrMoreThan90Percent", resources.GetConstantResource(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GeneralAlarm", resources.GetConstantResource(CurrentDiagnosticsValue.GeneralAlarm));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("NoConnectionWithConverter", resources.GetConstantResource(CurrentDiagnosticsValue.NoConnectionWithConverter));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MetrologicalEventLogComplete", resources.GetConstantResource(CurrentDiagnosticsValue.MetrologicalEventLogComplete));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("MisalignedClock", resources.GetConstantResource(CurrentDiagnosticsValue.MisalignedClock));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ConverterAlarm", resources.GetConstantResource(CurrentDiagnosticsValue.ConverterAlarm));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("TempOutOfRange", resources.GetConstantResource(CurrentDiagnosticsValue.TempOutOfRange));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("PressureOutOfRange", resources.GetConstantResource(CurrentDiagnosticsValue.PressureOutOfRange));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("FlowOutOfRange", resources.GetConstantResource(CurrentDiagnosticsValue.FlowOutOfRange));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ValveErrorClosing", resources.GetConstantResource(CurrentDiagnosticsValue.ValveErrorClosing));
                currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ValveErrorOpening", resources.GetConstantResource(CurrentDiagnosticsValue.ValveErrorOpening));
                content.Children.Add(currentDiagnosticsStackLayout);
            }

            if (UIDeviceRules.IsCurrentDiagnosticsModemItronGallusSupported(model))
            {
                var modemCurrentDiagnosticsStackLayout = new StackLayout();
                var captionLabelForCurrentDiagnostics = new Label { Text = "CurrentDiagnosticsModem".GetClientResource() };
                captionLabelForCurrentDiagnostics.SetDynamicResource(Label.StyleProperty, Styles.FormLabelStyleKey);
                modemCurrentDiagnosticsStackLayout.Children.Add(captionLabelForCurrentDiagnostics);

                var trnModemNoCurrentDiagnosticsIssues = new TrnEntry { IsReadOnly = true, IsHeaderVisible = false, EntryTextColor = Color.Black };
                trnModemNoCurrentDiagnosticsIssues.SetBindingsFor("NoCurrentDiagnosticsModemIssues");
                modemCurrentDiagnosticsStackLayout.Children.Add(trnModemNoCurrentDiagnosticsIssues);

                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ModemClockSynchronizationFailed", resources.GetConstantResource(CurrentDiagnosticsValue.ModemClockSynchronizationFailed));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ModemBatteryLevelCritical", resources.GetConstantResource(CurrentDiagnosticsValue.BatteryLevelCritical));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("SocketOpeningError", resources.GetConstantResource(CurrentDiagnosticsValue.SocketOpeningError));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("SIMCardLock", resources.GetConstantResource(CurrentDiagnosticsValue.SIMCardLock));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("NoExternalPower", resources.GetConstantResource(CurrentDiagnosticsValue.NoExternalPower));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("IncorrectPIN", resources.GetConstantResource(CurrentDiagnosticsValue.IncorrectPIN));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("NetworkNotFound", resources.GetConstantResource(CurrentDiagnosticsValue.NetworkNotFound));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("EventLogComplete", resources.GetConstantResource(CurrentDiagnosticsValue.EventLogComplete));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("EventLogEqualOrMoreThan90Percent", resources.GetConstantResource(CurrentDiagnosticsValue.EventLogEqualOrMoreThan90Percent));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("FCFWCRCError", resources.GetConstantResource(CurrentDiagnosticsValue.FCFWCRCError));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("FCParametersCRCError", resources.GetConstantResource(CurrentDiagnosticsValue.FCParametersCRCError));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ParamLogFull", resources.GetConstantResource(CurrentDiagnosticsValue.ParamLogFull));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ParamLog90Percent", resources.GetConstantResource(CurrentDiagnosticsValue.ParamLog90Percent));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("DatabaseCorrupt", resources.GetConstantResource(CurrentDiagnosticsValue.DatabaseCorrupt));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GeneralAlarm", resources.GetConstantResource(CurrentDiagnosticsValue.GeneralAlarm));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("IncorrectRemoteIP", resources.GetConstantResource(CurrentDiagnosticsValue.IncorrectRemoteIP));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("GSMGPRSRegistrationFailure", resources.GetConstantResource(CurrentDiagnosticsValue.GSMGPRSRegistrationFailure));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("IncorrectRemotePort", resources.GetConstantResource(CurrentDiagnosticsValue.IncorrectRemotePort));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("NoRegistration", resources.GetConstantResource(CurrentDiagnosticsValue.NoRegistration));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("SIMCardError", resources.GetConstantResource(CurrentDiagnosticsValue.SIMCardError));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("IncorrectPassword", resources.GetConstantResource(CurrentDiagnosticsValue.IncorrectPassword));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("CCMBTimeSyncError", resources.GetConstantResource(CurrentDiagnosticsValue.CCMBTimeSyncError));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("AccessRightsSyncError", resources.GetConstantResource(CurrentDiagnosticsValue.AccessRightsSyncError));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("PasswordSyncError", resources.GetConstantResource(CurrentDiagnosticsValue.PasswordSyncError));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("OtherNetworkFailures", resources.GetConstantResource(CurrentDiagnosticsValue.OtherNetworkFailures));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("NetworkNoConnection", resources.GetConstantResource(CurrentDiagnosticsValue.NetworkNoConnection));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("BlinkaAuthenticationFailure", resources.GetConstantResource(CurrentDiagnosticsValue.BlinkaAuthenticationFailure));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("BlinkaError", resources.GetConstantResource(CurrentDiagnosticsValue.BlinkaError));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("ExternalMemoryError", resources.GetConstantResource(CurrentDiagnosticsValue.ExternalMemoryError));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("SelfCheckWDT", resources.GetConstantResource(CurrentDiagnosticsValue.SelfCheckWDT));
                modemCurrentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("StackError", resources.GetConstantResource(CurrentDiagnosticsValue.StackError));
                content.Children.Add(modemCurrentDiagnosticsStackLayout);
            }
                
            if (UIDeviceRules.IsIMSetupSupported(model))
            {
                var imSetupRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "SetupIM".GetClientResource()
                };
                imSetupRead.SetBindingsFor("SetsAndActionsEnabled");
                content.Children.Add(imSetupRead);

                var resetEventsRead = new TrnEntry
                {
                    IsReadOnly = true,
                    IsHeaderVisible = false,
                };
                resetEventsRead.SetBindingsFor("MetrologicalEventLogResetEnabled");
                content.Children.Add(resetEventsRead);

                var changeEventsRead = new TrnEntry
                {
                    IsReadOnly = true,
                    IsHeaderVisible = false,
                };
                changeEventsRead.SetBindingsFor("MetrologicalRelevantItemsChangesEnabled");
                content.Children.Add(changeEventsRead);

                var valveRead = new TrnEntry
                {
                    IsReadOnly = true,
                    IsHeaderVisible = false,
                };
                valveRead.SetBindingsFor("ValveManagementEnabled");
                content.Children.Add(valveRead);

                var batteryRead = new TrnEntry
                {
                    IsReadOnly = true,
                    IsHeaderVisible = false,
                };
                batteryRead.SetBindingsFor("BatteryChangeEnabled");
                content.Children.Add(batteryRead);

                var clockRead = new TrnEntry
                {
                    IsReadOnly = true,
                    IsHeaderVisible = false,
                };
                clockRead.SetBindingsFor("ClockSynchronizationEnabled");
                content.Children.Add(clockRead);

                var databaseResetRead = new TrnEntry
                {
                    IsReadOnly = true,
                    IsHeaderVisible = false
                };
                databaseResetRead.SetBindingsFor("DatabaseResetEnabled");
                content.Children.Add(databaseResetRead);

                var pm1ChangeRead = new TrnEntry
                {
                    IsReadOnly = true,
                    IsHeaderVisible = false,
                };
                pm1ChangeRead.SetBindingsFor("PM1SetsAndActionsEnabled");
                content.Children.Add(pm1ChangeRead);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsDeviceStatusSupported(model)
                || UIDeviceRules.IsMetrologicalEventDownloadableRecordsSupported(model)
                || UIDeviceRules.IsNonMetrologicalEventDownloadableRecordsSupported(model)
                || UIDeviceRules.IsNonMetrologicalEventDownloadRecordsSupported(model)
                || UIDeviceRules.IsAlarmEventDownloadableRecordsSupported(model)
                || UIDeviceRules.IsCurrentDiagnosticUnitsMeterSupported(model)
                || UIDeviceRules.IsCurrentDiagnosticCTRSupported(model)
                || UIDeviceRules.IsCurrentDiagnosticFiorentiniSsmIcon250LteMeterSupported(model)
                || UIDeviceRules.IsIMSetupSupported(model);
        }
    }
}
