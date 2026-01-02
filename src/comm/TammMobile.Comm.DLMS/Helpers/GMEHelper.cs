using SACObjects.Communications.Protocols;
using System;
using System.Diagnostics;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Helpers
{
    public static class GMEHelper
    {
        public static DlmsData ClockTypedValueForSelectiveAccess = new DlmsStruct(new DlmsData[]{
                                                                                  new DlmsUnsigned(8),
                                                                                  new DlmsOctetString(new byte[] { (byte)0, (byte)0, (byte)1, (byte)0, (byte)0, (byte)255 }),
                                                                                  new DlmsInteger((sbyte)2),
                                                                                  new DlmsUnsigned(0) });

        public static DlmsData ClockTypedValueForLandisSelectiveAccess = new DlmsStruct(new DlmsData[]{
                                                                                        new DlmsLongUnsigned(8),
                                                                                        new DlmsOctetString(new byte[] { (byte)0, (byte)0, (byte)1, (byte)0, (byte)0, (byte)255 }),
                                                                                        new DlmsInteger((sbyte)2),
                                                                                        new DlmsLongUnsigned(0) });


        public static DlmsData BuildClockOctetString(DateTime date)
        {
            DlmsDateTime dlmsDate = new DlmsDateTime(date);

            return new DlmsOctetString((byte)(dlmsDate.Value.Year >> 8),
                                       (byte)(dlmsDate.Value.Year & 0xff),
                                       (byte)dlmsDate.Value.Month,
                                       dlmsDate.Value.DayOfMonth,
                                       (byte)DlmsDateTimeConstants.DayOfWeek.NotSpecified,//DayOfWeek
                                       dlmsDate.Value.Hour,
                                       dlmsDate.Value.Minute,
                                       dlmsDate.Value.Second,
                                       (byte)DlmsDateTimeConstants.Hundred_NotSpecified,//Hundredths
                                       (byte)DlmsDateTimeConstants.Status.NotSpecified,//Deviation
                                       (byte)DlmsDateTimeConstants.Status.NotSpecified,//Deviation
                                       (byte)DlmsDateTimeConstants.Status.NotSpecified);//Status
        }
        
        public static LoadProfileStatusFlags ParseAMRProfileStatus(byte rawValue)
        {
            LoadProfileStatusFlags status = new LoadProfileStatusFlags();

            status.SetFlag(LoadProfileStatusValue.PowerUp, (rawValue & (1 << 0)) != 0);
            status.SetFlag(LoadProfileStatusValue.PowerDown, (rawValue & (1 << 1)) != 0);
            status.SetFlag(LoadProfileStatusValue.LoadProfileReset, (rawValue & (1 << 2)) != 0);
            status.SetFlag(LoadProfileStatusValue.ParametersChanged, (rawValue & (1 << 3)) != 0);
            status.SetFlag(LoadProfileStatusValue.ClockSynchronization, (rawValue & (1 << 4)) != 0);
            status.SetFlag(LoadProfileStatusValue.Overflow, (rawValue & (1 << 5)) != 0);
            status.SetFlag(LoadProfileStatusValue.ClockAdjusted, (rawValue & (1 << 6)) != 0);
            status.SetFlag(LoadProfileStatusValue.Invalid, (rawValue & (1 << 7)) != 0);

            return status;
        }

        public static DateTime getTimestampTraceForActaris(DlmsData[] obj, DateTime currentDateTime, DeviceMeasureSamplingKind samplingKind)
        {
            DLMSDateTime dlmsDateTime;

            for (int i = 0; i < 4; i++)
            {
                DlmsData[] dlmsDT = (DlmsData[])obj[i].Value;

                if (dlmsDT is not null)
                {
                    dlmsDateTime = new DLMSDateTime((byte[])dlmsDT[0].Value);

                    if (dlmsDateTime.Value.Year == 1)
                        break;

                    return dlmsDateTime.Value;
                }
            }

            switch (samplingKind)
            {
                case DeviceMeasureSamplingKind.QuarterHourly:
                    return currentDateTime.AddMinutes(15);
                default:
                    return currentDateTime.AddMinutes(15);
            }
        }

        public static DateTime getTimestampEventForActaris(DateTime currentUnixTime, byte[] date)
        {
            DateTime timestamp;

            if (date[0] != 0xFF && date[1] != 0xFF)
            {
                try
                {
                    //Set Deviation in order to custom date conversion...
                    date[9] = 0x01;
                    date[10] = 0x01;

                    DLMSDateTime dlmsDateTime = new DLMSDateTime(date);
                    timestamp = dlmsDateTime.Value;
                }
                catch (Exception)
                {
                    timestamp = currentUnixTime;
                    Debug.WriteLine("Meter date conversion FAILED! Date associatd to event is previuos event date...");
                }
            }
            else
            {
                try
                {
                    TimeSpan time = new TimeSpan(date[5], date[6], date[7]);
                    timestamp = new DateTime(currentUnixTime.Year, currentUnixTime.Month, currentUnixTime.Day, time.Hours, time.Minutes, time.Seconds);
                }
                catch (Exception)
                {
                    timestamp = currentUnixTime;
                    Debug.WriteLine("Meter date update FAILED! Date associatd to event is previuos event date...");
                }
            }

            return timestamp;
        }

        public static DateTime getTimestampTraceForIskra(DlmsData[] obj, DateTime currentDateTime, DeviceMeasureSamplingKind samplingKind)
        {
            DLMSDateTime dlmsDateTime;

            if (currentDateTime == DateTime.MinValue || obj[0].Value is not null)
            {
                dlmsDateTime = new DLMSDateTime((byte[])obj[0].Value);
                return dlmsDateTime.Value;
            }
            else
            {
                switch (samplingKind)
                {
                    case DeviceMeasureSamplingKind.QuarterHourly:
                        return currentDateTime.AddMinutes(15);
                    default:
                        return currentDateTime.AddMinutes(15);
                }
            }
        }
    }
}
