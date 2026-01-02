using System;
using System.Globalization;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Values.Water.Fiorentini.SSMAquo;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.ViewModels.Devices.Water.Configurator
{
    public class WaterDiagnosticViewModel : DeviceMainContentViewModel
    {
        public WaterDiagnosticViewModel(ITrnNavigationService navigationService,
                                        ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            LdnUIBoard = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(LdnUIBoard)));
            DN = new DeviceDefaultBehavior(new TMDeviceValue<short>(nameof(DN)));
            FLOW = new DeviceDefaultBehavior(new TMDeviceValue<ushort>(nameof(FLOW)));

            InstantaneousFlowWater = new DeviceDefaultBehavior(new TMDeviceValue<ushort>(nameof(InstantaneousFlowWater)));
            AirTemperature = new DeviceDefaultBehavior(new TMDeviceValue<int>(nameof(AirTemperature)));
            WaterTemperature = new DeviceDefaultBehavior(new TMDeviceValue<int>(nameof(WaterTemperature)));
            IstantaneousTotalizerWater = new DeviceDefaultBehavior(new TMDeviceValue<uint>(nameof(IstantaneousTotalizerWater)));
            InverseFlowTotalizerWater = new DeviceDefaultBehavior(new TMDeviceValue<uint>(nameof(InverseFlowTotalizerWater)));

            GmtOffset = new DeviceDefaultBehavior(new TMDeviceValue<short>(nameof(GmtOffset)));
            DstOffset = new DeviceDefaultBehavior(new TMDeviceValue<byte>(nameof(DstOffset)));

            LeakageEventStartDateWater = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(LeakageEventStartDateWater)));
            LeakageEventEndDateWater = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(LeakageEventEndDateWater)));
            LeakageThreshlodWater = new DeviceDefaultBehavior(new TMDeviceValue<byte>(nameof(LeakageThreshlodWater)));

            BurstEventStartDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(BurstEventStartDate)));
            BurstEventEndDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(BurstEventEndDate)));

            OverflowEventStartDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(OverflowEventStartDate)));
            OverflowEventEndDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(OverflowEventEndDate)));

            InverseFluxEventStartDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(InverseFluxEventStartDate)));
            InverseFluxEventEndDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(InverseFluxEventEndDate)));
            InverseFluxThreshlod = new DeviceDefaultBehavior(new TMDeviceValue<byte>(nameof(InverseFluxThreshlod)));

            BatteryEventStartDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(BatteryEventStartDate)));
            TamperingEventStartDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(TamperingEventStartDate)));
            TamperingEventEndDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(TamperingEventEndDate)));

            IceEventStartDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(IceEventStartDate)));

            ReverseInstallationEventStartDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(ReverseInstallationEventStartDate)));
            ReverseInstallationEventEndDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(ReverseInstallationEventEndDate)));

            ZeroConsumptionEventEndDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(ZeroConsumptionEventEndDate)));
            ZeroConsumptionEventStartDate = new DeviceDefaultBehavior(new TMDeviceValue<DateTime?>(nameof(ZeroConsumptionEventStartDate)));

            DisplayDataVisualization = new DeviceDefaultBehavior(new TMDeviceValue<bool>(nameof(DisplayDataVisualization)));

            ValveAllowedDailyConsumption = new DeviceDefaultBehavior(new TMDeviceValue<sbyte>(nameof(ValveAllowedDailyConsumption)));
            ValveLimitationDaysRemaining = new DeviceDefaultBehavior(new TMDeviceValue<sbyte>(nameof(ValveLimitationDaysRemaining)));
            ValveCurrentStatus = new DeviceDefaultBehavior(new TMDeviceValue<FiorentiniSsmAquoValveStatus>(nameof(ValveCurrentStatus)));

            CurrentDiagnosticsValueLeak = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(CurrentDiagnosticsValueLeak)));
            CurrentDiagnosticsValueBurst = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(CurrentDiagnosticsValueBurst)));
            CurrentDiagnosticsValueOverflow = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(CurrentDiagnosticsValueOverflow)));
            CurrentDiagnosticsValueInverseFlux = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(CurrentDiagnosticsValueInverseFlux)));
            CurrentDiagnosticsValueReverseFlow = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(CurrentDiagnosticsValueReverseFlow)));
            CurrentDiagnosticsValueMBComm = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(CurrentDiagnosticsValueMBComm)));
            CurrentDiagnosticsValueIceError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(CurrentDiagnosticsValueIceError)));
            CurrentDiagnosticsValueNoWaterError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(CurrentDiagnosticsValueNoWaterError)));

            LoRaRssi = new DeviceDefaultBehavior(new TMDeviceValue<byte>(nameof(LoRaRssi)));
            LoRaSpreadingFactor = new DeviceDefaultBehavior(new TMDeviceValue<byte>(nameof(LoRaSpreadingFactor)));
        }

        protected override async Task BindAsync()
        {
            await Task.CompletedTask;

            UnitOfWork.Logger.WriteTrace(nameof(BindAsync), TMLogTag.Binding);

            base.BindDeviceModel();

            base.BindSerialNumber();

            base.BindFirmwareVersion();

            base.BindLocalTime();

            BindLdn();

            BindRangeAndQ3();

            BindMeasures();

            BindLeakage();

            BindOffset();

            BindBurstEvent();

            BindOverflow();

            BindInverseFlux();

            BindBattery();

            BindTamperingEvent();

            BindIceEvent();

            BindReverseInstallationEvent();

            BindZeroConsumptionEvent();

            BindDisplayDataVisualization();

            BindValve();

            BindCurrentDiagnostics();

            BindRadioModules();

            base.SendEvent();
        }

        private void BindRadioModules()
        {
            LoRaRssi.Property.Acquire(Device.Water.LoRaRssi);
            LoRaRssi.Description = Device.Water.LoRaRssi.IsValid ? Device.Water.LoRaRssi.Value.FormatAsUINumeric() : null;
            LoRaRssi.Update();

            LoRaSpreadingFactor.Property.Acquire(Device.Water.LoRaSpreadingFactor);
            LoRaSpreadingFactor.Description = Device.Water.LoRaSpreadingFactor.IsValid ? Device.Water.LoRaSpreadingFactor.Value.FormatAsUINumeric() : null;
            LoRaSpreadingFactor.Update();
        }

        protected virtual void BindTamperingEvent()
        {
            TamperingEventStartDate.Property.Acquire(Device.Water.TamperingEventStartDate);
            TamperingEventStartDate.Description = Device.Water.TamperingEventStartDate.IsValid ? Device.Water.TamperingEventStartDate.Value.FormatAsUIDate() : null;
            TamperingEventStartDate.Update();

            TamperingEventEndDate.Property.Acquire(Device.Water.TamperingEventEndDate);
            TamperingEventEndDate.Description = Device.Water.TamperingEventEndDate.IsValid ? Device.Water.TamperingEventEndDate.Value.FormatAsUIDate() : null;
            TamperingEventEndDate.Update();
        }

        protected virtual void BindIceEvent()
        {
            IceEventStartDate.Property.Acquire(Device.Water.IceEventStartDate);
            IceEventStartDate.Description = Device.Water.IceEventStartDate.IsValid ? Device.Water.IceEventStartDate.Value.FormatAsUIDate() : null;
            IceEventStartDate.Update();
        }

        protected virtual void BindReverseInstallationEvent()
        {
            ReverseInstallationEventStartDate.Property.Acquire(Device.Water.ReverseInstallationEventStartDate);
            ReverseInstallationEventStartDate.Description = Device.Water.ReverseInstallationEventStartDate.IsValid ? Device.Water.ReverseInstallationEventStartDate.Value.FormatAsUIDate() : null;
            ReverseInstallationEventStartDate.Update();

            ReverseInstallationEventEndDate.Property.Acquire(Device.Water.ReverseInstallationEventEndDate);
            ReverseInstallationEventEndDate.Description = Device.Water.ReverseInstallationEventEndDate.IsValid ? Device.Water.ReverseInstallationEventEndDate.Value.FormatAsUIDate() : null;
            ReverseInstallationEventEndDate.Update();
        }

        protected virtual void BindZeroConsumptionEvent()
        {
            ZeroConsumptionEventStartDate.Property.Acquire(Device.Water.ZeroConsumptionEventStartDate);
            ZeroConsumptionEventStartDate.Description = Device.Water.ZeroConsumptionEventStartDate.IsValid ? Device.Water.ZeroConsumptionEventStartDate.Value.FormatAsUIDate() : null;
            ZeroConsumptionEventStartDate.Update();

            ZeroConsumptionEventEndDate.Property.Acquire(Device.Water.ZeroConsumptionEventEndDate);
            ZeroConsumptionEventEndDate.Description = Device.Water.ZeroConsumptionEventEndDate.IsValid ? Device.Water.ZeroConsumptionEventEndDate.Value.FormatAsUIDate() : null;
            ZeroConsumptionEventEndDate.Update();
        }

        protected virtual void BindDisplayDataVisualization()
        {
            DisplayDataVisualization.Property.Acquire(Device.Water.DisplayDataVisualization);
            DisplayDataVisualization.Description = Device.Water.DisplayDataVisualization.IsValid ?
                Device.Water.DisplayDataVisualization.Value.FormatAsLocalizedFlag() : null;
            DisplayDataVisualization.Update();
        }

        protected virtual void BindBattery()
        {
            BatteryEventStartDate.Property.Acquire(Device.Water.BatteryEventStartDate);
            BatteryEventStartDate.Description = Device.Water.BatteryEventStartDate.IsValid ? Device.Water.BatteryEventStartDate.Value.FormatAsUIDate() : null;
            BatteryEventStartDate.Update();
        }

        protected virtual void BindBurstEvent()
        {
            BurstEventStartDate.Property.Acquire(Device.Water.BurstEventStartDate);
            BurstEventStartDate.Description = Device.Water.BurstEventStartDate.IsValid ? Device.Water.BurstEventStartDate.Value.FormatAsUIDate() : null;
            BurstEventStartDate.Update();

            BurstEventEndDate.Property.Acquire(Device.Water.BurstEventEndDate);
            BurstEventEndDate.Description = Device.Water.BurstEventEndDate.IsValid ? Device.Water.BurstEventEndDate.Value.FormatAsUIDate() : null;
            BurstEventEndDate.Update();
        }

        protected virtual void BindOverflow()
        {
            OverflowEventStartDate.Property.Acquire(Device.Water.OverflowEventStartDate);
            OverflowEventStartDate.Description = Device.Water.OverflowEventStartDate.IsValid ? Device.Water.OverflowEventStartDate.Value.FormatAsUIDate() : null;
            OverflowEventStartDate.Update();

            OverflowEventEndDate.Property.Acquire(Device.Water.OverflowEventEndDate);
            OverflowEventEndDate.Description = Device.Water.OverflowEventEndDate.IsValid ? Device.Water.OverflowEventEndDate.Value.FormatAsUIDate() : null;
            OverflowEventEndDate.Update();
        }

        protected virtual void BindInverseFlux()
        {
            InverseFluxEventStartDate.Property.Acquire(Device.Water.InverseFluxEventStartDate);
            InverseFluxEventStartDate.Description = Device.Water.InverseFluxEventStartDate.IsValid ? Device.Water.InverseFluxEventStartDate.Value.FormatAsUIDate() : null;
            InverseFluxEventStartDate.Update();

            InverseFluxEventEndDate.Property.Acquire(Device.Water.InverseFluxEventEndDate);
            InverseFluxEventEndDate.Description = Device.Water.InverseFluxEventEndDate.IsValid ? Device.Water.InverseFluxEventEndDate.Value.FormatAsUIDate() : null;
            InverseFluxEventEndDate.Update();

            InverseFluxThreshlod.Property.Acquire(Device.Water.InverseFluxThreshold);
            InverseFluxThreshlod.Description = Device.Water.InverseFluxThreshold.IsValid ? Device.Water.InverseFluxThreshold.Value.ToString(CultureInfo.InvariantCulture) : null;
            InverseFluxThreshlod.Update();
        }

        protected virtual void BindLdn()
        {
            LdnUIBoard.Property.Acquire(Device.LdnUIBoard);
            LdnUIBoard.Property.IsExpected = !IsIntegrationMode;
            LdnUIBoard.Description = Device.LdnUIBoard.Value;
            LdnUIBoard.Update();
        }

        protected virtual void BindRangeAndQ3()
        {
            DN.Property.Acquire(Device.Water.Range);
            DN.Description = Device.Water.Range.IsValid ? Device.Water.Range.Value.FormatAsUINumeric() : null;
            DN.Update();

            FLOW.Property.Acquire(Device.Water.Q3);
            FLOW.Description = Device.Water.Q3.IsValid ? Device.Water.Q3.Value.FormatAsUINumeric() : null;
            FLOW.Update();
        }

        protected virtual void BindMeasures()
        {
            InstantaneousFlowWater.Property.Acquire(Device.Water.InstantaneousFlow);
            InstantaneousFlowWater.Description = Device.Water.InstantaneousFlow.IsValid ? Device.Water.InstantaneousFlow.Value.FormatAsUINumeric() : null;
            InstantaneousFlowWater.Update();

            AirTemperature.Property.Acquire(Device.Water.AirTemperature);
            AirTemperature.Description = Device.Water.AirTemperature.IsValid ? Device.Water.AirTemperature.Value.FormatAsUINumeric() : null;
            AirTemperature.Update();

            WaterTemperature.Property.Acquire(Device.Water.WaterTemperature);
            WaterTemperature.Description = Device.Water.WaterTemperature.IsValid ? Device.Water.WaterTemperature.Value.FormatAsUINumeric() : null;
            WaterTemperature.Update();

            IstantaneousTotalizerWater.Property.Acquire(Device.Water.IstantaneousTotalizer);
            IstantaneousTotalizerWater.Description = Device.Water.IstantaneousTotalizer.IsValid ? Device.Water.IstantaneousTotalizer.Value.FormatAsUINumeric() : null;
            IstantaneousTotalizerWater.Update();

            InverseFlowTotalizerWater.Property.Acquire(Device.Water.InverseFlowTotalizer);
            InverseFlowTotalizerWater.Description = Device.Water.InverseFlowTotalizer.IsValid ? Device.Water.InverseFlowTotalizer.Value.FormatAsUINumeric() : null;
            InverseFlowTotalizerWater.Update();
        }

        protected virtual void BindOffset()
        {
            GmtOffset.Property.Acquire(Device.Water.GmtOffset);
            GmtOffset.Description = Device.Water.GmtOffset.IsValid ? Device.Water.GmtOffset.Value.FormatAsUINumeric() : null;
            GmtOffset.Update();

            DstOffset.Property.Acquire(Device.Water.DstOffset);
            DstOffset.Description = Device.Water.DstOffset.IsValid ? Device.Water.DstOffset.Value.FormatAsUINumeric() : null;
            DstOffset.Update();
        }

        protected virtual void BindLeakage()
        {
            LeakageEventStartDateWater.Property.Acquire(Device.Water.LeakageEventStartDate);
            LeakageEventStartDateWater.Description = Device.Water.LeakageEventStartDate.IsValid ? Device.Water.LeakageEventStartDate.Value.FormatAsUIDate() : null;
            LeakageEventStartDateWater.Update();

            LeakageEventEndDateWater.Property.Acquire(Device.Water.LeakageEventEndDate);
            LeakageEventEndDateWater.Description = Device.Water.LeakageEventEndDate.IsValid ? Device.Water.LeakageEventEndDate.Value.FormatAsUIDate() : null;
            LeakageEventEndDateWater.Update();

            LeakageThreshlodWater.Property.Acquire(Device.Water.LeakageThreshold);
            LeakageThreshlodWater.Description = Device.Water.LeakageThreshold.IsValid ? Device.Water.LeakageThreshold.Value.ToString(CultureInfo.InvariantCulture) : null;
            LeakageThreshlodWater.Update();
        }


        protected override void BindValve()
        {
            ValveAllowedDailyConsumption.Property.Acquire(Device.Water.ValveDecalitersLimit);
            ValveAllowedDailyConsumption.Description = Device.Water.ValveDecalitersLimit.IsValid ?
                Device.Water.ValveDecalitersLimit.Value.ToString(CultureInfo.InvariantCulture) : null;
            ValveAllowedDailyConsumption.Update();

            ValveLimitationDaysRemaining.Property.Acquire(Device.Water.ValveRemainingDaysLimit);
            ValveLimitationDaysRemaining.Description = Device.Water.ValveRemainingDaysLimit.IsValid ?
                Device.Water.ValveRemainingDaysLimit.Value.ToString(CultureInfo.InvariantCulture) : null;
            ValveLimitationDaysRemaining.Update();

            ValveCurrentStatus.Property.Acquire(Device.Water.ValveCurrentStatus);
            ValveCurrentStatus.Description = Device.Water.ValveCurrentStatus.IsValid ? Device.Water.ValveCurrentStatus.Value.ToString() : null;
            ValveCurrentStatus.Update();
        }

        protected virtual void BindCurrentDiagnostics()
        {
            TammDeviceValueException exDiagnostics = Stage.Device.CurrentDiagnostics.ValueException;

            CurrentDiagnosticsValueLeak.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.Leak) ?? false, exDiagnostics);
            CurrentDiagnosticsValueLeak.Update();

            CurrentDiagnosticsValueBurst.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.Burst) ?? false, exDiagnostics);
            CurrentDiagnosticsValueBurst.Update();

            CurrentDiagnosticsValueOverflow.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.Overflow) ?? false, exDiagnostics);
            CurrentDiagnosticsValueOverflow.Update();

            CurrentDiagnosticsValueInverseFlux.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.InverseFlux) ?? false, exDiagnostics);
            CurrentDiagnosticsValueInverseFlux.Update();

            TamperingDetected.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.TamperingDetected) ?? false, exDiagnostics);
            TamperingDetected.Update();

            CurrentDiagnosticsValueReverseFlow.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ReverseFlow) ?? false, exDiagnostics);
            CurrentDiagnosticsValueReverseFlow.Update();

            CurrentDiagnosticsValueMBComm.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.MBComm) ?? false, exDiagnostics);
            CurrentDiagnosticsValueMBComm.Update();

            BatteryLevelLessThan10Percent.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent) ?? false, exDiagnostics);
            BatteryLevelLessThan10Percent.Update();

            CurrentDiagnosticsValueIceError.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.IceError) ?? false, exDiagnostics);
            CurrentDiagnosticsValueIceError.Update();

            CurrentDiagnosticsValueNoWaterError.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.NoWaterError) ?? false, exDiagnostics);
            CurrentDiagnosticsValueNoWaterError.Update();

            NoCurrentDiagnosticsIssues.Property.SetValue(this.AreNoCurrentDiagnosticsIssuesForWater(), exDiagnostics);
            NoCurrentDiagnosticsIssues.Description = Device.CurrentDiagnostics.IsValid && NoCurrentDiagnosticsIssues.Property.Value ? "CurrentDiagnosticNoIssuesDetected".GetClientResource() : null;
            NoCurrentDiagnosticsIssues.Update();

        }

        public bool AreNoCurrentDiagnosticsIssuesForWater()
        {
            bool anyIssue = false;

            anyIssue |= CurrentDiagnosticsValueLeak.Property.Value;
            anyIssue |= CurrentDiagnosticsValueBurst.Property.Value;
            anyIssue |= CurrentDiagnosticsValueOverflow.Property.Value;
            anyIssue |= CurrentDiagnosticsValueInverseFlux.Property.Value;
            anyIssue |= TamperingDetected.Property.Value;
            anyIssue |= CurrentDiagnosticsValueReverseFlow.Property.Value;
            anyIssue |= BatteryLevelLessThan10Percent.Property.Value;
            anyIssue |= CurrentDiagnosticsValueMBComm.Property.Value;
            anyIssue |= CurrentDiagnosticsValueIceError.Property.Value;
            anyIssue |= CurrentDiagnosticsValueNoWaterError.Property.Value;

            return !anyIssue;
        }

        private string GetHeaderDescriptionFromUnitMeasureWithMask(IValueInfo vi, string unitMeasureMask)
        {
            string unitMeasureDescription = ClientResources.GetLocalizedDBDescription(vi.UnitMeasure);
            string headerDescription = string.Format(unitMeasureMask.GetClientResource(), unitMeasureDescription);
            return headerDescription;
        }

        public DeviceDefaultBehavior LdnUIBoard { get; set; }

        public DeviceDefaultBehavior DN { get; set; }

        public DeviceDefaultBehavior FLOW { get; set; }

        public DeviceDefaultBehavior InstantaneousFlowWater { get; set; }

        public DeviceDefaultBehavior AirTemperature { get; set; }

        public DeviceDefaultBehavior WaterTemperature { get; set; }

        public DeviceDefaultBehavior IstantaneousTotalizerWater { get; set; }

        public DeviceDefaultBehavior InverseFlowTotalizerWater { get; set; }

        public DeviceDefaultBehavior GmtOffset { get; set; }

        public DeviceDefaultBehavior DstOffset { get; set; }

        public DeviceDefaultBehavior LeakageEventStartDateWater { get; set; }

        public DeviceDefaultBehavior LeakageEventEndDateWater { get; set; }

        public DeviceDefaultBehavior LeakageThreshlodWater { get; set; }

        public DeviceDefaultBehavior BurstEventStartDate { get; set; }

        public DeviceDefaultBehavior BurstEventEndDate { get; set; }

        public DeviceDefaultBehavior OverflowEventStartDate { get; set; }

        public DeviceDefaultBehavior OverflowEventEndDate { get; set; }

        public DeviceDefaultBehavior InverseFluxEventStartDate { get; set; }

        public DeviceDefaultBehavior InverseFluxEventEndDate { get; set; }

        public DeviceDefaultBehavior InverseFluxThreshlod { get; set; }

        public DeviceDefaultBehavior BatteryEventStartDate { get; set; }

        public DeviceDefaultBehavior TamperingEventStartDate { get; set; }

        public DeviceDefaultBehavior TamperingEventEndDate { get; set; }

        public DeviceDefaultBehavior IceEventStartDate { get; set; }

        public DeviceDefaultBehavior ReverseInstallationEventStartDate { get; set; }

        public DeviceDefaultBehavior ReverseInstallationEventEndDate { get; set; }

        public DeviceDefaultBehavior ZeroConsumptionEventStartDate { get; set; }

        public DeviceDefaultBehavior ZeroConsumptionEventEndDate { get; set; }

        public DeviceDefaultBehavior DisplayDataVisualization { get; set; }

        public DeviceDefaultBehavior ValveAllowedDailyConsumption { get; set; }

        public DeviceDefaultBehavior ValveLimitationDaysRemaining { get; set; }

        public DeviceDefaultBehavior ValveCurrentStatus { get; set; }

        public CurrentDiagnosticsFlagBehavior CurrentDiagnosticsValueLeak { get; set; }

        public CurrentDiagnosticsFlagBehavior CurrentDiagnosticsValueBurst { get; set; }

        public CurrentDiagnosticsFlagBehavior CurrentDiagnosticsValueOverflow { get; set; }

        public CurrentDiagnosticsFlagBehavior CurrentDiagnosticsValueInverseFlux { get; set; }

        public CurrentDiagnosticsFlagBehavior CurrentDiagnosticsValueReverseFlow { get; set; }

        public CurrentDiagnosticsFlagBehavior CurrentDiagnosticsValueMBComm { get; set; }

        public CurrentDiagnosticsFlagBehavior CurrentDiagnosticsValueIceError { get; set; }

        public CurrentDiagnosticsFlagBehavior CurrentDiagnosticsValueNoWaterError { get; set; }

        public DeviceDefaultBehavior LoRaRssi { get; set; }

        public DeviceDefaultBehavior LoRaSpreadingFactor { get; set; }
    }
}