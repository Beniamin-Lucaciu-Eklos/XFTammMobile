using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Comm.Shared.Types.Valve;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class ValveConfigurationPGVAttribute : CtrDeviceField<ParametriGestioneValvola>
    {
        private static int MustBeClosedWhenCommAbsenceForAConfigurableTime = 1 << 0;
        private static int MustBeClosedWhenTamperingAttemptsAboveThreshold = 1 << 1;
        private static int MustBeClosedWhenCriticalBatteryLevel = 1 << 2;
        private static int MustBeClosedWhenUnauthorizedBatteryChange = 1 << 3;
        private static int MustBeClosedWhenTooLongBatteryChange = 1 << 4;
        private static int MustBeClosedWhenMeasuringSystemFault = 1 << 5;
        private static int MandatoryTestOnLossInOpening = 1 << 6;
        private static int CannotBeClosedOnSpecialDays = 1 << 15;

        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV };

        public ValveConfigurationPGVAttribute(ITMDevice device)
            : base(CtrObj.PGV, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveConfigurationPGVAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            ParametriGestioneValvola Value = new ParametriGestioneValvola();
            Value.GiorniNc = value.InternalInfo.Pgv.GiorniNc;
            Value.TentFr = value.InternalInfo.Pgv.TentFr;
            Value.PercBatt = value.InternalInfo.Pgv.PercBatt;
            Value.TpsBatt = value.InternalInfo.Pgv.TpsBatt;
            Value.T = value.InternalInfo.Pgv.T;
            Value.Ql = value.InternalInfo.Pgv.Ql;
            Value.Tent = value.InternalInfo.Pgv.Tent;
            Value.TentPssw = value.InternalInfo.Pgv.TentPssw;
            int tipo = value.InternalInfo.Pgv.Tipo;
            Value.ValveConfigurationPGV = GetPGVConfigurationFromContent(tipo);
            SetValue(Value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ParametriGestioneValvola newValue = new ParametriGestioneValvola();
            short tipo = 0;
            if (valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value)
                tipo++;
            if (valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value)
                tipo = (short)(tipo + (1 << 1));
            if (valuesForWriting.ValveMustBeClosedWhenCriticalBatteryLevel.Value)
                tipo = (short)(tipo + (1 << 2));
            if (valuesForWriting.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value)
                tipo = (short)(tipo + (1 << 3));
            if (valuesForWriting.ValveMustBeClosedWhenTooLongBatteryChange.Value)
                tipo = (short)(tipo + (1 << 4));
            if (valuesForWriting.ValveMustBeClosedWhenMeasuringSystemFault.Value)
                tipo = (short)(tipo + (1 << 5));
            if (valuesForWriting.ValveMandatoryTestOnLossInOpening.Value)
                tipo = (short)(tipo + (1 << 6));
            if (valuesForWriting.ValveCannotBeClosedOnSpecialDays.Value)
                tipo = (short)(tipo + (1 << 15));
            newValue.Tipo = tipo;
            newValue.GiorniNc = valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value is not null ? valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value.Value : null;
            newValue.TentFr = valuesForWriting.ValveTamperingAttemptsThreshold.Value is not null ? valuesForWriting.ValveTamperingAttemptsThreshold.Value.Value : null;
            short valueT = (short)(valuesForWriting.LeakageTestDuration.Value is not null ? valuesForWriting.LeakageTestDuration.Value.Value : 0);
            if (valueT < 10)
                valueT = 10;
            else if (valueT > 1800)
                valueT = 1800;
            newValue.T = valueT;
            newValue.Ql = valuesForWriting.LeakageGasFlow.Value is not null ? (short)valuesForWriting.LeakageGasFlow.Value.Value : null;
            newValue.TpsBatt = 10;
            newValue.Tent = 0; //Numero di tentativi per l’apertura della valvola (default = 3);esaurito il numero di tentativi di apertura la valvola rimane chiusa; se tent=0 il numero di tentativi è illimitato
            newValue.TentPssw = 16; //Rappresenta il numero di tentativi che sono ammessi per la riapertura con password; esauriti i tentativi la password viene distrutta (=0)	
            SetValue(newValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.SetValue(Value.ValveConfigurationPGV.MustBeClosedWhenCommAbsenceForAConfigurableTime, ValueException);
            valuesForReading.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.SetValue(Value.ValveConfigurationPGV.MustBeClosedWhenTamperingAttemptsAboveThreshold, ValueException);
            valuesForReading.ValveMustBeClosedWhenCriticalBatteryLevel.SetValue(Value.ValveConfigurationPGV.MustBeClosedWhenCriticalBatteryLevel, ValueException);
            valuesForReading.ValveMustBeClosedWhenUnauthorizedBatteryChange.SetValue(Value.ValveConfigurationPGV.MustBeClosedWhenUnauthorizedBatteryChange, ValueException);
            valuesForReading.ValveMustBeClosedWhenTooLongBatteryChange.SetValue(Value.ValveConfigurationPGV.MustBeClosedWhenTooLongBatteryChange, ValueException);
            valuesForReading.ValveMustBeClosedWhenMeasuringSystemFault.SetValue(Value.ValveConfigurationPGV.MustBeClosedWhenMeasuringSystemFault, ValueException);
            valuesForReading.ValveMandatoryTestOnLossInOpening.SetValue(Value.ValveConfigurationPGV.MandatoryTestOnLossInOpening, ValueException);
            valuesForReading.ValveCannotBeClosedOnSpecialDays.SetValue(Value.ValveConfigurationPGV.CannotBeClosedOnSpecialDays, ValueException);
            valuesForReading.ValveNumberOfDaysWithoutCommsThreshold.SetValue((ushort?)Value.GiorniNc, ValueException);
            valuesForReading.ValveTamperingAttemptsThreshold.SetValue((uint?)Value.TentFr, ValueException);
            valuesForReading.LeakageTestDuration.SetValue((ushort?)Value.T, ValueException);
            valuesForReading.LeakageGasFlow.SetValue((ushort?)Value.Ql, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.SetValue(valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value, ValueException);
            valuesForReading.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.SetValue(valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value, ValueException);
            valuesForReading.ValveMustBeClosedWhenCriticalBatteryLevel.SetValue(valuesForWriting.ValveMustBeClosedWhenCriticalBatteryLevel.Value, ValueException);
            valuesForReading.ValveMustBeClosedWhenUnauthorizedBatteryChange.SetValue(valuesForWriting.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value, ValueException);
            valuesForReading.ValveMustBeClosedWhenTooLongBatteryChange.SetValue(valuesForWriting.ValveMustBeClosedWhenTooLongBatteryChange.Value, ValueException);
            valuesForReading.ValveMustBeClosedWhenMeasuringSystemFault.SetValue(valuesForWriting.ValveMustBeClosedWhenMeasuringSystemFault.Value, ValueException);
            valuesForReading.ValveMandatoryTestOnLossInOpening.SetValue(valuesForWriting.ValveMandatoryTestOnLossInOpening.Value, ValueException);
            valuesForReading.ValveCannotBeClosedOnSpecialDays.SetValue(valuesForWriting.ValveCannotBeClosedOnSpecialDays.Value, ValueException);
            valuesForReading.ValveNumberOfDaysWithoutCommsThreshold.SetValue(valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value, valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.ValueException);
            valuesForReading.ValveTamperingAttemptsThreshold.SetValue(valuesForWriting.ValveTamperingAttemptsThreshold.Value, valuesForWriting.ValveTamperingAttemptsThreshold.ValueException);
            valuesForReading.LeakageTestDuration.SetValue(valuesForWriting.LeakageTestDuration.Value, valuesForWriting.LeakageTestDuration.ValueException);
            valuesForReading.LeakageGasFlow.SetValue(valuesForWriting.LeakageGasFlow.Value, valuesForWriting.LeakageGasFlow.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenCriticalBatteryLevel.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenUnauthorizedBatteryChange.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenTooLongBatteryChange.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenMeasuringSystemFault.Invalidate(exInvalidate);
            valuesForReading.ValveMandatoryTestOnLossInOpening.Invalidate(exInvalidate);
            valuesForReading.ValveCannotBeClosedOnSpecialDays.Invalidate(exInvalidate);
            valuesForReading.ValveNumberOfDaysWithoutCommsThreshold.Invalidate(exInvalidate);
            valuesForReading.ValveTamperingAttemptsThreshold.Invalidate(exInvalidate);
            valuesForReading.LeakageTestDuration.Invalidate(exInvalidate);
            valuesForReading.LeakageGasFlow.Invalidate(exInvalidate);
        }

        public override ParametriGestioneValvola Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            ICtrBaseStrategy strategy = layer.GetStrategy();
            string separator = ";";
            string stringValue = Value.Tipo.ToString() + separator;
            stringValue += Value.GiorniNc is not null ? Value.GiorniNc.ToString() : int.MaxValue + separator;
            stringValue += Value.TentFr is not null ? Value.TentFr.ToString() : long.MaxValue + separator;
            stringValue += Value.PercBatt.ToString() + separator;
            stringValue += Value.TpsBatt.ToString() + separator;
            stringValue += Value.T + separator;
            stringValue += Value.Ql is not null ? Value.Ql.ToString() : 30 + separator;
            stringValue += Value.Tent.ToString() + separator;
            stringValue += Value.TentPssw.ToString();
            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, stringValue);
            return ctrValue;
        }

        private static ValveConfigurationPGV GetPGVConfigurationFromContent(int tipo)
        {
            ValveConfigurationPGV pgvConf = new ValveConfigurationPGV();

            pgvConf.MustBeClosedWhenCommAbsenceForAConfigurableTime = (tipo & MustBeClosedWhenCommAbsenceForAConfigurableTime) != 0;
            pgvConf.MustBeClosedWhenTamperingAttemptsAboveThreshold = (tipo & MustBeClosedWhenTamperingAttemptsAboveThreshold) != 0;
            pgvConf.MustBeClosedWhenCriticalBatteryLevel = (tipo & MustBeClosedWhenCriticalBatteryLevel) != 0;
            pgvConf.MustBeClosedWhenUnauthorizedBatteryChange = (tipo & MustBeClosedWhenUnauthorizedBatteryChange) != 0;
            pgvConf.MustBeClosedWhenTooLongBatteryChange = (tipo & MustBeClosedWhenTooLongBatteryChange) != 0;
            pgvConf.MustBeClosedWhenMeasuringSystemFault = (tipo & MustBeClosedWhenMeasuringSystemFault) != 0;
            pgvConf.MandatoryTestOnLossInOpening = (tipo & MandatoryTestOnLossInOpening) != 0;
            pgvConf.CannotBeClosedOnSpecialDays = (tipo & CannotBeClosedOnSpecialDays) != 0;

            return pgvConf;

        }
    }
}