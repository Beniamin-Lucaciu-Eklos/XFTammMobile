using PersistentStore;
using SACObjects.Abstractions;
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
    public class CtrV8SocketCplRxStrategy : CtrV8SocketBaseRxStrategy
    {
        public CtrV8SocketCplRxStrategy(CtrV8SocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8CplDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());

            waitForEndSessionAnswer = true; //in realta' e' inutile perche' e' inizializzato a true anche nella classe CTRBaseStrategy
            SET_CLOCK_MODE = 0;

            ctrV8CommandManager = new CtrV8CplCommandManager(protocol, anagrafica, commands, (CtrV8CplDataManager)BaseDataMan, IgnoreCondition);

            //Del CtrCommandManager
            ctrV8CommandManager.ExecuteGetValue = ExecuteGetValue;

            //Del CtrV8CommandManager
            ctrV8CommandManager.customPreprocessCommands = CustomPreprocessCommands;
            ctrV8CommandManager.ChooseSeal = ChooseSeal;
            ctrV8CommandManager.SendFirmware = SendFirmware;
            ctrV8CommandManager.sendFirmwareDownloadReset = SendFirmwareDownloadReset;
            ctrV8CommandManager.SendWriteExecutePacket = SendWriteExecutePacket;

            ctrCommandManager.fillCmdByteArray = FillCmdByteArray;
        }

        protected override void CustomIdsCorrection(CTRObjectLists objectListsToQuery)
        {
            if ((objectListsToQuery != null) && (meterInfo != null) && (!string.IsNullOrEmpty(meterInfo.CAP)))
            {
                switch (meterInfo.CIA.ToUpper())
                {
                    case "10G25":
                    case "6G16":
                    case "EG10":
                    case "EG16":
                    case "EG25":
                        objectListsToQuery.Remove(CtrObj.P_h);
                        objectListsToQuery.Remove(CtrObj.T_h);
                        if (meterInfo.CAP == "AB1")
                        {
                            objectListsToQuery.AddCtrObjToTraceCDList(CtrObj.Tot_Vbe_g);
                        }
                        else
                        {
                            objectListsToQuery.AddCtrObjToTraceCDList(CtrObj.Tot_Vme_g);
                        }
                        break;
                    default:
                        break;
                }

                //Per gli apparati di classe AB1 devo rimuovere le richieste relative ad oggetti di grandezze misurate.
                switch (meterInfo.CAP.ToUpper())
                {
                    case "AB1":
                        objectListsToQuery.Remove(CtrObj.Qm_1h);
                        break;
                    default:
                        break;
                }
            }
        }

        private bool IsEcor3Family()
        {
            return ((CtrV8CplDataManager)BaseDataMan).IsEcor3Family(((CtrV8CplDataManager)BaseDataMan).CCODE);
        }

        //Attenzione!! in CPL (non ecor4) l'oggetto F.5.1 non e' usato per recuperare le ore di utilizzo delle
        //batterie come vorrebbe la specifica di protocollo, ma e' usato per recuperare il tempo di batteria residua.
        //M1 e' riferito alla carica residua della batteria convertitore, M4 e' riferito alla carica residua della batteria modem
        //Negli Ecor 4 invece si segue lo standard CTR.
        protected override void AskForMeterInformation(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                if (!identExtracted)
                {
                    //Non ho ottenuto la ALL_PA dalla risposta alla identification
                    AskForRegister(new CtrObj[] { CtrObj.ALL_PA }, byChannel, passw, sr, ref bResultFilled, false);
                }

                //Qui confido che durante la idendification, o nella precedente richiesta, il CIA sia stato valorizzato,
                //ma cosa devo fare se non è così? Se non conosco il CIA non ha senso andare a chiedere la durata delle 
                //batterie perchè non so quale oggetto andare a chiedere.
                if (executeResult == MeterCommunicationResult.OK_OK)
                {
                    List<CtrObj> ctrObjectList = new List<CtrObj>();
                    //Attenzione! altra differenza tra ecor3 ed ecor4. In ecor3 il tipo di apparato era memorizzato in CCODE mentre in ecor4 è 
                    //più correttamente memorizzato in CIA.                    
                    if (IsEcor3Family())
                    {
                        //Negli ecor3 ("ecor3" "ecor3 top" ed "ecor3 evo") devo leggere le ore di utilizzo della batteria  
                        ctrObjectList.Add(CtrObj.BatterieOreUtilizzo);
                    }
                    else
                    {
                        //Tutti gli altri rispettano il protocollo
                        ctrObjectList.Add(CtrObj.BatterieAutonomiaResidua);
                    }
                    ctrObjectList.Add(CtrObj.GSM1);

                    CtrObj[] registerBIDs = ctrObjectList.ToArray();
                    AskForRegister(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
                }

                LogTraceActivate(byChannel, passw, sr);
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        #region metodi per l'attivazione delle traces


        protected void LogTraceActivate(byte channel, byte[] passw, IStrategyResult sr)
        {
            //    string[] pdrs = (SacApplication.Current.Options.TraceActivationPDRList ?? string.Empty).Split(';');

            //    if (pdrs.Contains(sr.IDTLT))
            //    {
            //        ReadLogActivationStatus(channel, passw, sr);

            //        if (executeResult == MeterCommunicationResult.OK_OK && sr.MeterInfo.CIA.Contains("G"))
            //        {
            //            //Qui mando due pacchetti. In realtà potrei mandare un pacchetto solo dicendogli di scrivere i due 
            //            //valori nei due registri diversi. Il meccanismo per creare un pacchetto unico c'è nella SendCommands.
            //            //Non lo uso qui. Perchè andrebbe modificato. Per adesso non è importante e lascio così.
            //            SendTraceActivation(CtrObj.Trace_A_h, new CtrObj[] { CtrObj.Qb_h }, channel, passw, sr);
            //            SendTraceActivation(CtrObj.Trace_A_g, new CtrObj[] { CtrObj.Tot_Vb_g, CtrObj.Tot_Vbe_g }, channel, passw, sr);
            //        }
            //        if (executeResult == MeterCommunicationResult.OK_OK && sr.MeterInfo.CIA == "EF4")
            //        {
            //            SendTraceActivation(CtrObj.Trace_A_g, new CtrObj[] { CtrObj.Tot_Vb_g, CtrObj.Tot_Vbe_g }, channel, passw, sr);
            //        }
            //    }
        }

        protected void ReadLogActivationStatus(byte channel, byte[] passw, IStrategyResult sr)
        {
            CtrObj[] objArray = new CtrObj[] { CtrObj.Trace_A_h, CtrObj.Trace_A_g };

            bool bResultFilled = true;
            AskForRegister(objArray, 0, passw, sr, ref bResultFilled, false);
            LoggerManager.Info("ID {0} - Oggetto TraceA_h (15.1.2): 0x{1:X2} - Oggetto TraceA_g (15.1.3): 0x{2:X2}", sr.IDTLT, StringByteHelper.ByteArrayToString(((CPLExtraInfo)sr.InternalInfo).valueOfTraceA_h), StringByteHelper.ByteArrayToString(((CPLExtraInfo)sr.InternalInfo).valueOfTraceA_g));
        }

        //Questo metodo lo scrivo qui per comodità ma visto che gli ObjectID coinvolti sono standard potrei metterlo nella strategia base
        protected void SendTraceActivation(CtrObj objToWrite, CtrObj[] tracesToEnable, byte channel, byte[] passw, IStrategyResult sr)
        {
            //Qui ci vorrebbero dei controlli incrociati per essere sicuri di scrivere gli oggetti giusti nel posto giusto,
            //ossia, sarebbe bello verificare che non si scriva l'oggetto Qb_h nell'elenco di trace giornaliere da abilitare
            //l'elenco delle trace giornaliere dovrebbe contenere solo oggetti di trace giornaliere e l'elenco delle trace
            //orarie dovrebbe contenere solo oggetti di tipo trace oraria.
            //Per adesso ometto il controllo perchè è un po' complicato.

            //Nella documentazione del CTR si dice che ogni object id di abilitazione può contenere fino a 16 traces abiitate.
            //limito a 16 il numero massimo di Ctrobj inviabili.
            int maxNumbOfTraces = 16;
            if (tracesToEnable.Length > maxNumbOfTraces)
                LoggerManager.Warn($"ID {sr.IDTLT} - Trying to enable too many traces. Only the first 16 will be sent to the device ");

            CtrV8WriteRegisterData reqData = new CtrV8WriteRegisterData();
            DateTime validityDate = DateTime.Now;
            byte[] bytesValidityDate = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };
            int index = 0;

            reqData.byPASSW = passw;
            reqData.byDV = bytesValidityDate;
            reqData.byWDB = ctrBaseProtocol.GetNextSessionWriteDataBlock();
            reqData.byPSES = 0;
            reqData.byNrObj = 1;
            reqData.byTypeAttw = 2;

            //Scrivo nel pacchetto l'objectID del register che devo valorizzare
            ushort id = (ushort)objToWrite;
            reqData.SetWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
            reqData.SetWObjectsElementAtIndex((byte)(id & 0xFF), index++);

            //Scrivo nel pacchetto gli objectID delle traces da attivare. Costituiscono il valore da scrivere nell'oggetto.
            for (int i = 0; i < tracesToEnable.Length && i < maxNumbOfTraces; i++)
            {
                id = (ushort)tracesToEnable[i];
                reqData.SetWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.SetWObjectsElementAtIndex((byte)(id & 0xFF), index++);
            }

            executeResult = SendWriteExecutePacket(reqData, channel).CommunicRes;
        }

        #endregion

        protected override bool CustomExceptionCondition(CtrAckNackCodes AckNackCode)
        {
            //Suppongo di aver già recuperato il CIA dal misuratore nella risposta alla identification
            if (meterInfo == null)
                LoggerManager.Debug($"Missing meterInfo in CPL DataManager. Can't access to meter CIA");
            if ((AckNackCode == CtrAckNackCodes.NACK) && (((CtrV8CplDataManager)BaseDataMan).meterInfo?.CIA == "ECOR4"))
            {
                //Se mi arriva un NACK generico da un ECOR4 non aggiungo la TraceMeasure con valore 0 e validità null.
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: ricevuto NACK generico da ECOR4");
                return true;
            }
            return false;
        }


        #region metodi per il download del firmware


        public void FillCmdByteArray(byte[] byteArray, char[] charArray)
        {
            for (int i = 0; i < byteArray.Length; i++)
            {
                byteArray[i] = i < charArray.Length ? Convert.ToByte(charArray[i]) : (byte)0;
            }
        }

        private string ComputeNewVF(FirmwareDownloadData fdd, string currentVF)
        {
            string retVal = string.Empty;
            if ((string.IsNullOrEmpty(fdd.firmwareFileName)) || (string.IsNullOrEmpty(currentVF)))
            {
                return retVal;
            }

            //In FirmwareDownloadData ho la nuova versione firmware come array di bytes:
            //La ricavo sotto forma di stringa
            char[] vfChararray = new char[fdd.vf.Length];
            for (int i = 0; i < fdd.vf.Length; i++)
            {
                vfChararray[i] = Convert.ToChar(fdd.vf[i]);
            }
            string strVf = new string(vfChararray);

            if ((fdd.firmwareFileName.Contains("_MSP_")))
            {
                //Sto scaricando il master                
                retVal = strVf.Substring(0, 4) + currentVF.Substring(4, 2);
            }
            else if ((fdd.firmwareFileName.Contains("_SL_")))
            {
                //Sto scaricando lo slave                
                retVal = currentVF.Substring(0, 4) + strVf.Substring(4, 2);
            }
            else
            {
                return retVal;
            }

            return retVal;
        }

        private void UpdateCRC(FirmwareDownloadData firmwareDownloadData)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - firmwareDownloadData.firmwareFileName: {firmwareDownloadData.firmwareFileName}");
            int startIndex = firmwareDownloadData.firmwareFileName.LastIndexOf('_');
            int endIndex = firmwareDownloadData.firmwareFileName.LastIndexOf('.');
            string strCRC = firmwareDownloadData.firmwareFileName.Substring(startIndex + 1, endIndex - startIndex - 1);
            strCRC = strCRC.Substring(2, strCRC.Length - 2);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - strCRC: {strCRC}");
            firmwareDownloadData.CRC = StringByteHelper.StringToByteArray(strCRC);
        }


        //Questa versione del metodo è scritta in modo che se non trovo i valori da sovrascrivere a quelli arrivati dal comando
        //esco con false ed il comando fallisce
        protected virtual bool UpdateFirmwareDownloadDataStrong(IStrategyResult sr, FirmwareDownloadData firmwareDownloadData)
        {
            //Dalla documentazione CPL:
            //- Impostare nel "VF" la versione intermedia (o definitiva) che si andrà ad ottenere, omettendo gli eventuali caratteri ‘.’
            //- Impostare CIA come da acquisizione al punto precedente, comprensivi anche di eventuali caratteri spaziatori iniziali e finali
            //- Impostare "Identify" come da acquisizione al punto precedente +1
            //- Impostare CRC come da nome del file binario target ricevuto

            //- Impostare nel "VF" la versione intermedia (o definitiva) che si andrà ad ottenere, omettendo gli eventuali caratteri ‘.’
            //La VF è costituita da 6 bytes ed è composta delle versioni delMaster e dello slave: se l'apparato ha versione 1.3.0L.0R
            //vuol dire che il Master ha versione 1.3.0L e lo slave 0R. In questo caso la VF dovrà essere "130L0R" non c'è modo di 
            //calcolare runtime quale deve essere la VF da impostare perchè non si sa se stiamo scaricando la Master o la slave, quindi
            //Questo valore deve essere preso correttamente dal file.


            //Provo a ricavare la VF dal nome del file e dal la vecchia VF. Se non ci riesco esco
            string newVF = ComputeNewVF(firmwareDownloadData, sr.MeterInfo.VF);
            if (string.IsNullOrEmpty(newVF))
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Non sono riuscito a ricavare una nuova VF");
                return false;
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT}: VF ricavata dal nome file e dalla vecchia VF: {newVF}");
            char[] vfCharArray = newVF.ToCharArray();
            if (vfCharArray.Length != 6)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: la VF ricavata dal nome file e dalla vecchia VF non è corretta");
                return false;
            }
            FillCmdByteArray(ctrCommandManager.procedureData.firmwareDownloadData.vf, vfCharArray);



            //- Impostare CIA come da acquisizione al punto precedente, comprensivi anche di eventuali caratteri spaziatori iniziali e finali
            //Posso leggere il CIA dall'apparato e rimettercelo pari pari. Il CIA è nella ALL_PA
            if (string.IsNullOrEmpty(sr.MeterInfo.CIA))
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT}: CIA ricavato dal misuratore non trovato");
                return false;
            }

            LoggerManager.Debug($"ID {anagrafica.IDTLT}: CIA ricavato dal misuratore: {sr.MeterInfo.CIA}");
            char[] ciaCharArray = sr.MeterInfo.CIA.ToCharArray();
            if (ciaCharArray.Length > 5)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT}: CIA ricavato dal misuratore non valido");
                return false;
            }
            FillCmdByteArray(ctrCommandManager.procedureData.firmwareDownloadData.cia, ciaCharArray);




            ////- Impostare "Identify" come da acquisizione al punto precedente +1
            if (UintHelper.ByteArrToUInt(ctrCommandManager.procedureData.firmwareDownloadData.identify, 0, 4) == 0xFFFFFFFF)
            {
                uint newIdentify = sr.InternalInfo.internalSoftware.RunningID + 1;
                ctrCommandManager.procedureData.firmwareDownloadData.identify = BitConverter.GetBytes(UintHelper.SwapUint(newIdentify));
            }


            //- Impostare CRC come da nome del file binario target ricevuto
            UpdateCRC(firmwareDownloadData);

            //firmwareDownloadData.dump();
            return true;
        }

        //Questa versione del metodo è scritta in modo che se non trovo i valori da sovrascrivere a quelli arrivati dal comando utilizzo quelli arrivati dal comando 
        private bool UpdateFirmwareDownloadDataSoft(IStrategyResult sr, FirmwareDownloadData firmwareDownloadData)
        {
            //Dalla documentazione CPL:
            //- Impostare nel "VF" la versione intermedia (o definitiva) che si andrà ad ottenere, omettendo gli eventuali caratteri ‘.’
            //- Impostare CIA come da acquisizione al punto precedente, comprensivi anche di eventuali caratteri spaziatori iniziali e finali
            //- Impostare "Identify" come da acquisizione al punto precedente +1
            //- Impostare CRC come da nome del file binario target ricevuto

            //- Impostare nel "VF" la versione intermedia (o definitiva) che si andrà ad ottenere, omettendo gli eventuali caratteri ‘.’
            //La VF è costituita da 6 bytes ed è composta delle versioni delMaster e dello slave: se l'apparato ha versione 1.3.0L.0R
            //vuol dire che il Master ha versione 1.3.0L e lo slave 0R. In questo caso la VF dovrà essere "130L0R" non c'è modo di 
            //calcolare runtime quale deve essere la VF da impostare perchè non si sa se stiamo scaricando la Master o la slave, quindi
            //Questo valore deve essere preso correttamente dal file.



            //Provo a ricavare la VF dal nome del file e dalla vecchia VF. Se non ci riesco uso quella che è stata specificata nel comando.
            string newVF = ComputeNewVF(firmwareDownloadData, sr.MeterInfo.VF);
            //Se non riesco a ricavare la VF dal file e dalla vecchia VF prendo quella del comando
            if (!string.IsNullOrEmpty(newVF))
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: VF ricavata dal nome file e dalla vecchia VF: {newVF}");
                char[] vfCharArray = newVF.ToCharArray();
                if (vfCharArray.Length == 6)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: Uso la VF ricavata dal nome file e dalla vecchia VF");
                    FillCmdByteArray(ctrCommandManager.procedureData.firmwareDownloadData.vf, vfCharArray);
                }
                else
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: la VF ricavata dal nome file e dalla vecchia VF non è corretta");
                }
            }
            else
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Non sono riuscito a ricavare una nuova VF");
            }


            //- Impostare CIA come da acquisizione al punto precedente, comprensivi anche di eventuali caratteri spaziatori iniziali e finali
            //La CIA posso leggerla dall'apparato e rimettercela pari pari. La CIA la trovo nella ALL_PA
            if (!string.IsNullOrEmpty(sr.MeterInfo.CIA))
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: CIA ricavato dal misuratore: {sr.MeterInfo.CIA}");
                char[] ciaCharArray = sr.MeterInfo.CIA.ToCharArray();
                if (ciaCharArray.Length <= 5)
                {
                    FillCmdByteArray(ctrCommandManager.procedureData.firmwareDownloadData.cia, ciaCharArray);
                }
                else
                {
                    LoggerManager.Error($"ID {anagrafica.IDTLT}: CIA ricavato dal misuratore non valido");
                }
            }
            else
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT}: CIA ricavato dal misuratore non trovato");
            }



            ////- Impostare "Identify" come da acquisizione al punto precedente +1
            //solo se la identify del file è 0xFFFF
            if (UintHelper.ByteArrToUInt(ctrCommandManager.procedureData.firmwareDownloadData.identify, 0, 4) == 0xFFFFFFFF)
            {
                uint newIdentify = sr.InternalInfo.internalSoftware.RunningID + 1;
                ctrCommandManager.procedureData.firmwareDownloadData.identify = BitConverter.GetBytes(UintHelper.SwapUint(newIdentify));
            }



            //- Impostare CRC come da nome del file binario target ricevuto
            UpdateCRC(firmwareDownloadData);

            firmwareDownloadData.Dump();
            return true;
        }


        protected override bool GetPadlInfo(ref PADL padl, byte byChannel, byte[] passw, IStrategyResult sr)
        {
            bool retVal = base.GetPadlInfo(ref padl, byChannel, passw, sr);
            if (retVal == true)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Sovrascrivo i valori del padl letto dal misuratore");
                //padl.trama = 0;  //imposto la trama lunga
                padl.gruppo = 1; //1 segmenti per gruppo
                padl.to_pck = 20;

                //Ho fatto l'override del metodo checkDwldStatusBeforeDwld. Al suo interno verifico la identità del firmware.
                //Nel metodo base per verificare la identità uso il metodo isSameFirmware che verifica che il campo "identify" del firmware
                //che sto scaricando sia diverso da quello del firmware già installato.
                //Nel metodo specializzato invece uso il metodo isSameFirmware che invece verifica l'identità del formware in base ai campo VFM e VFA.

                //Se faccio la verifica della identità del firmware tramite le versioni firmware VFM e VFA (metodo isSameFirmware)e non tramite 
                //la identify (metodo padl.isSamesoftware) allora non è necessario correggere il valore di identify riportato dal PADL.
                //if (fileDownloading == CplFileDownloading.Slave)
                //{
                //    //devo ridurre la identify di 1
                //    uint newIdentify = sr.InternalInfo.internalSoftware.RunningID;
                //    padl.ident = BitConverter.GetBytes(UintHelper.SwapUint(newIdentify));
                //}
                LoggerManager.Debug($"ID {sr.IDTLT} padl dump: {padl}");
            }
            return retVal;
        }

        protected override void FillDataForDownloadInitialization(ref CtrDownloadDataTC data, int fileSize, int numberOfSegments, FirmwareDownloadData firmwareDownloadData)
        {
            base.FillDataForDownloadInitialization(ref data, fileSize, numberOfSegments, firmwareDownloadData);
            //Aggiungo il CRC come richiesto nella documentazione CPL
            data.SetByCodiceElementAtIndex(firmwareDownloadData.CRC[0], 20);
            data.SetByCodiceElementAtIndex(firmwareDownloadData.CRC[1], 21);
        }


        private void AskForAllFirmwareVersions(byte channel, byte[] passw, IStrategyResult sr)
        {
            List<CtrObj> ctrObjectList = new List<CtrObj>();
            CtrObj[] registerBIDs;
            ctrObjectList.Add(CtrObj.VFM);
            ctrObjectList.Add(CtrObj.VFA);
            registerBIDs = ctrObjectList.ToArray();
            bool bResultFilled = true;
            AskForRegister(registerBIDs, 0, passw, sr, ref bResultFilled, false);
        }


        protected override void SendFirmware(byte channel, byte[] passw, IStrategyResult sr)
        {
            //Chiedo VFM e VFA
            AskForAllFirmwareVersions(channel, passw, sr);

            UpdateFirmwareDownloadDataStrong(sr, ctrCommandManager.procedureData.firmwareDownloadData);
            ctrCommandManager.procedureData.firmwareDownloadData.Dump();

            base.SendFirmware(channel, passw, sr);
        }

        #region Override dei metodi chiamati nella sendFirmware


        protected override void CheckDwldStatusBeforeDwld(PADL padl, IStrategyResult sr)
        {
            object objA = sr;
            object objB = ctrCommandManager.procedureData.firmwareDownloadData.firmwareFileName;
            PerformCheckDwldStatusBeforeDwld(objA, objB, padl, sr);
        }

        protected override bool IsSameFirmware(object objA, object objB)
        {
            return IsSameFirmware((IStrategyResult)objA, (string)objB);
        }

        private bool IsSameFirmware(IStrategyResult sr, string fileName)
        {
            //Dal nome del file e dalla conoscenza di quale file sto scaricando ricavo la VFM o VFA che sto scaricando e la confronto con quella vecchia
            string[] parts = fileName.Split('_');
            if ((fileName.Contains("_MSP_")))
            {
                //Sto scaricando il master
                if (parts[3] == sr.InternalInfo.internalSoftware.VFM)
                {
                    return true;
                }
            }
            else if ((fileName.Contains("_SL_")))
            {
                if (parts[4] == sr.InternalInfo.internalSoftware.VFA)
                {
                    return true;
                }
            }
            return false;
        }


        protected override bool SendGroupByTL(List<SegmItem> group, CtrDownloadDataTL downloadData_TL, ushort segment, byte channel, PADL padl)
        {
            bool sent = false;

            const byte maxNumAttempts = 3;
            byte numAttempts = 0;
            byte progressivo = 1;
            //Questo serve per fare in modo che nella ritrasmissione GruppoC abbia effettivamente il valore
            //del numero di segmenti contenuti nel gruppo (prima ci mettevo sempre progressivo che vale 8)
            byte gruppoC = 1;
            byte segmentsInGroup = (byte)group.Count;

            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                while ((sent == false) && (numAttempts < maxNumAttempts))
                {
                    gruppoC = 1;
                    foreach (SegmItem segmentItem in group)
                    {
                        LoggerManager.Debug("ID {0} - *XX* group.IndexOf(segmentArray) = {1}   segmentItem.correctlyReceived = {2}, segmentItem.orderNumber = {3}",
                            anagrafica.IDTLT, group.IndexOf(segmentItem), segmentItem.correctlyReceived, segmentItem.orderNumber);
                        if ((numAttempts == 0) || ((numAttempts > 0) && (segmentItem.correctlyReceived == false)))
                        {
                            downloadData_TL.byWDB = ctrBaseProtocol.GetNextSessionWriteDataBlock();
                            //Se uso (byte)group.Count e progressivo ho che nella trasmissione normale MA ANCHE NELLA RITRASMISSIONE gruppoS 
                            //e' 8 e gruppoC e' il numero d'ordine all'interno del gruppo. 
                            //downloadData_TL.byGruppoS = (byte)group.Count;
                            //downloadData_TL.byGruppoC = progressivo;

                            //Se uso segmentsInGroup e gruppoC ho che nella trasmissione normale gruppoS e' 8 e gruppoC e' il numero d'ordine
                            //all'interno del gruppo. Nella ritrasmissione gruppoS e' pari al numero di segmenti trasmessi mentre gruppoC e' 
                            //ancora il numero d'ordine all'interno del gruppo.
                            downloadData_TL.byGruppoS = segmentsInGroup;
                            downloadData_TL.byGruppoC = gruppoC;

                            downloadData_TL.wSegmento = UintHelper.SwapUshort((ushort)(segment + progressivo - group.Count));
                            downloadData_TL.SetByCodiceArray(segmentItem.segmData);

                            System.Threading.Thread.Sleep(50 * padl.to_pck);

                            //invio il segmento
                            CtrPacket pckD = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 128, channel, downloadData_TL);

                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Preparato messaggio per segmento {1} progressivo={progressivo}/{downloadData_TL.byGruppoS}");
                            ((CtrV8SocketProtocol)ctrBaseProtocol).PackSendTramaLunga(pckD, false);
                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Segmento {UintHelper.SwapUshort(downloadData_TL.wSegmento)} inviato");

                            gruppoC++;
                        }
                        progressivo++;
                    }
                    System.Threading.Thread.Sleep(50 * padl.to_pck);

                    progressivo = 1;

                    //Adesso che ho inviato tutti i segmenti del gruppo attendo l'ack
                    CtrPacket answPack;
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: Attesa risposta di fine gruppo");
                    int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, padl.to_ack * 1000 + AnswerTimeout);
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: Dopo la ReceiveUnpack: nRx: {nRx}");
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.APP_ACK_V8, CtrStructs.NONE);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Ricevuto pacchetto valido di fine gruppo");
                            //qui devo esaminare il pacchetto ack e vedere se ho ricevuto tutti i pacchetti.
                            DwldGroupAckResult AckResult = ((CtrV8DataManager)BaseDataMan).GroupAckExamin(answPack);
                            if (AckResult != null)
                            {
                                if (AckResult.byGruppoR == group.Count)
                                {
                                    //ha ricevuto correttamente tutti i segmenti del gruppo
                                    LoggerManager.Info($"ID {anagrafica.IDTLT}: Ricevuti correttamente tutti i segmenti del gruppo");
                                    sent = true;
                                }
                                else
                                {
                                    bool groupReceived = true;
                                    foreach (SegmItem segmentItem in group)
                                    {
                                        //segmentItem.correctlyReceived = ackResult.isSegmCorrectlyReceived(segmentItem.orderNumber);
                                        segmentItem.correctlyReceived = segmentItem.correctlyReceived || AckResult.IsSegmCorrectlyReceived(segmentItem.orderNumber);
                                        groupReceived = groupReceived && segmentItem.correctlyReceived;
                                        LoggerManager.Debug($"ID {anagrafica.IDTLT}: segmentItem.orderNumber: {segmentItem.orderNumber} segmentItem.correctlyReceived: {segmentItem.correctlyReceived}");

                                        if (AckResult.IsSegmCorrectlyReceived(segmentItem.orderNumber))
                                        {
                                            segmentsInGroup--;
                                        }
                                    }
                                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: groupReceived: {groupReceived}");
                                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: segmentsInGroup: {segmentsInGroup}");
                                    sent = groupReceived;

                                    //ctrCommandManager.procedureData.firmwareDownloadData.downloadedSegments = (int)ackResult.wLastSegmReceived;
                                    //LoggerManager.Debug("ID {0} Percentuale di avanzamento: {1:0.0}%",
                                    //    anagrafica.IDTLT,
                                    //    ((float)ctrCommandManager.procedureData.firmwareDownloadData.downloadedSegments /
                                    //    (float)ctrCommandManager.procedureData.firmwareDownloadData.totalSegments) * (float)100);
                                }

                                ctrCommandManager.procedureData.firmwareDownloadData.downloadedSegments = (int)AckResult.wLastSegmReceived;
                                LoggerManager.Debug("ID {0}: Percentuale di avanzamento: {1:0.0}%",
                                    anagrafica.IDTLT,
                                    ((float)ctrCommandManager.procedureData.firmwareDownloadData.downloadedSegments /
                                    (float)ctrCommandManager.procedureData.firmwareDownloadData.totalSegments) * (float)100);
                            }
                        }
                        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                        {
                            //Customizzazione CPL per la ricezione di un NACK. I CPL inviano il Nack quando non hanno ricevuto il segmento
                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Ricevuto pacchetto di tipo Nack di fine gruppo; per CPL vuol dire che non ho ricevuto l'unico segmento");

                            foreach (SegmItem segmentItem in group)
                            {
                                segmentItem.correctlyReceived = false;
                                LoggerManager.Debug($"ID {anagrafica.IDTLT}: segmentItem.orderNumber: {segmentItem.orderNumber} segmentItem.correctlyReceived: {segmentItem.correctlyReceived}");
                                //segmentsInGroup--;
                            }

                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: groupReceived: false");
                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: segmentsInGroup: {segmentsInGroup}");
                            sent = false;

                            LoggerManager.Debug("ID {0}: Percentuale di avanzamento: {1:0.0}%",
                                anagrafica.IDTLT,
                                ((float)ctrCommandManager.procedureData.firmwareDownloadData.downloadedSegments /
                                (float)ctrCommandManager.procedureData.firmwareDownloadData.totalSegments) * (float)100);
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {anagrafica.IDTLT}: Ricevuto pacchetto non di tipo Ack o Nack di fine gruppo; procedura di download abortita");
                            ctrCommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            break; //Esco dal while, non faccio nemmeno un secondo tentativo
                        }
                    }
                    else
                    {
                        //qui non devo mettere ctrCommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                        //perchè potrebbe essere scaduto il timeout, nel qual caso deve restare
                        //ctrCommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InProgress;
                        executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                        break;
                    }
                    if (sent == false)
                    {
                        numAttempts++;

                        if (numAttempts == maxNumAttempts)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Download del gruppo fallito. Interrompo il download.");
                        }
                        else
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Alcuni segmenti non ricevuti. Tento un nuovo invio.");
                        }
                    }
                }
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT}: Per un errore di tipo {executeResult} non avvio il download del gruppo.");
            }

            return sent;
        }

        #endregion


        #endregion


        public override IStrategyResult CreateStrategyResult()
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            sr.InternalInfo = new CPLExtraInfo();
            return sr;
        }

        //Aggiungo il Riftel4 agli elementi da leggere nelle periodiche
        protected override List<CtrObj> GetMeterConfigurationObjectList(string pdr)
        {
            List<CtrObj> ctrObjectList = base.GetMeterConfigurationObjectList(pdr);
            ctrObjectList.Add(CtrObj.RifTelSAC4);
            return ctrObjectList.OrderBy(x => x).ToList();
        }

        protected override void UpdateEventMapper(IStrategyResult sr)
        {
            if (sr?.MeterInfo?.CIA == "ECOR4")
            {
                DeviceEventsInfoMapper tmpEventsMapper = DeviceEventsMapper.GetCtrMapperByCia(sr.MeterInfo.CIA);
                if (tmpEventsMapper != null)
                {
                    BaseDataMan.EventsInfoMapper = tmpEventsMapper;
                    LoggerManager.Info($"ID {sr.IDTLT}: EventMapper updated to {BaseDataMan.EventsInfoMapper.GetType()}");
                }
            }
        }
    }

    public class CtrV8CplCommandManager : CtrV8CommandManager
    {
        public CtrV8CplCommandManager(CtrBaseProtocol ctrProtocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands, CtrDataManager ctrDataManager, Func<StrategyCommand, bool> IgnoreCondition) : base(ctrProtocol, anagrafica, commands, ctrDataManager, IgnoreCondition)
        {
        }

        protected override List<CtrV8Command> GetCommandsDataListFromCommands(List<StrategyCommand> commands, ref StatoComando esito)
        {
            if (((CtrV8CplDataManager)ctrDataManager).IsEcor3FamilyVF403())
            {
                for (int i = 0; i < commands.Count; i++)
                {
                    //Nel caso famiglia Ecor3 e versione Firmware 4.02 sostituisco la chiave E.3.1 con la E.3.4
                    if (commands[i].Key.ToUpper() == "E.3.1")
                    {
                        commands[i].Key = "E.3.4";
                    }
                }
            }

            return base.GetCommandsDataListFromCommands(commands, ref esito);
        }
    }
}
