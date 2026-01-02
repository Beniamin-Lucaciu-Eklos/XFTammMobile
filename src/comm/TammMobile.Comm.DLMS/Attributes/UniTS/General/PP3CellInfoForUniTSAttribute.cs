using System;
using System.Globalization;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class PP3CellInfoForUniTSAttribute : DLMSAttribute<DLMSCellInfo>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GSM_SIGNAL_DBM };

        public PP3CellInfoForUniTSAttribute(ITMDevice device)
            : this(new byte[] { 0, 0, 25, 6, 0, 255 }, 47, 6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PP3CellInfoForUniTSAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam SupportedMicroOpeParam, TammDeviceFieldModelParam[] SupportedModelParams)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP3CellInfoForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            DLMSCellInfo cellInfo = new DLMSCellInfo();
            Tsm.Dlms.Type.DlmsData[] dlmsData = ((object)value) as Tsm.Dlms.Type.DlmsData[];

            object[] cellInfoStructure = (object[])value;
            cellInfo.CellID = Convert.ToUInt32(dlmsData[0].Value, CultureInfo.InvariantCulture);
            cellInfo.LocationID = Convert.ToUInt16(dlmsData[1].Value, CultureInfo.InvariantCulture);
            cellInfo.SignalQuality = Convert.ToByte(dlmsData[2].Value, CultureInfo.InvariantCulture);
            cellInfo.Ber = Convert.ToByte(dlmsData[3].Value, CultureInfo.InvariantCulture);

            this.Value = cellInfo;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            TammDeviceValueException SignalQualityException = null;
            string dbmDescription = null;

            if (Value is not null)
            {
                SignalQualityException = ValueException ?? Value.SignalQualityException;

                dbmDescription = SignalQualityException is null ? Value.GetSignalQualityDbmDescription() : null;
            }

            valuesForReading.PP3CellInfo.SetValue(dbmDescription, SignalQualityException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PP3CellInfo.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return values.PP3CellInfo.Value;
        }

        public override DLMSCellInfo Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value is not null; } }
    }
}