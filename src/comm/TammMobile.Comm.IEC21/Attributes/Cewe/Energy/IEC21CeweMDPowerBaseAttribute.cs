using System;
using System.Globalization;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Cewe.Energy
{
    public abstract class IEC21CeweMDPowerBaseAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PEAK_POWER };

        protected IEC21CeweMDPowerBaseAttribute(int channel, ITMDevice device)
            : base(Convert.ToString(106500 + channel, CultureInfo.InvariantCulture), device, SupportedModelParams)
        {
            Channel = channel;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweMDPowerBaseAttribute), SupportedModelParams);
        }

        protected string createCeweMDTimestamp(string ts)
        {
            //ts:yymmddhhmm -> return yyyy/mm/dd HH:mm
            string yy = ts.Substring(0, 2);
            string MM = ts.Substring(2, 2);
            string dd = ts.Substring(4, 2);
            string hh = ts.Substring(6, 2);
            string mm = ts.Substring(8, 2);

            return "20" + yy + "/" + MM + "/" + dd + " " + hh + ":" + mm;
        }

        public static string UnknowOrNotExistTimestampShort = "7001010000";

        public static DateTime UnknowOrNotExistTimestamp = new DateTime(2070, 1, 1, 0, 0, 0);

        public int Channel { get; protected set; }
    }

    public class IEC21CeweMDPower0Attribute : IEC21CeweMDPowerBaseAttribute
    {
        public IEC21CeweMDPower0Attribute(ITMDevice device)
            : base(0, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweMDPower0Attribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            string[] splitValue = Value.Split(',');

            if (splitValue?[1] == UnknowOrNotExistTimestampShort)
            {
                valuesForReading.ImportedActivePeakPower.Invalidate();
                valuesForReading.ImportedActivePeakPower.Timestamp = UnknowOrNotExistTimestamp;
            }
            else
            {
                string timestamp = createCeweMDTimestamp(splitValue?[1]);
                double? mdActivePowerImport = splitValue?[2].TryParseAsDoubleInvariant();
                valuesForReading.ImportedActivePeakPower.SetValue(mdActivePowerImport ?? 0);
                valuesForReading.ImportedActivePeakPower.UnitMeasure = DeviceMeasureKind.ImportedActivePower.AsUnitMeasure();
            }
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedActivePeakPower.Invalidate(exInvalidate);
        }
    }

    public class IEC21CeweMDPower1Attribute : IEC21CeweMDPowerBaseAttribute
    {
        public IEC21CeweMDPower1Attribute(ITMDevice device)
            : base(1, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweMDPower1Attribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            string[] splitValue = Value.Split(',');

            if (splitValue?[1] == UnknowOrNotExistTimestampShort)
            {
                valuesForReading.ExportedActivePeakPower.Invalidate();
                valuesForReading.ExportedActivePeakPower.Timestamp = UnknowOrNotExistTimestamp;
                //valuesForReading.MaxDemandActivePowerExportWithTimestamp.SetValue(ClientResources.GetResourceString("MaxDemandActivePowerNotValue"));
            }
            else
            {
                string timestamp = createCeweMDTimestamp(splitValue?[1]);
                double? mdActivePowerExport = splitValue?[2].TryParseAsDoubleInvariant();
                valuesForReading.ExportedActivePeakPower.SetValue(mdActivePowerExport ?? 0);
                valuesForReading.ExportedActivePeakPower.UnitMeasure = DeviceMeasureKind.ExportedActivePower.AsUnitMeasure();
            }
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedActivePeakPower.Invalidate(exInvalidate);
        }
    }

    public class IEC21CeweMDPower2Attribute : IEC21CeweMDPowerBaseAttribute
    {
        public IEC21CeweMDPower2Attribute(ITMDevice device)
            : base(2, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweMDPower2Attribute), SupportedModelParams);
        }
    }

    public class IEC21CeweMDPower3Attribute : IEC21CeweMDPowerBaseAttribute
    {
        public IEC21CeweMDPower3Attribute(ITMDevice device)
            : base(3, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweMDPower3Attribute), SupportedModelParams);
        }
    }

    public class IEC21CeweMDPower4Attribute : IEC21CeweMDPowerBaseAttribute
    {
        public IEC21CeweMDPower4Attribute(ITMDevice device)
            : base(4, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweMDPower4Attribute), SupportedModelParams);
        }
    }

    public class IEC21CeweMDPower5Attribute : IEC21CeweMDPowerBaseAttribute
    {
        public IEC21CeweMDPower5Attribute(ITMDevice device)
            : base(5, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweMDPower5Attribute), SupportedModelParams);
        }
    }

    public class IEC21CeweMDPower6Attribute : IEC21CeweMDPowerBaseAttribute
    {
        public IEC21CeweMDPower6Attribute(ITMDevice device)
            : base(6, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweMDPower6Attribute), SupportedModelParams);
        }
    }

    public class IEC21CeweMDPower7Attribute : IEC21CeweMDPowerBaseAttribute
    {
        public IEC21CeweMDPower7Attribute(ITMDevice device)
            : base(7, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweMDPower7Attribute), SupportedModelParams);
        }
    }
}
