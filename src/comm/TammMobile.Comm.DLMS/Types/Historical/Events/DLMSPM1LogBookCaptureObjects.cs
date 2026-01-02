using System;
using System.Globalization;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.General
{
    public class DLMSPM1LogbookCaptureObjects
    {
        private object[] Content { get; set; }

        public DLMSPM1LogbookCaptureObjects(object[] content)
        {
            Initialize(content);
        }

        private void Initialize(object[] content)
        {
            Content = content;

            DlmsData[] dlmsData = ((object)Content) as DlmsData[];

            DlmsStruct dlmsStruct = (DlmsStruct)dlmsData[0];

            if (dlmsStruct.Value.Length == 8)
            {
                ParseUnits2014Format(dlmsStruct);
            }
            else
            {
                ParseUnits2016Format(dlmsStruct);
            }
        }

        private void ParseUnits2014Format(DlmsStruct dlmsStruct)
        {

            uint seconds = Convert.ToUInt32(dlmsStruct.Value[0].Value, CultureInfo.InvariantCulture);
            LocalDateTime = seconds.UnixSecondsToLocalTime();

            CurrentDiagnostics = new CurrentDiagnosticsFlags();

            PeerMacAddress = (byte[])dlmsStruct.Value[3].Value;

            ReceivedRSSI = new PM1RSSI((byte)(Convert.ToByte(dlmsStruct.Value[4].Value, CultureInfo.InvariantCulture) & 0x3F));

            PhyTransmittingERPower = new PM1ERPower((byte)(Convert.ToByte(dlmsStruct.Value[6].Value, CultureInfo.InvariantCulture) & 0x3F));
        }

        private void ParseUnits2016Format(DlmsStruct dlmsStruct)
        {

            uint seconds = Convert.ToUInt32(dlmsStruct.Value[0].Value, CultureInfo.InvariantCulture);
            LocalDateTime = seconds.UnixSecondsToLocalTime();

            CurrentDiagnostics = new CurrentDiagnosticsFlags();

            PeerMacAddress = (byte[])dlmsStruct.Value[4].Value;

            ReceivedRSSI = new PM1RSSI((byte)(Convert.ToByte(dlmsStruct.Value[5].Value, CultureInfo.InvariantCulture) & 0x3F));

            PhyTransmittingERPower = new PM1ERPower((byte)(Convert.ToByte(dlmsStruct.Value[7].Value, CultureInfo.InvariantCulture) & 0x3F));
        }

        public DateTime LocalDateTime { get; private set; }
        public CurrentDiagnosticsFlags CurrentDiagnostics { get; private set; }
        //EX999 public DLMSPM1NetworkStatus NetworkStatus { get; private set; }
        public byte[] PeerMacAddress { get; private set; }
        public PM1RSSI ReceivedRSSI { get; private set; }
        public PM1ERPower PhyTransmittingERPower { get; private set; }
    }
}
