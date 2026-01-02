using System;
using System.Collections.Generic;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Fiorentini.Nfc.Types
{
    public class WMBusModuleConfig
    {
        public bool IsEnabled { get; private set; } = false;

        public List<bool> MonthsOfTransmission { get; private set; } = new List<bool>();
        
        public List<bool> DaysOfTransmission { get; private set; } = new List<bool>();

        public ushort TransmissionInterval { get; private set; }

        public byte TransmissionStartHour { get; private set; }
            
        public byte TransmissionEndHour { get; private set; }

        public byte[] RawValues { get; private set; } = new byte[9];

        private WMBusModuleConfig()
        {
            
        }

        public static WMBusModuleConfig CreateFromRawValues(byte[] rawValues)
        {
            return new WMBusModuleConfig()
            {
                RawValues = rawValues,
                IsEnabled = ExtractIsModuleEnabled(rawValues),
                MonthsOfTransmission = ExtractMonthsOfTransmission(rawValues),
                DaysOfTransmission = ExtractDaysOfTransmission(rawValues),
                TransmissionInterval = ExtractTransmissionInterval(rawValues),
                TransmissionStartHour = rawValues[7],
                TransmissionEndHour = rawValues[8]
            };
        }

        public byte[] PrepareForWriting(IDeviceValues valuesForWriting)
        {
            var months = valuesForWriting.Water.WMBusMonthsOfTransmission.Value;

            var monthsInBytes = ConvertBooleansToByteArray(months);

            monthsInBytes.CopyTo(RawValues, 2);

            var days = valuesForWriting.Water.WMBusDaysOfTransmission.Value;

            var daysInBytes = ConvertBooleansToByteArray(days);

            daysInBytes.CopyTo(RawValues, 4);

            var interval = BitConverter.GetBytes(valuesForWriting.Water.WMBusTransmissionInterval.Value);

            interval.CopyTo(RawValues, 5);

            RawValues[7] = valuesForWriting.Water.WMBusTransmissionStartHour.Value;

            RawValues[8] = valuesForWriting.Water.WMBusTransmissionEndHour.Value;

            return RawValues;
        }

        private static bool ExtractIsModuleEnabled(byte[] rawValues)
        {
            ushort wmbusFlags = BitConverter.ToUInt16(rawValues, 0);

            return ((wmbusFlags >> 0) & 1) != 0;
        }

        private static List<bool> ExtractMonthsOfTransmission(byte[] rawValues)
        {
            ushort wmbusConfig = BitConverter.ToUInt16(rawValues, 2);


            var months = new List<bool>();

            for (int i = 0; i < 12; i++)
                months.Add(((wmbusConfig >> i) & 1) != 0);

            return months;
        }

        private static List<bool> ExtractDaysOfTransmission(byte[] rawValues)
        {
            var days = new List<bool>();

            for (int i = 0; i < 7; i++)
                days.Add(((rawValues[4] >> i) & 1) != 0);

            return days;
        }

        private static ushort ExtractTransmissionInterval(byte[] rawValues)
        {
            return BitConverter.ToUInt16(rawValues, 5);
        }

        private static byte[] ConvertBooleansToByteArray(List<bool> boolList)
        {
            int byteArrayLength = (boolList.Count + 7) / 8;

            byte[] byteArray = new byte[byteArrayLength];

            for (int i = 0; i < boolList.Count; i++)
            {
                if (boolList[i])
                {
                    byteArray[i / 8] |= (byte)(1 << (i % 8));
                }
            }

            return byteArray;
        }
    }
}