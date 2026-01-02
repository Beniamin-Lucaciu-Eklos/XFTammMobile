using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFStructCreator
    {
        public NBIoTSFStruct CreateStruct(byte[] completePacket)
        {

            NBIoTSFObjId dataID = (NBIoTSFObjId)Abstractions.SharedHelpers.UintHelper.ByteArrToUInt(completePacket, 11, 2);
            byte controlCode = completePacket[9];
            if (NBIotSFObjectInfo.isAResponseToWrite(controlCode))//Risposta ad una write. Mi aspetto un ack.
            {
                switch (dataID)
                {
                    case NBIoTSFObjId.FrmwSegmentDwld:
                        return new NBIoTSFFirmwareSegmentStruct(completePacket);

                    default:
                        return new NBIoTSFAckStruct(completePacket);
                }
            }

            switch (dataID)
            {
                case NBIoTSFObjId.ReportRegistration:
                    return new NBIoTSFReportRegistrationStruct(completePacket);

                case NBIoTSFObjId.ReportReading:
                    return new NBIoTSFReportReadingStruct(completePacket);

                case NBIoTSFObjId.HistoryDay:
                    return new NBIoTSFHistoryDayStruct(completePacket);  //Le tre history servono tutte e tre o basta una? 

                case NBIoTSFObjId.HistoryHour:
                    return new NBIoTSFHistoryHourStruct(completePacket);  //Le tre history servono tutte e tre o basta una? 

                case NBIoTSFObjId.HistoryMonth:
                    return new NBIoTSFHistoryMonthStruct(completePacket);  //Le tre history servono tutte e tre o basta una? 

                //case NBIoTSFObjId.AlertLimit:
                //    return new NBIoTSFAlertLimitStruct(structID);

                //case NBIoTSFObjId.NetParamPrimary:
                //case NBIoTSFObjId.NetParamBackup:
                //    return new NBIoTSFNetworkParamStruct(structID);

                case NBIoTSFObjId.ValveControl:
                    return new NBIoTSFValveControlStruct(completePacket);

                case NBIoTSFObjId.ReadTotalizer:
                    return new NBIoTSFTotalizerStruct(completePacket);

                case NBIoTSFObjId.ReportPeriod:
                    return new NBIoTSFReportPeriodStruct(completePacket);

                case NBIoTSFObjId.MoneyParameter:
                    return new NBIoTSFMoneyParameterStruct(completePacket);
            }

            return null;
        }

    }
}
