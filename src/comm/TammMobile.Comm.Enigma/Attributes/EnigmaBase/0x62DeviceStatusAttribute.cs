using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Enigma.Types;
using TammMobile.Comm.Enigma.Helpers;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public class DeviceStatusAttribute : EnigmaFieldBase<DeviceStatusStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.EnigmaNext,
            ModelParam.EnigmaDroneKompact,
        };

        public DeviceStatusAttribute()
            : this(null)
        {
        }

        public DeviceStatusAttribute(IDevice device)
            : base(0x62, TMDeviceFieldWriteMode.None, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DeviceStatusStructure();
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(DeviceStatusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            var enigmaForReading = valuesForReading.Enigma;

            DoSafe(() =>
            {
                var dtDroneKompact = new EnigmaDateTime(Value.QDateTime.Value);
                valuesForReading.LocalTime.SetValue(dtDroneKompact.Value, ValueException);
                valuesForReading.TimeZone.SetValue(dtDroneKompact.TimeZone, ValueException);
            },
            ex =>
            {
                valuesForReading.LocalTime.Invalidate(ex);
                valuesForReading.TimeZone.Invalidate(ex);
            });

            DoSafe(() => enigmaForReading.LastReadingOnChannel1.SetValue(Value.LastReadingOnChannel1, ValueException),
                    ex => enigmaForReading.LastReadingOnChannel1.Invalidate(ex));

            DoSafe(() => enigmaForReading.LastReadingOnChannel2.SetValue(Value.LastReadingOnChannel2, ValueException),
                    ex => enigmaForReading.LastReadingOnChannel2.Invalidate(ex));

            DoSafe(() => enigmaForReading.LastReadingOnChannel3.SetValue(Value.LastReadingOnChannel3, ValueException),
                    ex => enigmaForReading.LastReadingOnChannel3.Invalidate(ex));

            DoSafe(() => enigmaForReading.LastReadingOnChannel4.SetValue(Value.LastReadingOnChannel4, ValueException),
                    ex => enigmaForReading.LastReadingOnChannel4.Invalidate(ex));

            DoSafe(() => enigmaForReading.LastReadingOnChannel5.SetValue(Value.LastReadingOnChannel5, ValueException),
                    ex => enigmaForReading.LastReadingOnChannel5.Invalidate(ex));

            DoSafe(() => enigmaForReading.LastReadingOnChannel6.SetValue(Value.LastReadingOnChannel6, ValueException),
                    ex => enigmaForReading.LastReadingOnChannel6.Invalidate(ex));

            DoSafe(() => enigmaForReading.LastReadingOnChannel7.SetValue(Value.LastReadingOnChannel7, ValueException),
                    ex => enigmaForReading.LastReadingOnChannel7.Invalidate(ex));

            DoSafe(() => enigmaForReading.LastReadingOnChannel8.SetValue(Value.LastReadingOnChannel8, ValueException),
                    ex => enigmaForReading.LastReadingOnChannel8.Invalidate(ex));

            DoSafe(() => enigmaForReading.LastReadingOnChannel9.SetValue(Value.LastReadingOnChannel9, ValueException),
                    ex => enigmaForReading.LastReadingOnChannel9.Invalidate(ex));

            DoSafe(() => enigmaForReading.LastReadingOnChannel10.SetValue(Value.LastReadingOnChannel10, ValueException),
                    ex => enigmaForReading.LastReadingOnChannel10.Invalidate(ex));

            DoSafe(() => enigmaForReading.LastReadingOnChannel11.SetValue(Value.LastReadingOnChannel11, ValueException),
                    ex => enigmaForReading.LastReadingOnChannel11.Invalidate(ex));

            DoSafe(() => enigmaForReading.LastReadingOnChannel12.SetValue(Value.LastReadingOnChannel12, ValueException),
                    ex => enigmaForReading.LastReadingOnChannel12.Invalidate(ex));

            var modemStatus = Value.QModemStatus.Value;

            DoSafe(() =>
            {
                EnigmaModemStatus eModemStatus = (EnigmaModemStatus)modemStatus[0];
                valuesForReading.Enigma.ModemStatus.SetValue(eModemStatus, ValueException);
            },
            ex => { valuesForReading.Enigma.ModemStatus.Invalidate(ex); });

            DoSafe(() =>
            {
                short gsmSignal = EnigmaHelper.ConvertGSMSignalTodBm(modemStatus[1]);
                valuesForReading.GSMSignal.SetValue(gsmSignal, ValueException);
            },
            ex => { valuesForReading.GSMSignal.Invalidate(ex); });

            DoSafe(() => valuesForReading.Enigma.ModemConfigurationStatus.SetValue((EnigmaModemConfigurationStatus)modemStatus[3], ValueException),
            ex => { valuesForReading.Enigma.ModemConfigurationStatus.Invalidate(ex); });
        }

        public override DeviceStatusStructure Value { get; protected set; }
    }
}