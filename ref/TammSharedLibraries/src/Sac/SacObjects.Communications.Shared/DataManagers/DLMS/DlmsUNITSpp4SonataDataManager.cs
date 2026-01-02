using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.Dlms_UNITS_DataManager.CompactFrames;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUnitsPP4SonataDataManager : Dlms_UNITSpm1_DataManager // DlmsUnitsNbiotDataManager
    {
        public DlmsUnitsPP4SonataDataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone) 
            : base(OFG, RemoteZone)
        {
            ActualLogSources.Clear();
            ActualLogSources.Insert(DlmsObjectId.EventLog2_SONATA, DlmsObjectId.MetrologicalEventCounter, LogSource.metrological);
        }

        protected override ValidityCheck CheckMeasureWithDiagnostic(byte[] status)
        {
            return ValidityCheck.Ok; // Non invalidiamo le letture per i meter H2O Uni-TS.
        }


        //Vecchio DlmsUnitsSonataNbiotDataManager

        protected override CompactFrames.DataPush ExtractCf(byte[] buffer)
        {
            DataPush compactFrame;
            switch (buffer[0])
            {
                case 73:
                    compactFrame = new DataPushOctaveCF73(BaseTime);
                    break;
                case 74:
                    compactFrame = new DataPush_CF74(BaseTime);
                    break;
                default:
                    throw new ArgumentException($"Compact frame {buffer[0]} not implemented yet");
            }
            return compactFrame.Extract(buffer) ? compactFrame : null;
        }


        protected override bool Store_Events(IStrategyResult sr, LogSource src, object[] vResult)
        {
            foreach (object item in vResult)
            {
                //item[0] -> <DoubleLongUnsigned Value='60A7512A' />                                                   UNIX time
                //item[1] -> <LongUnsigned Value='F0' />                                                               Metrological Event code
                //item[2] -> <Unsigned Value='000E' />                                                                 Metrological Event Counter
                //item[3] -> <Structure Qty='0002'><Unsigned Value='00'/><VisibleString Value='00000000'/></Structure> Current Application Association
                //item[4] -> <DoubleLongUnsigned Value='00000800' />                                                   Current Index of Converted Volume
                //item[5] -> <LongUnsigned Value='0800' />                                                             Daily Diagnostic
                if (item is object[])
                {
                    try
                    {
                        object[] x = item as object[];
                        MeterEvent me = new MeterEvent();
                        me.DataEvento = BaseTime.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime((UInt32)x[0]));
                        me.ProgressivoEvento = (UInt16)x[2];
                        UInt16 id = (byte)x[1];
                        me.HexEvento = (id).ToString("X2");
                        me.SourceQueue = (int)src;
                        me.InfoAggiuntive1 = (((UInt32)x[4]) / 1000).ToString("F3");
                        me.InfoAggiuntive2 = GetUserFromEvent(sr.IDTLT, (object[])x[3]);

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
        private string GetUserFromEvent(string idtlt, object[] x)
        {
            try
            {
                return $"[{(byte)x[0]}] {((string)x[1]).Trim('\0')}";
            }
            catch (Exception ex)
            {
                LoggerManager.Debug($"ID {idtlt} - Exception extracting User: {x} {ex.Message}");
            }
            return string.Empty;
        }

        protected override bool LoadCf3(IStrategyResult sr, XmlDocument xDoc)
        {
            object risposta = ExtractObjectValueFromNormalResponse(xDoc, "//Data");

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

        protected override bool LoadCf15(IStrategyResult sr, XmlDocument xDoc)
        {
            return Load_AskEvents(sr, xDoc, LogSource.metrological);
        }


    }
}
