using SACObjects.Abstractions;
using SharedDataStore;
using System;
using System.Text;
using TammMobile.Comm.IEC21.Attributes.IEC21Base.Readings;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.IEC62056.Readings
{
    //TMBL [GME_CODE_REVIEW] unify with landis and other gme if possible
    public abstract class IEC62056MonthlyLoadProfileAttribute : IECHistoricalDataAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS };

        public IEC62056MonthlyLoadProfileAttribute(DeviceSearchCriteria<DateTime> searchCriteria, ITMDevice device)
            : base(null, null, '1', searchCriteria, device, SupportedModelParams)
        {
        }

        public override DeviceMeasuresSearchResult GetSearchResult()
        {
            return Value.BillingPeriodMeterReadingsToDeviceReadingsSearchResult(Device.Model.DefaultScaler, StrategyResult.Readings.ToArray(), Device.Logger);
        }

        protected string ByteWithParityToString(string s)
        {
            byte[] data = StringByteHelper.StringToByteArray(s);
            ReadOutVerifyParity(data, true);
            return Encoding.ASCII.GetString(data, 1, data.Length - 5);
        }

        private bool ReadOutVerifyParity(byte[] data, bool bParityEven)
        {
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] != ReadOutParitySet(data[i], bParityEven))
                    return false;  //Invalid parity
                else
                    data[i] &= 0x7F;
            }
            return true;
        }

        private static byte ReadOutParitySet(byte p, bool bParityEven)
        {
            int v = (p & 127);
            v ^= v >> 4;
            v &= 0xf;
            if (((0x6996 >> v) & 1) != 0 ^ bParityEven)
                return (byte)(p & 127);
            return (byte)(p | 128);
        }
    }
}