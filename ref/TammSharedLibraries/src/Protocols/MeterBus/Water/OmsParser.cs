using System;
using System.Linq;
using Terranova.Tamm.Protocols.Abstractions.MeterBus.Water;
using Tsm.Oms;

namespace Terranova.Tamm.Protocols.MeterBus.Water
{
    /// <summary>
    /// 
    /// </summary>
    public class OmsParser : TsmOmsParser, IOmsParser
    {
        /// <summary>
        /// Extract data from decrypted frame using managed code.
        /// </summary>
        /// <param name="serialNumber"></param>
        /// <param name="receivedTimestamp"></param>
        /// <param name="clearOmsFrame"></param>
        /// <returns></returns>
        public WaterMeterBusData GetWaterData(string serialNumber, DateTime? receivedTimestamp, byte[] clearOmsFrame)
        {
            MbusFrameData mbusData = ExtractDataFromDecryptedFrame(clearOmsFrame);

            MbusRawData timestampRawData = mbusData.MbusRawDataItems.FirstOrDefault(x => x.Dif == DIF_TIMESTAMP_VAL && x.Vif == VIF_TIMESTAMP_VAL);
            MbusRawData totalizerRawData = mbusData.MbusRawDataItems.FirstOrDefault(x => (x.Dif == DIF_TOTALIZER_VAL || x.Dif == DIF_TOTALIZER_BCD_VAL) &&
                                                                                         (x.Vif == VIF_TOTALIZER_VAL_L ||
                                                                                          x.Vif == VIF_TOTALIZER_VAL_D ||
                                                                                          x.Vif == VIF_TOTALIZER_VAL_H));

            WaterMeterBusData waterData = new WaterMeterBusData
            {
                DeviceSerialNumber = serialNumber,
                ReceivedTimestamp = receivedTimestamp,
                Timestamp = GetTimeStamp(timestampRawData.RawVal),
                Totalizer = GetTotalizer(totalizerRawData.Dif, totalizerRawData.Vif, totalizerRawData.RawVal),
            };

            return waterData;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dif"></param>
        /// <param name="vif"></param>
        /// <param name="rawVal"></param>
        /// <returns></returns>
        private double? GetTotalizer(byte dif, byte vif, byte[] rawVal)
        {
            double? totalizer = null;

            if (dif == DIF_TOTALIZER_VAL)
            {
                if (vif == VIF_TOTALIZER_VAL_L)
                    totalizer = GetTotalizerCubeMeter(rawVal, 1);
                else if (vif == VIF_TOTALIZER_VAL_D)
                    totalizer = GetTotalizerCubeMeter(rawVal, 10);
                else if (vif == VIF_TOTALIZER_VAL_H)
                    totalizer = GetTotalizerCubeMeter(rawVal, 100);
            }
            else if (dif == DIF_TOTALIZER_BCD_VAL)
            {
                if (vif == VIF_TOTALIZER_BCD_VAL_L)
                    totalizer = GetTotalizerCubeMeter(rawVal, 1, true);
                else if (vif == VIF_TOTALIZER_BCD_VAL_D)
                    totalizer = GetTotalizerCubeMeter(rawVal, 10, true);
                else if (vif == VIF_TOTALIZER_BCD_VAL_H)
                    totalizer = GetTotalizerCubeMeter(rawVal, 100, true);
            }

            return totalizer;
        }
    }
}
