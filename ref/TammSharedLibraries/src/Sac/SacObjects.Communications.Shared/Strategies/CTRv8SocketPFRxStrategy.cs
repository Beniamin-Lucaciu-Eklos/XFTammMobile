using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SocketPfRxStrategy : CtrV8SocketBaseRxStrategy, ICtrPFHMStrategy
    {
        public CtrV8SocketPfRxStrategy(CtrV8SocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            //Verificare che gli Zonecode che ho qui siano effettivamente nell'enumerativo Zone di timezoneHelper
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8PfDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());

            waitForEndSessionAnswer = true; //in realta' e' inutile perche' e' inizializzato a true anche nella classe CTRBaseStrategy
            SET_CLOCK_MODE = 0;

            ctrV8CommandManager = new CtrV8PfCommandManager(protocol, anagrafica, commands, (CtrV8DataManager)BaseDataMan, IgnoreCondition);

            //Del CTRCommandManager
            ctrV8CommandManager.ExecuteGetValue = ExecuteGetValue;

            //Del CTRV8CommandManager
            ctrV8CommandManager.customPreprocessCommands = CustomPreprocessCommands;
            ctrV8CommandManager.ChooseSeal = ChooseSeal;
            ctrV8CommandManager.SendFirmware = SendFirmware;
            ctrV8CommandManager.sendFirmwareDownloadReset = SendFirmwareDownloadReset;
            ctrV8CommandManager.SendWriteExecutePacket = SendWriteExecutePacket;
        }


        protected override void CustomPreprocessCommands(byte byChannel, byte[] passw, IStrategyResult sr, List<StrategyCommand> commands)
        {
            ModifyApnCommand(passw, sr, commands);
        }

        //L'oggetto E.E.1 è relativo alla Sim On Chip
        //Nel caso in cui venga valorizzato A0.0.7 oppure entrambi gli oggetti l’apparato utilizza la SIM esterna
        private void ModifyApnCommand(byte[] passw, IStrategyResult sr, List<StrategyCommand> commands)
        {
            string[] values = new string[] { "e.e.1", "e.e.2" };
            List<StrategyCommand> apnCommands = commands.Where(c => values.Contains(c.Key.ToLower())).ToList();
            if (apnCommands.Count > 1)
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: processing {apnCommands.Count} APN commands in the same session");

            if (apnCommands.Count > 0)
            {
                //richiedo l'oggetto custom A0.0.7
                bool bResultFilled = false;
                AskForRegister(new CtrObj[] { CtrObj.CustomA007Object }, 0, passw, sr, ref bResultFilled, false);
                string newKey = sr.InternalInfo.SimOnChip ? "E.E.1" : "E.E.2";

                //Verificare se questo foreach che modifica i comandi nella apnCommands sono modificati anche i comandi nella lista originale
                foreach (StrategyCommand cmd in apnCommands)
                {
                    cmd.Key = newKey;
                }
            }
        }


        #region Lettura totalizzatori

        //Questo metodo serve per richiedere il Tot_Vb_g per sostituire il valore sbagliato che arriva con le traces Qb_h
        protected override void AskForMissingTotalizers(CtrObj grandezza, byte byChannel, byte[] passw, DateTime when, IStrategyResult sr)
        {
            //Ho appena chiesto la trace_C della portata devo chiedere anche la trace giornaliera Tot_Vb_g (2.1.3)
            if (grandezza == CtrObj.Qb_h)
            {
                PerformAskForMissingTotalizers(grandezza, byChannel, passw, when, sr);
            }
        }

        #endregion


        protected override void AskForMeterConfigurationParameters(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            base.AskForMeterConfigurationParameters(byChannel, passw, sr, ref bResultFilled);
            //Ho chiesto il riferimento 2, se il riferimento 2 non è valido devo leggere il riferimento 1
            if ((sr.CurrentDeviceConfiguration.SimData == null) || (string.IsNullOrEmpty(sr.CurrentDeviceConfiguration.SimData.TelephoneNumber)) || (string.Compare(sr.CurrentDeviceConfiguration.SimData.TelephoneNumber, "0") == 0) || !SimDataHelper.IsAValidTelNumber(sr.CurrentDeviceConfiguration.SimData.TelephoneNumber))
            {
                AskForRegister(new CtrObj[] { CtrObj.RifTelServer1 }, byChannel, passw, sr, ref bResultFilled, false);
            }
        }


        //Unica differenza con il base è che qui devo richiedere RifTelServer2
        protected override List<CtrObj> GetMeterConfigurationObjectList(string pdr)
        {
            List<CtrObj> ctrObjectList = base.GetMeterConfigurationObjectList(pdr);
            int index = ctrObjectList.IndexOf(CtrObj.RifTelServer1);
            if (index > 0)
            {
                ctrObjectList[index] = CtrObj.RifTelServer2;
            }
            return ctrObjectList;
        }


        protected override void AskForMeterInformation(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            base.AskForMeterInformation(byChannel, passw, sr, ref bResultFilled);

            //Ho chiesto il GSM2, se il GSM2 non è valido devo leggere il GSM1
            if ((!sr.MeterInfo.RadioSignal1.HasValue) || (sr.MeterInfo.RadioSignal1 == -113))
            {
                AskForRegister(new CtrObj[] { CtrObj.GSM1 }, byChannel, passw, sr, ref bResultFilled, false);
            }
        }


        protected override List<CtrObj> GetMeterInformationObjectList(IStrategyResult sr)
        {
            List<CtrObj> ctrObjectList = base.GetMeterInformationObjectList(sr);
            int index = ctrObjectList.IndexOf(CtrObj.GSM1);
            if (index > 0)
            {
                ctrObjectList[index] = CtrObj.GSM2;
            }
            return ctrObjectList;
        }

        //Questo metodo toglie le tabelle dalla lista degli oggetti da chiedere secondo quanto specificato nella
        //appendice B al CTRV20 def 5-2013
        protected override void CustomIdsCorrection(CTRObjectLists objectListsToQuery)
        {
            if ((objectListsToQuery != null) && (meterInfo != null) && (!string.IsNullOrEmpty(meterInfo.CAP)))
            {
                switch (meterInfo.CAP.ToUpper())
                {
                    case "AB1":
                        //Se la classe è AB1 tolgo la DECF e ci metto la DECF1
                        if (objectListsToQuery.tablesList.Contains(CtrStructs.TABLE_DECF))
                        {
                            objectListsToQuery.Remove(CtrStructs.TABLE_DECF);
                            objectListsToQuery.AddStructDataToTableList(CtrStructs.TABLE_DECF1);
                        }

                        //Per gli apparati di classe AB1 devo rimuovere le richieste relative ad oggetti di grandezze misurate.
                        objectListsToQuery.Remove(CtrObj.Qm_1h);
                        //objectListsToQuery.Remove(CTRObj.Tot_Vm_g);
                        //objectListsToQuery.Remove(CTRObj.Tot_Vme_g);     
                        break;

                    case "A2":
                        //Se la classe è A2 tolgo la DECF e ci metto la DECF2
                        if (objectListsToQuery.tablesList.Contains(CtrStructs.TABLE_DECF))
                        {
                            objectListsToQuery.Remove(CtrStructs.TABLE_DECF);
                            objectListsToQuery.AddStructDataToTableList(CtrStructs.TABLE_DECF2);
                        }

                        //Attenzione!! nella appendice B al CTRV20 def 5-2013 si dice che la tabella DEC è 
                        //mandatoria solo per i misuratori di classe A1 (AA1 ed AB1). Se il misuratore non è di 
                        //classe AA1 o AB1 io non chiedo la tabella. In realtà la specifica non dice che nelle 
                        //classi diverse da A1 (AA1 ed AB1) questa non possa essere implementata.
                        objectListsToQuery.Remove(CtrStructs.TABLE_DEC);
                        break;

                    default:
                        //Se la classe è AA1 (o altre) lascio la DECF
                        break;
                }
            }
        }

        protected override void AskForRiltObjects(byte[] passw, ref IStrategyResult sr, ref bool bResultFilled)
        {
            //LoggerManager.Debug($"ID {sr.IDTLT}: DEBUGGGG  RICOMMENTARE LA RICHIESTA DEL PIN");
            //Commento la richiesta del PIN. Se la dovessi scommentare devo anche scommentare la parte di mappatura del parametro in ConfigurazioniDB.UpdatePDRMeterConfigurationCore
            AskForRegister(new CtrObj[] { CtrObj.Pdr, CtrObj.An_CORR, CtrObj.GRPS_DCE2, CtrObj.Pin_DCE2, CtrObj.RifTelServer2 }, 0, passw, sr, ref bResultFilled, false);
            //TraceC
            AskForTrace(true, new CtrObj[] { CtrObj.Tot_Vb_g, CtrObj.Tot_Vme_g }, 1, passw, (byte)TraceCPeriod.period1g, sr, ref bResultFilled);
        }

        #region Metodi per il mobile

        //Custom per FIORENTINI_HM
        public void SendFsostSens(byte[] passw, byte minutes)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
                return;
            }

            CtrV8ExecuteData reqData = ctrv8SocketProtocol.PrepareFSostSensPacket(passw, minutes);
            executeResult = SendWriteExecutePacket(reqData, 0).CommunicRes;
        }

        #endregion Metodi per il mobile
    }

    public class CtrV8PfCommandManager : CtrV8CommandManager
    {
        public CtrV8PfCommandManager(CtrBaseProtocol ctrProtocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands, CtrDataManager ctrDataManager, Func<StrategyCommand, bool> IgnoreCondition) : base(ctrProtocol, anagrafica, commands, ctrDataManager, IgnoreCondition)
        {
        }

        protected override bool GetFirmwareDownloadData(StrategyCommand command, FirmwareDownloadData firmwareDownloadData, IStrategyResult sr)
        {
            firmwareDownloadData.DataReset();
            firmwareDownloadData.mcr.Ticket = command.Ticket;
            firmwareDownloadData.mcr.DataExe = ctrDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);

            int index = 0;
            string[] valueParts = command.Value.Split(';');

            firmwareDownloadData.firmwareFileName = valueParts[index++];
            if (string.IsNullOrEmpty(firmwareDownloadData.firmwareFileName))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Missing firmware file name");
                return false;
            }

            //Negli HM-25 il cia deve essere in ASCII ma gli spazi vuoti devono restare 0x00 e non 0x20
            char[] ciaCharArray = valueParts[index++].ToCharArray();
            if (ciaCharArray.Length > 5)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Invalid CIA length ({ciaCharArray.Length}) in Firmware command");
                return false;
            }
            for (int i = 0; i < 5; i++)
            {
                firmwareDownloadData.cia[i] = i < ciaCharArray.Length ? Convert.ToByte(ciaCharArray[i]) : (byte)0x00;
            }

            //Suppongo che il campo sia formato così: 10.45.0.0 dove i due bytes (10.45) indicano la versione del firmware 
            //metrologico, mentre gli ultimi due bytes(0.0) indicano la versione del firmware HMcomm.  
            //Se si vuole fare lo scaricamento del firmware HMCOMM basta dare una versione firmware dove i due bytes relativi
            //alla versione firmware del metrologico sono a 0.0 mentre i due bytes meno significativi indicano la versione del 
            //HMCOMM.
            bool parsed = true;
            string vfString = valueParts[index++];
            string[] vfParts = vfString.Split('.');
            if (vfParts.Length != 4)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Invalid format for firmware version ({vfString}) in Firmware command");
                return false;
            }

            byte[] vf = new byte[6];
            vf[0] = 0;
            vf[1] = 0;
            for (int i = 0; i < 4; i++)
            {
                parsed = parsed && byte.TryParse(vfParts[i], out vf[i + 2]);
            }
            if (!parsed)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Invalid format for firmware version ({vfString}) in Firmware command");
                return false;
            }

            //////Verifico che sia formalmente corretta. 
            //////Solo una delle due tra la parte H e la parte L deve essere popolata
            ////ushort hPart = (ushort)UintHelper.ByteArrToUInt(vf, 2, 2);
            ////ushort lPart = (ushort)UintHelper.ByteArrToUInt(vf, 4, 2);

            //////Solo una delle due tra la parte H e la parte L deve essere popolata.
            //////Devono essere accettate solo le stringhe di tipo:
            ////    //0.0.0.d
            ////    //0.0.c.0
            ////    //0.0.c.d
            ////    //0.b.0.0
            ////    //a.0.0.0
            ////    //a.b.0.0

            ////if ((hPart * lPart != 0) || (hPart == lPart))
            ////{
            ////    LoggerManager.Warn($"ID {anagrafica.IDTLT}: Invalid format for firmware version ({vfString}) in Firmware command");
            ////    return false;
            ////}


            Array.Copy(vf, firmwareDownloadData.vf, 6);

            //Secondo la documentazione di Fiorentini la identify deve essere uguale agli ultimi 4 bytes 
            //della versione firmware
            Array.Copy(firmwareDownloadData.vf, 2, firmwareDownloadData.identify, 0, 4);



            //Versione in cui si indicano i 6 bytes
            //string vfString = valueParts[index++];
            //if (vfString.Length != 12)
            //{
            //    return false;
            //}
            //byte[] vf = StringByteHelper.StringToByteArray(vfString);
            //Array.Copy(vf, firmwareDownloadData.vf, 6);
            //Array.Copy(firmwareDownloadData.vf, 2, firmwareDownloadData.identify, 0, 4);


            //Verifica che nel comando ci sia anche la identify
            if (valueParts.Length == 5)
            {
                //C'è anche la identify.
                //Se c'è anche la identify deve essere uguale agli ultimi 4 bytes della VF.
                //string identifyString = valueParts[index++];
                index++;
            }
            //Array.Copy(firmwareDownloadData.vf, 2, firmwareDownloadData.identify, 0, 4);


            //anno della data di attivazione
            string[] actDateParts = valueParts[index].Split('/');
            if (!int.TryParse(actDateParts[2], out int year))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Invalid format for activation date ({valueParts[index]}) in Firmware command");
                return false;
            }
            firmwareDownloadData.activationDate[0] = (byte)(year - 2000);

            //mese della data di attivazione
            if (!byte.TryParse(actDateParts[1], out byte month))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Invalid format for activation date ({valueParts[index]}) in Firmware command");
                return false;
            }
            firmwareDownloadData.activationDate[1] = month;

            //giorno della data di attivazione
            if (!byte.TryParse(actDateParts[0], out byte day))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Invalid format for activation date ({valueParts[index]}) in Firmware command");
                return false;
            }
            firmwareDownloadData.activationDate[2] = day;
            return true;
        }

    }
}
