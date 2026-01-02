using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Communication
{
    public abstract class MiniDLAddressSetBaseAttribute : ModbusStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLAddressSetBaseAttribute(ushort address, IDevice device)
            : base(address, 22, ModbusSlave.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            string content = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
            if (content.Length >= 22)
                Value = content.Substring(0, 22);
            else
                Value = content;
        }
    }

    public class MiniDLAddressSet1Attribute : MiniDLAddressSetBaseAttribute
    {
        public MiniDLAddressSet1Attribute(IDevice device)
            : base(242, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLAddressSet1Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<string> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.AddressSet1;
        }

        protected override ITMDeviceValue<string> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.AddressSet1;
        }
    }

    public class MiniDLAddressSet2Attribute : MiniDLAddressSetBaseAttribute
    {
        public MiniDLAddressSet2Attribute(IDevice device)
            : base(254, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLAddressSet2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<string> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.AddressSet2;
        }

        protected override ITMDeviceValue<string> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.AddressSet2;
        }
    }

    public class MiniDLAddressSet3Attribute : MiniDLAddressSetBaseAttribute
    {
        public MiniDLAddressSet3Attribute(IDevice device)
            : base(266, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLAddressSet3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<string> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.AddressSet3;
        }

        protected override ITMDeviceValue<string> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.AddressSet3;
        }
    }

    public class MiniDLAddressSet4Attribute : MiniDLAddressSetBaseAttribute
    {
        public MiniDLAddressSet4Attribute(IDevice device)
            : base(278, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLAddressSet4Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<string> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.AddressSet4;
        }

        protected override ITMDeviceValue<string> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.AddressSet4;
        }
    }
}