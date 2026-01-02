using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsUniTsDataManagerTnv.CompactFrames;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTsSonataNbIoTDataManagerTnv : DlmsUniTspm1DataManagerTnv  //DlmsUniTsNbIoTDataManagerTnv
    {
        public DlmsUniTsSonataNbIoTDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone Zona) : base(OFG, Zona) { }

        protected override DataPush ExtractCf(byte[] buffer)
        {
            DataPush compactFrame;
            switch (buffer[0])
            {
                case 73:
                    compactFrame = new DataPushOctaveCF73(BaseTime);
                    break;
                case 74:
                    compactFrame = new DataPushCF74(BaseTime);
                    break;
                default:
                    throw new ArgumentException($"Compact frame {buffer[0]} not implemented yet");
            }
            return compactFrame.Extract(buffer) ? compactFrame : null;
        }


        protected override bool Store_Events(IStrategyResult sr, LogSource src, object[] vResult)
        {
            foreach (DlmsValueAndType item in vResult as DlmsValueAndType[])
            {
                //item[0] -> <DoubleLongUnsigned Value='60A7512A' />                                                   UNIX time
                //item[1] -> <LongUnsigned Value='F0' />                                                               Metrological Event code
                //item[2] -> <Unsigned Value='000E' />                                                                 Metrological Event Counter
                //item[3] -> <Structure Qty='0002'><Unsigned Value='00'/><VisibleString Value='00000000'/></Structure> Current Application Association
                //item[4] -> <DoubleLongUnsigned Value='00000800' />                                                   Current Index of Converted Volume
                //item[5] -> <LongUnsigned Value='0800' />                                                             Daily Diagnostic
                if (item.value is DlmsValueAndType[])
                {
                    try
                    {
                        DlmsValueAndType[] x = (DlmsValueAndType[])item.value;
                        MeterEvent me = new MeterEvent();
                        me.DataEvento = BaseTime.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime((uint)x[0].value));
                        me.ProgressivoEvento = (byte)x[2].value;
                        UInt16 id = (ushort)x[1].value;
                        me.HexEvento = id.ToString("X2");
                        me.SourceQueue = (int)src;
                        me.InfoAggiuntive1 = (((uint)x[4].value) / 1000).ToString("F3");
                        me.InfoAggiuntive2 = GetUserFromEvent(sr.IDTLT, (DlmsValueAndType[])x[3].value);

                        EgId.EInfoBase EventInformation = GetEventDescription(id, src);
                        me.Descrizione = EventInformation.description;
                        me.InizioFine = EventInformation.fase;
                        me.GlobalID = EventInformation.globalID;
                        sr.Events.Add(me);
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Warn($"ID {sr.IDTLT} - Exception extracting {src} event: {ex.Message}");
                    }
                }
                else
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} - Error extracting {src} events");
                }
            }
            return true;
        }

        private string GetUserFromEvent(string idtlt, DlmsValueAndType[] x)
        {
            try
            {
                return $"[{(byte)x[0].value}] {((string)x[1].value).Trim('\0')}";
            }
            catch (Exception ex)
            {
                LoggerManager.Debug($"ID {idtlt} - Exception extracting User: {x} {ex.Message}");
            }
            return string.Empty;
        }

        protected override bool LoadCF3(IStrategyResult sr, DlmsReceivedData dlmsReceivedData)
        {
            object risposta = dlmsReceivedData.dlmsValueAndType.value;

            if (risposta == null)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Error reading firmware version");
            }
            else
            {
                if (risposta is byte[] r0 && Store_VF_asOctetString(sr, r0, FirmwareCategory.non_metrological))
                    return true;
                LoggerManager.Debug($"ID {sr.IDTLT} - Unexpected parameter in firmware version: {risposta.GetType()}");
            }
            throw new ArgumentException("Failed to extract specific CF3");  //Non posso ritornare false perchè farebbe proseguire la gestione del xDoc
        }

        protected override bool LoadCF15(IStrategyResult sr, DlmsReceivedData dlmsReceivedData)
        {
            return Load_AskEvents(sr, dlmsReceivedData, LogSource.metrological);
        }
    }
}
