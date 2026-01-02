using System;
using System.Collections.Generic;
using System.Text;
using Tsm.Dlms;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Helpers
{
    public class IskraMT880LoadProfileHelper
    {
		public static DlmsAttributeDescriptor ClockObis = new DlmsAttributeDescriptor(8, 2, new byte[] {0, 0, 1, 0, 0, 255});
		public static DlmsAttributeDescriptor ProfileStatusObis = new DlmsAttributeDescriptor(1, 2, new byte[] { 0, 0, 96, 10, 1, 255 });
		public static DlmsAttributeDescriptor LastAverageDemandRegisterActiveEnergyImportObis = new DlmsAttributeDescriptor(4, 2, new byte[] { 1, 0, 1, 5, 0, 255 });
		public static DlmsAttributeDescriptor LastAverageDemandRegisterReactiveEnergyQIObis = new DlmsAttributeDescriptor(4, 2, new byte[] { 1, 0, 5, 5, 0, 255 });
		public static DlmsAttributeDescriptor LastAverageDemandRegisterReactiveEnergyQIVObis = new DlmsAttributeDescriptor(4, 2, new byte[] { 1, 0, 8, 5, 0, 255 });
		public static DlmsAttributeDescriptor LastAverageDemandRegisterActiveEnergyExportObis = new DlmsAttributeDescriptor(4, 2, new byte[] { 1, 0, 2, 5, 0, 255 });
		public static DlmsAttributeDescriptor LastAverageDemandRegisterReactiveEnergyQIIObis = new DlmsAttributeDescriptor(4, 2, new byte[] { 1, 0, 6, 5, 0, 255 });
		public static DlmsAttributeDescriptor LastAverageDemandRegisterReactiveEnergyQIIIObis = new DlmsAttributeDescriptor(4, 2, new byte[] { 1, 0, 7, 5, 0, 255 });

		public static byte ProfileStatusDataNotValid = (byte)(1 << 2);


		public static Dictionary<string, DlmsAttributeDescriptor> GetDefaultCaptureObjectsMap()
		{
			Dictionary<string, DlmsAttributeDescriptor> map = new Dictionary<string, DlmsAttributeDescriptor>();

			map.Add(ClockObis.ToString(), ClockObis);
			map.Add(ProfileStatusObis.ToString(), ProfileStatusObis);
			map.Add(LastAverageDemandRegisterActiveEnergyImportObis.ToString(), LastAverageDemandRegisterActiveEnergyImportObis);
			map.Add(LastAverageDemandRegisterReactiveEnergyQIObis.ToString(), LastAverageDemandRegisterReactiveEnergyQIObis);
			map.Add(LastAverageDemandRegisterReactiveEnergyQIVObis.ToString(), LastAverageDemandRegisterReactiveEnergyQIVObis);
			map.Add(LastAverageDemandRegisterActiveEnergyExportObis.ToString(), LastAverageDemandRegisterActiveEnergyExportObis);
			map.Add(LastAverageDemandRegisterReactiveEnergyQIIObis.ToString(), LastAverageDemandRegisterReactiveEnergyQIIObis);
			map.Add(LastAverageDemandRegisterReactiveEnergyQIIIObis.ToString(), LastAverageDemandRegisterReactiveEnergyQIIIObis);

			return map;
		}
    }
}
