using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_UNITSpm1_METERSIT_Strategy : Dlms_UNITSpm1_Strategy
    {
        public Dlms_UNITSpm1_METERSIT_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica)
            : base(protocol, anagrafica)
        {
            //BaseDataMan = new Dlms_UNITSpm1_METERSIT_DataManager(TimeZoneHelper.OFG_STANDARD_GAS, (TimeZoneHelper.Zone)anagrafica.TMZ);
            BaseDataMan = new Dlms_UNITSpm1_METERSIT_DataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            DeviceFirmwareVersion = new Metersit169FirmwareVersion(anagrafica.VF);
        }

        protected override bool DeviceEnabledForShiftClockAdjust(double deltaSeconds)
        {
            // Nelle vecchie versioni il shift clock adjust non era implementato
            // Testata sulla 308 e quindi applicata dalla 308 in poi
            return DeviceFirmwareVersion.IsAtLeast('U', 308);
        }

        protected override bool BuildPacketsFor_CF15(PreProtected_Get_CF15 mcr)
        {
            if (mcr.FromSelectiveAccess.HasValue && mcr.ToSelectiveAccess.HasValue)
            {
                System.Xml.XmlDocument unused;
                AskRangedSelectiveAccess(
                    DlmsObjectId.CompactFrame15,
                    DlmsObjectId.MetrologicalEventCounter,
                    DlmsAttributeId.Attr2,
                    mcr.FromSelectiveAccess,
                    mcr.ToSelectiveAccess,
                    out unused);
            }
            else
            {
                object unused;
                AskValue(DlmsObjectId.CompactFrame15, DlmsAttributeId.Attr2, out unused);
            }
            return true;
        }

        protected override bool BuildPacketsFor_DisconnectControl(PreProtected_DisconnectControl mcr)
        {

            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            try
            {
                switch (mcr.Operation.ToUpper())
                {
                    case "CC":
                        //Comando Chiusura
                        //Date and time for valve disconnection
                        {
                            Dlms_UNITSpxx_DataManager.DlmsScript script = new Dlms_UNITSpxx_DataManager.DlmsScript("0.0.10.0.106.255", (UInt16)(mcr.ClosingWithSnapshot ? 3 : 1)); //rimettere 3:1 se risolto
                            SendSetRequest(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList);

                            List<DlmsDataParameter> x = Dlms_UNITS_Strategy.BuildParametersForActivationDate(mcr.ActivationDate);
                            SendSetRequest(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x);
                            //Siccome la richiesta di CF20 non viene più fatta, non c'è bisogno di spedire i comandi "perdi tempo"
                            //In questo modo la probabilità che il comando vada in OK è maggiore
                        }
                        break;
                    case "AR":
                        //Abilita riapertura
                        {
                            //Remote reconnection  of the valve
                            Dlms_UNITSpxx_DataManager.DlmsScript script = new Dlms_UNITSpxx_DataManager.DlmsScript("0.0.10.0.106.255", 2);
                            SendSetRequest(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList);

                            DataParametersBuilder parametersList;

                            if (DeviceFirmwareVersion.IsAtLeast('U', 308))
                            {
                                //Ending date and time for the time interval of the valve reconnection
                                parametersList = new DataParametersBuilder();
                                parametersList.Add((UInt16)(mcr.OpenValidityTime == 0 ? 0xFFFE : mcr.OpenValidityTime));
                                SendSetRequest(DlmsObjectId.OpeningCommandDurationValidity, DlmsAttributeId.Attr2, parametersList.Lista);
                            }
                            else
                            {
                                LoggerManager.Warn("ID {0} - PIN validity for Valve Reopening is not implemented in this VF '{1}' (required at least 'U308')", mcr.IDTLT, DeviceFirmwareVersion);
                            }
                            List<DlmsDataParameter> x = BuildParametersForActivationDate(mcr.ActivationDate);
                            SendSetRequest(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x);
                        }
                        break;
                    default:
                        LoggerManager.Warn("ID {0} - Command '{1}' not implemented", mcr.IDTLT, mcr.Operation.ToUpper());
                        lRequests = null;
                        break;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Exception {0} - Message {1}", ex, ex.Message);
                return false;
            }
            return true;
        }

        protected void ReadState()
        {
            object unused;
            AskValue(DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr2, out unused);
            AskValue(DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr3, out unused);
            //DataParametersBuilder dpb = new DataParametersBuilder();
            //MultipleRequestCreate();
            //MultipleRequestAdd(DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr2);
            //MultipleRequestGet();
            //dpb = new DataParametersBuilder();
            //MultipleRequestCreate();
            //MultipleRequestAdd(DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr3);
            //MultipleRequestGet();
            //return true;
        }

        protected override DataParametersBuilder composePushSchedulerList(DlmsDateTime[] SchedulingTimes, DlmsDateTime[] ValidatingTimes)
        {

            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.OpenArray();
            // Alcune wildcard non sono gestite da Metersit
            // Il controllo viene fatto qui e non prima per comodità. Tanto per i MP l'esito della creazione del
            //comando all'MDM viene restituito subito
            //L'unica che rimane è la fine periodo di fatturazione (0xDD) che viene trasformata qui in 
            //"Primo del mese". Anche i normali giorni della settimana rimangono (lunedì, martedì ecc)
            //L'informazione contenuta nel giorno del mese che indica per quanti giorni va spedita viene perso
            foreach (DlmsDateTime ExecutionTime in SchedulingTimes)
            {
                parametersList.OpenStructure();
                parametersList.AddOctetString(ExecutionTime.AsValueForTimeType);
                if (ExecutionTime.dayofweek == 0xDD)  //EOB
                {
                    DlmsDateTime ReplaceDate = new DlmsDateTime(0xFFFF, 0xFF, 1, null, 0, 0, 0, 0, 0, true);
                    parametersList.AddOctetString(ReplaceDate.AsValueForDateType);
                }
                else if (ExecutionTime.dayofweek == 0xFF || ExecutionTime.dayofweek < 8)
                {
                    parametersList.AddOctetString(ExecutionTime.AsValueForDateType);
                }
                else
                {
                    LoggerManager.Error($"{ExecutionTime.dayofweek} is not a valid value for Day of Week for METERSIT_169");
                    throw new Exception();
                }

                parametersList.CloseStructure();
            }

            parametersList.CloseArray();

            return parametersList;
        }

        protected override bool BuildPacketsFor_CF10(PreProtected_CF10 mcr)
        {
            // Il Metersit 169 non implementa la CF10, usiamo le set request
            return BuildPacketsFor_CF10_SetRequest(mcr);
        }



        //Di test per vedere se Image_transfer_enable = true(bisogna creare un comando di Battery Residual)
        //protected override bool BuildPacketsFor_BatteryResidual(PreProtected_BatteryResidual mcr)
        //protected override bool BuildPacketsFor_DataRequest_BatteryResidual()
        //{
        //    DataParametersBuilder dpb = new DataParametersBuilder();
        //    MultipleRequestCreate();
        //    MultipleRequestAdd(DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr2);//image_block_size
        //    MultipleRequestAdd(DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr3); //image_transferred_blocks_status
        //    MultipleRequestAdd(DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr5); //image_transfer_enabled
        //    MultipleRequestAdd(DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr6); //image_transfer status
        //    MultipleRequestAdd(DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr7); //image_to_activate_info
        //    MultipleRequestGet();
        //    return true;
        //}

        protected override bool BuildPacketsFor_EnableFirmwareImageTransfer(PreProtected_EnableFWImageTransfer mcr)
        {
            // Ora la dimensione reale del fimware è ricavata dal campo CIA sul DB

            // Per ora non possiedo una relazione tra la dimensione del file bin nel db e la reale grandezza del firmware
            // Infatti il .bin é 183*1579 = 288957 mentre la grandezza utile del firmware Metersit dice essere 227328
            // L'idea che ogni pacchetto da 183 abbia una head fissa come AEM per il Metersit non funziona
            // Per ora metto brutalmente il valore conosciuto, in seguito si può aggiungere un campo nel DB con il reale valore così da non dover fare tutte le volte il conto
            //if (mcr.FileName == "MeteRSit1478094109-U308-4386.bin")
            //    mcr.FileSize = 227328;
            //else if (mcr.FileName == "RC20fake - MeteRSit1508918153 - BDDB.bin")
            //    mcr.FileSize = 184320;
            //else
            //{
            //    LoggerManager.Error("Metersit_169: BuildPacketsFor_EnableFirmwareImageTransfer: unknown firmware file \"{0}\", could not determine file size! Aborting procedure...", mcr.FileName);
            //    return false;
            //}
            base.BuildPacketsFor_EnableFirmwareImageTransfer(mcr);
            return true;
        }

        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            return BuildImageIdentifierStd4(KDL, Hash, ActivationDate);
        }

        protected override string FirmwareActivationDate(DateTime ActivationDate)
        {
            return Dlms_DataManager.DateToCosemString(ActivationDate.Year, ActivationDate.Month, ActivationDate.Day, (byte)ActivationDate.DayOfWeek);

        }

        protected override bool SetMaintenanceWindows(PreProtected_MaintenanceWindow mcr)
        {
            // Va creata una compact frame 12 per essere sicuri di settare a TRUE l' image_transfer_enable  (0-0:44.0.0.255)

            Dlms_UNITSpxx_DataManager.CompactFrames.MaintenanceWindows_CF12 MaintenanceWindowscf12 = new Dlms_UNITSpxx_DataManager.CompactFrames.MaintenanceWindows_CF12(mcr);

            DataParametersBuilder dpb = new DataParametersBuilder();

            byte[] CF12 = MaintenanceWindowscf12.Create();

            if (CF12 == null)
            {
                return false;
            }
            else
            {
                dpb.AddOctetString(CF12);
            }

            return SendSetRequest(DlmsObjectId.CompactFrame12, DlmsAttributeId.Attr2, dpb.Lista) == DlmsResult.Success;
        }

        protected override void SendFwBlock(string idtlt, byte[] firmware, int n, int size)
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.OpenStructure();
            dpb.AddDoubleLongUnsigned((uint)(n + 1));
            dpb.AddOctetString(firmware.Skip(n * size).Take(size).ToArray());
            dpb.CloseStructure();
            MethodInvoke(ImageTransferID, DlmsMethodId.Method2, dpb.Lista);
        }
    }
}