using System.Collections.Generic;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra
{
    public static class IskraMT880LoadProfileDatamanager
    {
        public static readonly Tsm.Dlms.DlmsAttributeDescriptor ClockAttribute
            = new Tsm.Dlms.DlmsAttributeDescriptor(8, 2, new byte[] { 0x00, 0x00, 0x01, 0x00, 0x00, 0xff });

        public static readonly Tsm.Dlms.DlmsAttributeDescriptor ProfileStatusAttribute
            = new Tsm.Dlms.DlmsAttributeDescriptor(8, 2, new byte[] { 0x00, 0x00, 0x01, 0x00, 0x00, 0xff });

        public static readonly Tsm.Dlms.DlmsAttributeDescriptor LastAverageDemandRegisterActiveEnergyImportAttribute
            = new Tsm.Dlms.DlmsAttributeDescriptor(4, 2, new byte[] { 0x01, 0x00, 0x01, 0x05, 0x00, 0xff });

        public static readonly Tsm.Dlms.DlmsAttributeDescriptor LastAverageDemandRegisterReactiveEnergyQIAttribute
            = new Tsm.Dlms.DlmsAttributeDescriptor(4, 2, new byte[] { 0x01, 0x00, 0x05, 0x05, 0x00, 0xff });

        public static readonly Tsm.Dlms.DlmsAttributeDescriptor LastAverageDemandRegisterReactiveEnergyQIVAttribute
            = new Tsm.Dlms.DlmsAttributeDescriptor(4, 2, new byte[] { 0x01, 0x00, 0x08, 0x05, 0x00, 0xff });

        public static readonly Tsm.Dlms.DlmsAttributeDescriptor LastAverageDemandRegisterActiveEnergyExportAttribute
            = new Tsm.Dlms.DlmsAttributeDescriptor(4, 2, new byte[] { 0x01, 0x00, 0x02, 0x05, 0x00, 0xff });

        public static readonly Tsm.Dlms.DlmsAttributeDescriptor LastAverageDemandRegisterReactiveEnergyQIIAttribute
            = new Tsm.Dlms.DlmsAttributeDescriptor(4, 2, new byte[] { 0x01, 0x00, 0x06, 0x05, 0x00, 0xff });

        public static readonly Tsm.Dlms.DlmsAttributeDescriptor LastAverageDemandRegisterReactiveEnergyQIIIAttribute = new Tsm.Dlms.DlmsAttributeDescriptor(4, 2, new byte[] { 0x01, 0x00, 0x07, 0x05, 0x00, 0xff });

        public static readonly byte ProfileStatusDataNotValid = (byte)(1 << 2);

        public static Dictionary<byte, Tsm.Dlms.DlmsAttributeDescriptor> GetDefaultCaptureObjectsMap()
        {
            Dictionary<byte, Tsm.Dlms.DlmsAttributeDescriptor> map = new Dictionary<byte, Tsm.Dlms.DlmsAttributeDescriptor>();

            map.Add(ClockAttribute.AttributeId, ClockAttribute);
            map.Add(ProfileStatusAttribute.AttributeId, ProfileStatusAttribute);
            map.Add(LastAverageDemandRegisterActiveEnergyImportAttribute.AttributeId, LastAverageDemandRegisterActiveEnergyImportAttribute);
            map.Add(LastAverageDemandRegisterReactiveEnergyQIAttribute.AttributeId, LastAverageDemandRegisterReactiveEnergyQIAttribute);
            map.Add(LastAverageDemandRegisterReactiveEnergyQIVAttribute.AttributeId, LastAverageDemandRegisterReactiveEnergyQIVAttribute);
            map.Add(LastAverageDemandRegisterActiveEnergyExportAttribute.AttributeId, LastAverageDemandRegisterActiveEnergyExportAttribute);
            map.Add(LastAverageDemandRegisterReactiveEnergyQIIAttribute.AttributeId, LastAverageDemandRegisterReactiveEnergyQIIAttribute);
            map.Add(LastAverageDemandRegisterReactiveEnergyQIIIAttribute.AttributeId, LastAverageDemandRegisterReactiveEnergyQIIIAttribute);

            return map;
        }
    }
}
