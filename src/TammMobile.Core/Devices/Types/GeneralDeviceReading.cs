using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;

namespace TammMobile.Core.Devices.Types
{
    public class GeneralDeviceReading
    {
		//TODO [CR] ?
        //private static long serialVersionUID = -6616174288933431492L;

		public string timestamp; //yyyymmddhhmmss
		public double? value;
		public string validity;
		public string idLinea;
		public string dstType;
		public string valueType;
		public object data;

		public GeneralDeviceReading()
		{
			timestamp = null;
			value = null;
			validity = null;
		}

		public GeneralDeviceReading(string valueType, string timestamp, double? value)
		{
			this.valueType = valueType;
			this.timestamp = timestamp;
			this.value = value;
		}

		public GeneralDeviceReading(string valueType, string timestamp, double? value, string validity, string dstType, object data)
		{
			this.valueType = valueType;
			this.timestamp = timestamp;
			this.value = value is not null ? value : null;
			this.validity = validity;
			this.dstType = dstType;
			this.data = data is not null ? data : null;
			this.idLinea = "0";
		}

		public string toString()
		{
			try
			{
				return String.Format(
						"GeneralDeviceReading: timestamp=%s, value=%s, validity=%s, idLinea=%s, dstType=%s, valueType=%s, data=%s",
						timestamp, value, validity, idLinea, dstType, valueType, data);

			}
			catch (Exception)
			{
				//intentionally not rethrown
				return this.GetType().Name + " ToString FAILED";
			}
		}
	}
}
