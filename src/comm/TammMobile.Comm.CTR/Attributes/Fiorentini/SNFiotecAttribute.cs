using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using SACObjects.Communications.DataManagers;
using TammMobile.Comm.Shared.Sac;

namespace TammMobile.Comm.Ctr.Attributes.Fiorentini
{
    public class SNFiotecAttribute : CtrStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; // TODO
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SERIAL_NUMBER_FIOTEC };
        //TODO CtrObj.FiotecMatricolaDCE NON PRESENTE
        public SNFiotecAttribute(ITMDevice device)
            : base(CtrObj.FiotecMatricolaDCE, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(SNFiotecAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            base.OnAcquireValue(value);

            StrategyResult sr = OnAcquireRegisterValue(value as List<CtrPacket>);
            Value = sr.MeterInfo.CCODE;
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.SerialNumber.Value;
            return descriptiveValue;
        }

        public override string Value { get; protected set; }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SerialNumber.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.SerialNumber.SetValue(valuesForWriting.SerialNumber.Value, valuesForWriting.SerialNumber.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.SerialNumber.Invalidate(exInvalidate);
        }
    }
}
