using PersistentStore;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using System;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class WakeUpStrategyAttribute : CtrDeviceField<InboundData>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP1 };

        private string _hourWakeUp;
        private string _minutesWakeUp;
        private bool _enabled;
        private ushort _delay;

        public WakeUpStrategyAttribute(ITMDevice device)
            : base(CtrObj.InboundDataCommunicationParameters, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(WakeUpStrategyAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            var parsedValue = value.InternalInfo.inboundData;

            //Abilitazione alla comunicazione col sac
            _enabled = parsedValue.mese != 0;
            //Orario spontanea
            _delay = parsedValue.delay;
            if (_delay == 0xFFFF)
                _delay = 0; //ritardo casuale all’interno di una finestra di 2 ore a partire da ora gas quindi considero ora gas

            SetValue(parsedValue);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            InboundData newValue = new InboundData();

            TimeSpan startOfConventionalDay = GetTimespanGasOrDefault(valuesForWriting);

            _hourWakeUp = valuesForWriting.AwakeningTime1.Value.Value.Hours.ToString();
            _minutesWakeUp = valuesForWriting.AwakeningTime1.Value.Value.Minutes.ToString();

            TimeSpan wucal = getTime(Int32.Parse(_hourWakeUp), Int32.Parse(_minutesWakeUp), 0);
            TimeSpan delayTs;

            if (wucal > startOfConventionalDay)
            {
                //Risveglio successivo all'ora gas
                delayTs = wucal - startOfConventionalDay;
            }
            else
            {
                //Risveglio precedente all'ora gas, imposto per default l'ora gas + 1 min
                delayTs = new TimeSpan(0, 1, 0);
                _hourWakeUp = startOfConventionalDay.Hours.ValueToString();
                _minutesWakeUp = 1.ToString();
            }

            newValue.delay = (ushort)delayTs.TotalSeconds;

            _enabled = valuesForWriting.IsSacCommunicationEnabled.Value;

            SetValue(newValue);

        }

        private static TimeSpan GetTimespanGasOrDefault(IDeviceValues store)
        {
            TimeSpan startOfConventionalDay = store.StartOfConventionalGasDay.Value != null
                                                ? store.StartOfConventionalGasDay.Value.Value
                                                : Constants.DefaultStartOfConventionalDay;

            return startOfConventionalDay;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            ushort delay = Value.delay;
            TimeSpan startOfConventionalDay = GetTimespanGasOrDefault(valuesForReading);
            TimeSpan wakeUp;
            if (delay != 0xFFFF)
            {
                TimeSpan shift = TimeSpan.FromSeconds(delay);
                wakeUp = startOfConventionalDay.Add(shift);
            }
            else
            {
                wakeUp = startOfConventionalDay; //ritardo casuale all’interno di una finestra di 2 ore a partire da ora gas quindi considero ora gas
            }

            valuesForReading.AwakeningTime1.SetValue(wakeUp);
            valuesForReading.IsSacCommunicationEnabled.SetValue(_enabled);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AwakeningTime1.SetValue(valuesForWriting.AwakeningTime1.Value, valuesForWriting.AwakeningTime1.ValueException);
            valuesForReading.IsSacCommunicationEnabled.SetValue(valuesForWriting.IsSacCommunicationEnabled.Value, valuesForWriting.IsSacCommunicationEnabled.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.Invalidate(exInvalidate);
            valuesForReading.IsSacCommunicationEnabled.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = string.Empty;  // TODO values.InboundData.ValueToString();
            return descriptiveValue;
        }

        public override InboundData Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            ICtrBaseStrategy strategy = layer.GetStrategy(gasHod: Device.StartOfConventionalGasDay.Value.Value.Hours);
            string stringValue;
            if (_enabled)
                stringValue = "F;180;AAAA;MM";
            else
                stringValue = "D;180;AAAA;MM";
            stringValue += ";GG;W;";
            stringValue += _hourWakeUp.PadLeft(2, '0');
            stringValue += ";";
            stringValue += _minutesWakeUp.PadLeft(2, '0');
            stringValue += ";00;00;00;00";
            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, stringValue);
            return ctrValue;
        }

        private static TimeSpan getTime(int hour, int minute, int second)
        {
            TimeSpan time = new TimeSpan(hour, minute, second);
            return time;
        }
    }
}