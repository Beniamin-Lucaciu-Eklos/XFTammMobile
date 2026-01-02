using System;
using System.Collections;
using System.Collections.Generic;
using TammMobile.Core.Devices.Values.Water.Fiorentini.SSMAquo;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices.Values.Water
{
    public class WaterDeviceValues : ITrnAcquireService<WaterDeviceValues>, ITrnClearService<WaterDeviceValues>
    {
        protected readonly List<IDeviceValue> _values = new List<IDeviceValue>();

        public WaterDeviceValues()
        {
            Initialize();
        }

        public void Initialize()
        {
            Range = AddDeviceValue<short>(nameof(Range));
            Q3 = AddDeviceValue<ushort>(nameof(Q3));

            InstantaneousFlow = AddDeviceValue<ushort>(nameof(InstantaneousFlow));

            AirTemperature = AddDeviceValue<int>(nameof(AirTemperature));
            WaterTemperature = AddDeviceValue<int>(nameof(WaterTemperature));

            IstantaneousTotalizer = AddDeviceValue<uint>(nameof(IstantaneousTotalizer));
            InverseFlowTotalizer = AddDeviceValue<uint>(nameof(InverseFlowTotalizer));

            NbiotClock = AddDeviceValue<byte[]>(nameof(NbiotClock));
            GmtOffset = AddDeviceValue<short>(nameof(GmtOffset));
            DstOffset = AddDeviceValue<byte>(nameof(DstOffset));

            FiorentiniSsmAquoEventsFlagsVector = AddDeviceValue<BitArray>(nameof(FiorentiniSsmAquoEventsFlagsVector));
            BurstEventStartDate = AddDeviceValue<DateTime?>(nameof(BurstEventStartDate));
            BurstEventEndDate = AddDeviceValue<DateTime?>(nameof(BurstEventEndDate));

            IceEventStartDate = AddDeviceValue<DateTime?>(nameof(IceEventStartDate));
            IceEventEndDate = AddDeviceValue<DateTime?>(nameof(IceEventEndDate));

            InverseFluxEventStartDate = AddDeviceValue<DateTime?>(nameof(InverseFluxEventStartDate));
            InverseFluxEventEndDate = AddDeviceValue<DateTime?>(nameof(InverseFluxEventEndDate));

            LeakageEventStartDate = AddDeviceValue<DateTime?>(nameof(LeakageEventStartDate));
            LeakageEventEndDate = AddDeviceValue<DateTime?>(nameof(LeakageEventEndDate));

            OverflowEventStartDate = AddDeviceValue<DateTime?>(nameof(OverflowEventStartDate));
            OverflowEventEndDate = AddDeviceValue<DateTime?>(nameof(OverflowEventEndDate));

            BatteryEventStartDate = AddDeviceValue<DateTime?>(nameof(BatteryEventStartDate));

            TamperingEventStartDate = AddDeviceValue<DateTime?>(nameof(TamperingEventStartDate));
            TamperingEventEndDate = AddDeviceValue<DateTime?>(nameof(TamperingEventEndDate));

            ReverseInstallationEventStartDate = AddDeviceValue<DateTime?>(nameof(ReverseInstallationEventStartDate));
            ReverseInstallationEventEndDate = AddDeviceValue<DateTime?>(nameof(ReverseInstallationEventEndDate));

            ZeroConsumptionEventStartDate = AddDeviceValue<DateTime?>(nameof(ZeroConsumptionEventStartDate));
            ZeroConsumptionEventEndDate = AddDeviceValue<DateTime?>(nameof(ZeroConsumptionEventEndDate));

            InverseFluxThreshold = AddDeviceValue<byte>(nameof(InverseFluxThreshold));
            LeakageThreshold = AddDeviceValue<byte>(nameof(LeakageThreshold));
            FreezingThreshold = AddDeviceValue<byte>(nameof(FreezingThreshold));

            NightConsumptionThreshold = AddDeviceValue<byte>(nameof(NightConsumptionThreshold));
            NightConsumptionStartHour = AddDeviceValue<byte>(nameof(NightConsumptionStartHour));
            NightConsumptionEndHour = AddDeviceValue<byte>(nameof(NightConsumptionEndHour));
            NightConsumptionRemainingDaysOfLimitation = AddDeviceValue<byte>(nameof(NightConsumptionRemainingDaysOfLimitation));

            HourlyConsumptionThreshold = AddDeviceValue<ushort>(nameof(HourlyConsumptionThreshold));
            ZeroConsumptionThreshold = AddDeviceValue<ushort>(nameof(ZeroConsumptionThreshold));
            ZeroConsumptionDays = AddDeviceValue<ushort>(nameof(ZeroConsumptionDays));

            ValveCurrentStatus = AddDeviceValue<FiorentiniSsmAquoValveStatus>(nameof(ValveCurrentStatus));
            
            ValveDecalitersLimit = AddDeviceValue<sbyte>(nameof(ValveDecalitersLimit));
            ValveRemainingDaysLimit = AddDeviceValue<sbyte>(nameof(ValveRemainingDaysLimit));
            
            DisplayDataVisualization = AddDeviceValue<bool>(nameof(DisplayDataVisualization));

            WMbusRadioModuleEnabled = AddDeviceValue<bool>(nameof(WMbusRadioModuleEnabled));
            WMBusMonthsOfTransmission = AddDeviceValue<List<bool>>(nameof(WMBusMonthsOfTransmission));
            WMBusDaysOfTransmission = AddDeviceValue<List<bool>>(nameof(WMBusDaysOfTransmission));
            WMBusTransmissionInterval = AddDeviceValue<ushort>(nameof(WMBusTransmissionInterval));
            WMBusTransmissionStartHour = AddDeviceValue<byte>(nameof(WMBusTransmissionStartHour));
            WMBusTransmissionEndHour = AddDeviceValue<byte>(nameof(WMBusTransmissionEndHour));

            LoRaRadioModuleEnabled = AddDeviceValue<bool>(nameof(LoRaRadioModuleEnabled));
            LoraHourlyDataTransmissionEnabled = AddDeviceValue<bool>(nameof(LoraHourlyDataTransmissionEnabled));
            LoraSpreadingFactorEnabled = AddDeviceValue<bool>(nameof(LoraSpreadingFactorEnabled));
            LoraDailyTransmission = AddDeviceValue<int>(nameof(LoraDailyTransmission));

            NBIoTCommunicationEnabled = AddDeviceValue<bool>(nameof(NBIoTCommunicationEnabled));
            NBIoTConfig = AddDeviceValue<byte[]>(nameof(NBIoTConfig));

            LoRaRssi = AddDeviceValue<byte>(nameof(LoRaRssi));
            LoRaSpreadingFactor = AddDeviceValue<byte>(nameof(LoRaSpreadingFactor));
        }

        public WaterDeviceValues Acquire(WaterDeviceValues other)
        {
            Range.Acquire(other.Range);
            Q3.Acquire(other.Q3);

            InstantaneousFlow.Acquire(other.InstantaneousFlow);

            AirTemperature.Acquire(other.AirTemperature);
            WaterTemperature.Acquire(other.WaterTemperature);

            IstantaneousTotalizer.Acquire(other.IstantaneousTotalizer);
            InverseFlowTotalizer.Acquire(other.InverseFlowTotalizer);

            NbiotClock.Acquire(other.NbiotClock);
            GmtOffset.Acquire(other.GmtOffset);
            DstOffset.Acquire(other.DstOffset);

            FiorentiniSsmAquoEventsFlagsVector.Acquire(other.FiorentiniSsmAquoEventsFlagsVector);
            BurstEventStartDate.Acquire(other.BurstEventStartDate);
            BurstEventEndDate.Acquire(other.BurstEventEndDate);
            IceEventStartDate.Acquire(other.IceEventStartDate);
            IceEventEndDate.Acquire(other.IceEventEndDate);

            InverseFluxEventStartDate.Acquire(other.InverseFluxEventStartDate);
            InverseFluxEventEndDate.Acquire(other.InverseFluxEventEndDate);

            OverflowEventStartDate.Acquire(other.OverflowEventStartDate);
            OverflowEventEndDate.Acquire(other.OverflowEventEndDate);

            BatteryEventStartDate.Acquire(other.BatteryEventStartDate);

            TamperingEventStartDate.Acquire(other.TamperingEventStartDate);
            TamperingEventEndDate.Acquire(other.TamperingEventEndDate);

            ZeroConsumptionEventStartDate.Acquire(other.ZeroConsumptionEventStartDate);
            ZeroConsumptionEventEndDate.Acquire(other.ZeroConsumptionEventEndDate);

            ReverseInstallationEventStartDate.Acquire(other.ReverseInstallationEventStartDate);
            ReverseInstallationEventEndDate.Acquire(other.ReverseInstallationEventEndDate);

            InverseFluxThreshold.Acquire(other.InverseFluxThreshold);
            LeakageThreshold.Acquire(other.LeakageThreshold);
            FreezingThreshold.Acquire(other.FreezingThreshold);

            NightConsumptionThreshold.Acquire(other.NightConsumptionThreshold);
            NightConsumptionStartHour.Acquire(other.NightConsumptionStartHour);
            NightConsumptionEndHour.Acquire(other.NightConsumptionEndHour);
            NightConsumptionRemainingDaysOfLimitation.Acquire(other.NightConsumptionRemainingDaysOfLimitation);

            HourlyConsumptionThreshold.Acquire(other.HourlyConsumptionThreshold);
            ZeroConsumptionThreshold.Acquire(other.ZeroConsumptionThreshold);
            ZeroConsumptionDays.Acquire(other.ZeroConsumptionDays);

            ValveCurrentStatus.Acquire(other.ValveCurrentStatus);
            ValveDecalitersLimit.Acquire(other.ValveDecalitersLimit);
            ValveRemainingDaysLimit.Acquire(other.ValveRemainingDaysLimit);
            DisplayDataVisualization.Acquire(other.DisplayDataVisualization);

            WMbusRadioModuleEnabled.Acquire(other.WMbusRadioModuleEnabled);
            WMBusMonthsOfTransmission.Acquire(other.WMBusMonthsOfTransmission);
            WMBusDaysOfTransmission.Acquire(other.WMBusDaysOfTransmission);
            WMBusTransmissionInterval.Acquire(other.WMBusTransmissionInterval);
            WMBusTransmissionStartHour.Acquire(other.WMBusTransmissionStartHour);
            WMBusTransmissionEndHour.Acquire(other.WMBusTransmissionEndHour);

            LoRaRadioModuleEnabled.Acquire(other.LoRaRadioModuleEnabled);
            LoraHourlyDataTransmissionEnabled.Acquire(other.LoraHourlyDataTransmissionEnabled);
            LoraSpreadingFactorEnabled.Acquire(other.LoraSpreadingFactorEnabled);
            LoraDailyTransmission.Acquire(other.LoraDailyTransmission);

            NBIoTCommunicationEnabled.Acquire(other.NBIoTCommunicationEnabled);
            NBIoTConfig.Acquire(other.NBIoTConfig);

            LeakageEventEndDate.Acquire(other.LeakageEventEndDate);
            LeakageEventStartDate.Acquire(other.LeakageEventStartDate);

            LoRaRssi.Acquire(other.LoRaRssi);
            LoRaSpreadingFactor.Acquire(other.LoRaSpreadingFactor);

            return this;
        }

        public WaterDeviceValues Clear()
        {
            //TMBL TODO: clear this
            return this;
        }

        public IDeviceValue<T> AddDeviceValue<T>(string propertyName)
        {
            IDeviceValue<T> dv = _values.AddDeviceValue<T>(propertyName);
            return dv;
        }

        public IDeviceValue<short> Range { get; protected set; }
        public IDeviceValue<ushort> Q3 { get; protected set; }

        public IDeviceValue<ushort> InstantaneousFlow { get; protected set; }
        public IDeviceValue<int> AirTemperature { get; protected set; }
        public IDeviceValue<int> WaterTemperature { get; protected set; }
        public IDeviceValue<uint> IstantaneousTotalizer { get; protected set; }
        public IDeviceValue<uint> InverseFlowTotalizer { get; protected set; }

        public IDeviceValue<byte[]> NbiotClock { get; protected set; }
        public IDeviceValue<short> GmtOffset { get; protected set; }
        public IDeviceValue<byte> DstOffset { get; protected set; }

        public IDeviceValue<BitArray> FiorentiniSsmAquoEventsFlagsVector { get; protected set; }

        public IDeviceValue<DateTime?> BurstEventStartDate { get; protected set; }
        public IDeviceValue<DateTime?> BurstEventEndDate { get; protected set; }

        public IDeviceValue<DateTime?> IceEventStartDate { get; protected set; }
        public IDeviceValue<DateTime?> IceEventEndDate { get; protected set; }

        public IDeviceValue<DateTime?> InverseFluxEventStartDate { get; protected set; }
        public IDeviceValue<DateTime?> InverseFluxEventEndDate { get; protected set; }

        public IDeviceValue<DateTime?> LeakageEventStartDate { get; protected set; }
        public IDeviceValue<DateTime?> LeakageEventEndDate { get; protected set; }

        public IDeviceValue<DateTime?> OverflowEventStartDate { get; protected set; }
        public IDeviceValue<DateTime?> OverflowEventEndDate { get; protected set; }

        public IDeviceValue<DateTime?> BatteryEventStartDate { get; protected set; }

        public IDeviceValue<DateTime?> TamperingEventStartDate { get; protected set; }
        public IDeviceValue<DateTime?> TamperingEventEndDate { get; protected set; }

        public IDeviceValue<DateTime?> ZeroConsumptionEventStartDate { get; protected set; }
        public IDeviceValue<DateTime?> ZeroConsumptionEventEndDate { get; protected set; }

        public IDeviceValue<DateTime?> ReverseInstallationEventStartDate { get; protected set; }
        public IDeviceValue<DateTime?> ReverseInstallationEventEndDate { get; protected set; }

        public IDeviceValue<byte> InverseFluxThreshold { get; protected set; }

        public IDeviceValue<byte> LeakageThreshold { get; protected set; }

        public IDeviceValue<byte> FreezingThreshold { get; protected set; }

        public IDeviceValue<byte> NightConsumptionThreshold { get; protected set; }

        public IDeviceValue<byte> NightConsumptionStartHour { get; protected set; }

        public IDeviceValue<byte> NightConsumptionEndHour { get; protected set; }

        public IDeviceValue<byte> NightConsumptionRemainingDaysOfLimitation { get; protected set; }

        public IDeviceValue<ushort> HourlyConsumptionThreshold { get; protected set; }
        
        public IDeviceValue<ushort> ZeroConsumptionThreshold { get; protected set; }

        public IDeviceValue<ushort> ZeroConsumptionDays { get; protected set; }

        public IDeviceValue<FiorentiniSsmAquoValveStatus> ValveCurrentStatus { get; protected set; }

        public IDeviceValue<sbyte> ValveDecalitersLimit { get; protected set; }

        public IDeviceValue<sbyte> ValveRemainingDaysLimit { get; protected set; }

        public IDeviceValue<bool> DisplayDataVisualization { get; protected set; }

        public IDeviceValue<bool> WMbusRadioModuleEnabled { get; protected set; }

        public IDeviceValue<List<bool>> WMBusMonthsOfTransmission { get; protected set; }

        public IDeviceValue<List<bool>> WMBusDaysOfTransmission { get; protected set; }

        public IDeviceValue<ushort> WMBusTransmissionInterval { get; protected set; }

        public IDeviceValue<byte> WMBusTransmissionStartHour { get; protected set; }

        public IDeviceValue<byte> WMBusTransmissionEndHour { get; protected set; }

        public IDeviceValue<bool> LoRaRadioModuleEnabled { get; protected set; }

        public IDeviceValue<bool> LoraHourlyDataTransmissionEnabled { get; protected set; }

        public IDeviceValue<bool> LoraSpreadingFactorEnabled { get; protected set; }

        public IDeviceValue<int> LoraDailyTransmission { get; protected set; }

        public IDeviceValue<bool> NBIoTCommunicationEnabled { get; protected set; }

        public IDeviceValue<byte[]> NBIoTConfig { get; protected set; }

        public IDeviceValue<byte> LoRaRssi { get; protected set; }

        public IDeviceValue<byte> LoRaSpreadingFactor { get; protected set; }

    }
}
