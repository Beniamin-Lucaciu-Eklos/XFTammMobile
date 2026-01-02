using System;
using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Clock
{
    public abstract class ClockDaylightSavingsDeviationAttribute : DLMSSByteAttribute
    {
        public ClockDaylightSavingsDeviationAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            TimeZoneInfo.AdjustmentRule ar = valuesForWriting.TimeZone.Value.ToTimeZoneInfo().GetAdjustmentRuleFromDate(DateTime.Now);
            sbyte value = ar is not null ? Convert.ToSByte(ar.DaylightDelta.TotalMinutes, CultureInfo.InvariantCulture) : (sbyte)0;

            SetValue(value);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(Value, false);
        }

        public override bool IsValid { get { return ValueException is null && Value > -119 && Value < 121; } }
    }
}
