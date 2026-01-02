using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.DataManager;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;

namespace TammMobile.Comm.Ctr.HAL.Strategies
{
    public class CTRV8_Socket_CPL_Rx_Strategy : CTRV8_Socket_Base_Rx_Strategy
    {
        protected new const int IndicativeNumberOfTraceRequests = 16;
        //private CplFileDownloading fileDownloading = CplFileDownloading.None;

        public CTRV8_Socket_CPL_Rx_Strategy(CTRV8SocketProtocol protocol, StrategyRegistry anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new CTRV8_CPL_DataManager();
            waitForEndSessionAnswer = true; //in realta' e' inutile perche' e' inizializzato a true anche nella classe CTRBaseStrategy
            SET_CLOCK_MODE = 0;
        }


        protected override void customIdsCorrection(CTRObjectLists objectListsToQuery)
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
                        objectListsToQuery.Remove(CTRObj.PH);
                        objectListsToQuery.Remove(CTRObj.TH);
                        if (meterInfo.CAP == "AB1")
                        {
                            objectListsToQuery.addCtrObjToTraceCDList(CTRObj.TotVbeG);
                        }
                        else
                        {
                            objectListsToQuery.addCtrObjToTraceCDList(CTRObj.TotVmeG);
                        }
                        break;
                    default:
                        break;
                }
            }
        }



        protected override List<object> FetchWriteRegisterVoluntaryIssues(CTRObj[] traceBIDs, CTRObj[] traceCBIDs)
        {
            if (traceCBIDs.Length == 0)
                return null;

            List<object> writeRegisterDataList = new List<object>();
            const int maxNumberOfIDs = 6;
            //TODO: Spont#1 e Spont#2 sono definite solo fino a CTR ver.2
            //Nella 8 ci sono 5 Spont_x diferenti, una per profilo, da usare in base al profilo con cui è stata effettuata la connessione
            CTRObj[] objIDsVoluntaries = new CTRObj[] { CTRObj.CfgSpontanee0, CTRObj.CfgSpontanee1 };
            string[] valuesOfVoluntaries = new string[objIDsVoluntaries.Length];

            int voluntaryIndex = 0;
            int paramIndex = 0;
            foreach (CTRObj objParam in traceCBIDs)
            {
                if (paramIndex == maxNumberOfIDs)
                {
                    paramIndex = 0;
                    voluntaryIndex++;
                    if (voluntaryIndex == objIDsVoluntaries.Length)
                    {
                        //TODO: log
                        break;
                    }
                }

                string strObjParamId = CTRObjVal.ConvertObjectIdToString(objParam);
                if (paramIndex == 0)
                    valuesOfVoluntaries[paramIndex] = strObjParamId;
                else
                    valuesOfVoluntaries[paramIndex] += ";" + strObjParamId;
            }

            for (voluntaryIndex = 0; voluntaryIndex < objIDsVoluntaries.Length; ++voluntaryIndex)
            {
                if (valuesOfVoluntaries[voluntaryIndex] == null)
                    break;
                CTRQ_WriteRegisterData reqData = PrepareWriteRegisterData(0);
                byte[] valueParam = BaseDataMan.FormatValue(objIDsVoluntaries[voluntaryIndex], valuesOfVoluntaries[voluntaryIndex]);
                if (valueParam == null)
                {
                    throw new ArgumentException("Unsupported value type for object 0x" + ((ushort)objIDsVoluntaries[voluntaryIndex]).ToString("X4"));
                }
                ushort idVoluntary = (ushort)objIDsVoluntaries[voluntaryIndex];
                reqData.setWObjectsElementAtIndex((byte)((idVoluntary >> 8) & 0xFF), 0);
                reqData.setWObjectsElementAtIndex((byte)(idVoluntary & 0xFF), 1);

                //Array.Copy(valueParam, 0, reqData.wObjects, 2, valueParam.Length);
                for (int i = 0; i < valueParam.Length; i++)
                {
                    reqData.setWObjectsElementAtIndex(valueParam[i], 2 + i);
                }

                reqData.byNrObj++;
                writeRegisterDataList.Add(reqData);
            }

            return writeRegisterDataList;
        }

        //Attenzione!! in CPL (non ecor4) l'oggetto F.5.1 non e' usato per recuperare le ore di utilizzo delle
        //batterie come vorrebbe la specifica di protocollo, ma e' usato per recuperare il tempo di batteria residua.
        //M1 e' riferito alla carica residua della batteria convertitore, M4 e' riferito alla carica residua della batteria modem
        //Negli Ecor 4 invece si segue lo standard CTR.
        protected override void AskForMeterInformation(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("ID {0} - Inizio metodo", sr.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    List<CTRObj> ctrObjectList = new List<CTRObj>();
                    CTRObj[] registerBIDs;
                    if (identExtracted == false)
                    {
                        //Non ho ottenuto la AllPa dalla risposta alla identification
                        ctrObjectList.Add(CTRObj.AllPa);
                        registerBIDs = ctrObjectList.ToArray();
                        AskForCategoryRegisterAnyAux(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
                    }

                    //Qui confido che durante la idendification, o nella precedente richiesta, il CIA sia stato valorizzato,
                    //ma cosa devo fare se non è così? Se non conosco il CIA non ha senso andare a chiedere la durata delle 
                    //batterie perchè non so quale oggetto andare a chiedere.
                    if (executeResult == CommunicationResult.OK)
                    {
                        //Attenzione! altra differenza tra ecor3 ed ecor4. In ecor3 il tipo di apparato era memorizzato in CCODE mentre in ecor4 è 
                        //più correttamente memorizzato in CIA. Verifrico il CIA per stabilire se è ecor4 oppure no.
                        if (sr.MeterInfo.CIA == "ECOR4")
                        {
                            //Su ecor4 la viene utilizzato correttamente l'oggetto BatterieAutonomiaResidua (Solo M1 è popolato.)
                            ctrObjectList.Add(CTRObj.BatterieAutonomiaResidua);
                        }
                        else
                        {
                            //Su tutti gli altri invece la durata della batteria è contenuta in BatterieOreUtilizzo
                            ctrObjectList.Add(CTRObj.BatterieOreUtilizzo);
                        }
                        registerBIDs = ctrObjectList.ToArray();
                        AskForCategoryRegisterAnyAux(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
                    }

                    //Invio del comando per il ripristino della visibilità di PH eTH
                    if (executeResult == CommunicationResult.OK)
                    {
                        string[] pdrArray81BCustom = new string[] { "15441000140166", "15441000058404", "15441000062231", "15441000121084", "15441000057876", "15441000056393", "15441000116668", "15441000128183", "16360000000261", "15441000128338", "16360000000955", "15441000058221", "15441000274912", "15441000144010", "16360000000461",
                            "16360000001200", "15442000323704", "16360000000863", "15441000216966", "15441000055804", "16360000001262", "16360000000855", "15441000271344", "16360000000772", "04340020111981", "04340020103372","15350001001032","15350001001828","15350001005141"
                        };
                        if ((pdrArray81BCustom != null) && (pdrArray81BCustom.Contains(sr.CODUTE)))
                        {
                            write81B0CustomObject(2, byChannel, passw);
                        }
                    }

                    //Invio del comando per il ripristino del flag di validità
                    if (executeResult == CommunicationResult.OK)
                    {
                        string[] pdrArrayInvalidDataFlag = new string[] { "15441000057111", "15441000061417", "15441000285236", "15442000307042", "15442000361953", "15442000381390", "15442000395201" };
                        if ((pdrArrayInvalidDataFlag != null) && (pdrArrayInvalidDataFlag.Contains(sr.CODUTE)))
                        {
                            invalidFlagLower(byChannel, passw, sr);
                        }
                    }
                }
                else
                {
                    LoggerManager.Info("ID {0} - Per un errore di tipo {1} non eseguo il metodo.", sr.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("ID {0} - Fine metodo", sr.CODUTE);
            }
        }

        protected override bool customExceptionCondition(CTRAckNackCode AckNackCode)
        {
            //Suppongo di aver già recuperato il CIA dal misuratore nella risposta alla identification
            if ((AckNackCode == CTRAckNackCode.Nack) && (((CTRV8_CPL_DataManager)BaseDataMan).CPL_CIA == "ECOR4"))
            {
                //Se mi arriva un NACK generico da un ECOR4 non aggiungo la TraceMeasure con valore 0 e validità null.
                LoggerManager.Debug("ID {0} - ricevuto NACK generico da ECOR4", anagrafica.CODUTE);
                return true;
            }
            return false;
        }


        #region metodi per il download del firmware


        protected override void fillCmdByteArray(byte[] byteArray, char[] charArray)
        {
            for (int i = 0; i < byteArray.Length; i++)
            {
                byteArray[i] = i < charArray.Length ? Convert.ToByte(charArray[i]) : (byte)0;
            }
        }

        private string computeNewVF(string filename, string currentVF)
        {
            string retVal = string.Empty;
            if ((string.IsNullOrEmpty(filename)) || (string.IsNullOrEmpty(currentVF)))
            {
                return retVal;
            }

            string vfFormFileName = string.Empty;
            if ((filename.Contains("_MSP_")))
            {
                //Sto scaricando il master
                //fileDownloading = CplFileDownloading.Master;
                vfFormFileName = filename.Substring(filename.LastIndexOf("_MSP_") + 5, 4);
                retVal = vfFormFileName + currentVF.Substring(4, 2);
            }
            else if ((filename.Contains("_SL_")))
            {
                //Sto scaricando lo slave
                //fileDownloading = CplFileDownloading.Slave;
                vfFormFileName = filename.Substring(filename.LastIndexOf("_SL_") + 4, 2);
                retVal = currentVF.Substring(0, 4) + vfFormFileName;
            }
            else
            {
                return retVal;
            }

            return retVal;
        }

        private void updateCRC(FirmwareDownloadData firmwareDownloadData)
        {
            LoggerManager.Debug("ID {0} - firmwareDownloadData.firmwareFileName = {1}", anagrafica.CODUTE, firmwareDownloadData.firmwareFileName);
            int startIndex = firmwareDownloadData.firmwareFileName.LastIndexOf('_');
            int endIndex = firmwareDownloadData.firmwareFileName.LastIndexOf('.');
            string strCRC = firmwareDownloadData.firmwareFileName.Substring(startIndex + 1, endIndex - startIndex - 1);
            strCRC = strCRC.Substring(2, strCRC.Length - 2);
            LoggerManager.Debug("ID {0} - strCRC = {1}", anagrafica.CODUTE, strCRC);
            firmwareDownloadData.CRC = StringByteHelper.StringToByteArray(strCRC);
        }


        //Questa versione del metodo è scritta in modo che se non trovo i valori da sovrascrivere a quelli arrivati dal comando
        //esco con false ed il comando fallisce
        private bool updateFirmwareDownloadDataStrong(StrategyResult sr, FirmwareDownloadData firmwareDownloadData)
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
            string newVF = computeNewVF(firmwareDownloadData.firmwareFileName, sr.MeterInfo.VF);
            if (string.IsNullOrEmpty(newVF))
            {
                LoggerManager.Debug("ID {0} - Non sono riuscito a ricavare una nuova VF", anagrafica.CODUTE);
                return false;
            }
            LoggerManager.Debug("ID {0} - VF ricavata dal nome file e dalla vecchia VF = {1}", anagrafica.CODUTE, newVF);
            char[] vfCharArray = newVF.ToCharArray();
            if (vfCharArray.Length != 6)
            {
                LoggerManager.Debug("ID {0} - la VF ricavata dal nome file e dalla vecchia VF non è corretta", anagrafica.CODUTE);
                return false;
            }
            fillCmdByteArray(procedureData.firmwareDownloadData.vf, vfCharArray);



            //- Impostare CIA come da acquisizione al punto precedente, comprensivi anche di eventuali caratteri spaziatori iniziali e finali
            //Posso leggere il CIA dall'apparato e rimettercelo pari pari. Il CIA è nella AllPa
            if (string.IsNullOrEmpty(sr.MeterInfo.CIA))
            {
                LoggerManager.Error("ID {0} - CIA ricavato dal misuratore non trovato", anagrafica.CODUTE);
                return false;
            }

            LoggerManager.Debug("ID {0} - CIA ricavato dal misuratore: {1}", anagrafica.CODUTE, sr.MeterInfo.CIA);
            char[] ciaCharArray = sr.MeterInfo.CIA.ToCharArray();
            if (ciaCharArray.Length > 5)
            {
                LoggerManager.Error("ID {0} - CIA ricavato dal misuratore non valido", anagrafica.CODUTE);
                return false;
            }
            fillCmdByteArray(procedureData.firmwareDownloadData.cia, ciaCharArray);




            ////- Impostare "Identify" come da acquisizione al punto precedente +1
            if (UintHelper.ByteArrToUInt(procedureData.firmwareDownloadData.identify, 0, 4) == 0xFFFFFFFF)
            {
                uint newIdentify = sr.InternalInfo.internalSoftware.RunningID + 1;
                procedureData.firmwareDownloadData.identify = BitConverter.GetBytes(UintHelper.SwapUint(newIdentify));
            }


            //- Impostare CRC come da nome del file binario target ricevuto
            updateCRC(firmwareDownloadData);

            firmwareDownloadData.dump();
            return true;
        }

        //Questa versione del metodo è scritta in modo che se non trovo i valori da sovrascrivere a quelli arrivati dal comando utilizzo quelli arrivati dal comando 
        private bool updateFirmwareDownloadDataSoft(StrategyResult sr, FirmwareDownloadData firmwareDownloadData)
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



            //Provo a ricavare la VF dal nome del file e dal la vecchia VF. Se non ci riesco uso quella che è stata specificata nel comando.
            string newVF = computeNewVF(firmwareDownloadData.firmwareFileName, sr.MeterInfo.VF);
            //Se non riesco a ricavare la VF dal file e dalla vecchia VF prendo quella del comando
            if (!string.IsNullOrEmpty(newVF))
            {
                LoggerManager.Debug("ID {0} - VF ricavata dal nome file e dalla vecchia VF: {1}", anagrafica.CODUTE, newVF);
                char[] vfCharArray = newVF.ToCharArray();
                if (vfCharArray.Length == 6)
                {
                    LoggerManager.Debug("ID {0} - Uso la VF ricavata dal nome file e dalla vecchia VF", anagrafica.CODUTE);
                    fillCmdByteArray(procedureData.firmwareDownloadData.vf, vfCharArray);
                }
                else
                {
                    LoggerManager.Debug("ID {0} - la VF ricavata dal nome file e dalla vecchia VF non è corretta", anagrafica.CODUTE);
                }
            }
            else
            {
                LoggerManager.Debug("ID {0} - Non sono riuscito a ricavare una nuova VF", anagrafica.CODUTE);
            }


            //- Impostare CIA come da acquisizione al punto precedente, comprensivi anche di eventuali caratteri spaziatori iniziali e finali
            //La CIA posso leggerla dall'apparato e rimettercela pari pari. La CIA la trovo nella AllPa
            if (!string.IsNullOrEmpty(sr.MeterInfo.CIA))
            {
                LoggerManager.Debug("ID {0} - CIA ricavato dal misuratore: {1}", anagrafica.CODUTE, sr.MeterInfo.CIA);
                char[] ciaCharArray = sr.MeterInfo.CIA.ToCharArray();
                if (ciaCharArray.Length <= 5)
                {
                    fillCmdByteArray(procedureData.firmwareDownloadData.cia, ciaCharArray);
                }
                else
                {
                    LoggerManager.Error("ID {0} - CIA ricavato dal misuratore non valido", anagrafica.CODUTE);
                }
            }
            else
            {
                LoggerManager.Error("ID {0} - CIA ricavato dal misuratore non trovato", anagrafica.CODUTE);
            }



            ////- Impostare "Identify" come da acquisizione al punto precedente +1
            //solo se la identify del file è 0xFFFF
            if (UintHelper.ByteArrToUInt(procedureData.firmwareDownloadData.identify, 0, 4) == 0xFFFFFFFF)
            {
                uint newIdentify = sr.InternalInfo.internalSoftware.RunningID + 1;
                procedureData.firmwareDownloadData.identify = BitConverter.GetBytes(UintHelper.SwapUint(newIdentify));
            }



            //- Impostare CRC come da nome del file binario target ricevuto
            updateCRC(firmwareDownloadData);

            firmwareDownloadData.dump();
            return true;
        }


        protected override bool getPADLInfo(ref PADL padl, byte byChannel, byte[] passw, StrategyResult sr, 
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            bool retVal = true;

            retVal = base.getPADLInfo(ref padl, byChannel, passw, sr, sendPacket, receivePacket);
            if (retVal == true)
            {
                LoggerManager.Debug("ID {0} - Sovrascrivo i valori del padl letto dal misuratore", anagrafica.CODUTE);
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
                padl.dump();
            }
            return retVal;
        }

        protected override void fillDataForDownloadInitialization(ref CTR_DownloadData_TC data, int fileSize, int numberOfSegments, FirmwareDownloadData firmwareDownloadData)
        {
            base.fillDataForDownloadInitialization(ref data, fileSize, numberOfSegments, firmwareDownloadData);
            //Aggiungo il CRC come richiesto nella documentazione CPL
            data.setByCodiceElementAtIndex(firmwareDownloadData.CRC[0], 20);
            data.setByCodiceElementAtIndex(firmwareDownloadData.CRC[1], 21);
        }


        private void AskForAllFirmwareVersions(byte channel, byte[] passw, StrategyResult sr)
        {
            List<CTRObj> ctrObjectList = new List<CTRObj>();
            CTRObj[] registerBIDs;
            ctrObjectList.Add(CTRObj.VFM);
            ctrObjectList.Add(CTRObj.VFA);
            registerBIDs = ctrObjectList.ToArray();
            bool bResultFilled = true;
            AskForCategoryRegisterAnyAux(registerBIDs, 0, passw, sr, ref bResultFilled, false);
        }


        protected override void SendFirmware(byte channel, byte[] passw, StrategyResult sr, 
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketShortFrame,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketLongFrame,
            Func<byte[]> receivePacket)
        {
            //Chiedo VFM e VFA
            //  AskForAllFirmwareVersions(channel, passw, sr);
            bool isResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.VFM }, 0, passw, sr, ref isResultFilled, false, sendPacketShortFrame, receivePacket);
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.VFA }, 0, passw, sr, ref isResultFilled, false, sendPacketShortFrame, receivePacket);
            updateFirmwareDownloadDataStrong(sr, procedureData.firmwareDownloadData);

            base.SendFirmware(channel, passw, sr, sendPacketShortFrame, sendPacketLongFrame, receivePacket);

            //if ((procedureData.firmwareDownloadData.mcr.Esito == StatoComando.Ko)||(procedureData.firmwareDownloadData.mcr.Esito == StatoComando.Timeout))
            //    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InEsecuzione;
        }

        protected override bool getFirmwareDownloadData(StrategyCommand command, StrategyResult sr, FirmwareDownloadData firmwareDownloadData)
        {
            firmwareDownloadData.dataReset();
            firmwareDownloadData.mcr.Ticket = command.Ticket;
            int index = 0;
            string[] valueParts = command.Value.Split(';');

            firmwareDownloadData.firmwareFileName = valueParts[index++];
            if (string.IsNullOrEmpty(firmwareDownloadData.firmwareFileName))
            {
                return false;
            }

            firmwareDownloadData.cia = sr.MeterInfo.ByteCIA;
            index++;

            char[] vfCharArray = valueParts[index++].ToCharArray();
            if (vfCharArray.Length > 6)
            {
                return false;
            }
            //for (int i = 0; i < 6; i++)
            //{
            //    firmwareDownloadData.vf[i] = i < vfCharArray.Length ? Convert.ToByte(vfCharArray[i]) : Convert.ToByte(' ');
            //}
            fillCmdByteArray(firmwareDownloadData.vf, vfCharArray);

            //anno della data di attivazione
            string[] actDateParts = valueParts[index++].Split('/');
            for (int i = 0; i < actDateParts.Length; i++)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} actDateParts[{1}] = {2}", anagrafica.CODUTE, i, actDateParts[i]), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            int year = 0;
            if (!ParseHelper.TryParse(actDateParts[2], out year))
            {
                return false;
            }
            firmwareDownloadData.activationDate[0] = (byte)(year - 2000);

            //mese della data di attivazione
            byte month = 0;
            if (!ParseHelper.TryParse(actDateParts[1], out month))
            {
                return false;
            }
            firmwareDownloadData.activationDate[1] = month;

            //giorno della data di attivazione
            byte day = 0;
            if (!ParseHelper.TryParse(actDateParts[0], out day))
            {
                return false;
            }
            firmwareDownloadData.activationDate[2] = day;

            if (valueParts.Length == 7)
            {
                if (!string.IsNullOrEmpty(valueParts[index]))
                {
                    if (valueParts[index].Length != 32)
                    {
                        return false;
                    }
                    firmwareDownloadData.Key = StringByteHelper.StringToByteArray(valueParts[index++]);
                }
                else
                {
                    firmwareDownloadData.Key = null;
                    index++;
                }

                if (!string.IsNullOrEmpty(valueParts[index]))
                {
                    if (valueParts[index].Length != 32)
                    {
                        return false;
                    }
                    firmwareDownloadData.MAC = StringByteHelper.StringToByteArray(valueParts[index++]);
                }
                else
                {
                    index++;
                }
            }

            return true;
        }

        #region Override dei metodi chiamati nella sendFirmware

        //protected override void checkDwldStatusBeforeDwld(PADL padl, StrategyResult sr)
        //{
        //    //Se c'è un check in corso non faccio partire il download
        //    if (padl.status == (byte)padlStatus.Checking)
        //    {
        //        LoggerManager.Debug(string.Format("ID {0} Check in corso, non faccio partire il download.", sr.CODUTE));
        //        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
        //        return;
        //    }

        //    //Se il software che sto cercando di installare non è quello presente sull'apparato allora posso andare avanti
        //    if (!isSameFirmware(sr, procedureData.firmwareDownloadData.firmwareFileName))
        //    {
        //        return;
        //    }

        //    //Se il software che sto cercando di installare è quello presente sull'apparato allora c'è stato un precedente download e devo verificarne il risultato.
        //    if (padl.status == (byte)padlStatus.CheckOk)
        //    {
        //        //In questo caso lo scaricamento è andato a buon fine. Ma il firmware non è ancora stato attivato. 
        //        LoggerManager.Debug(string.Format("ID {0} Firmware scaricato e validato ma non ancora attivato.", sr.CODUTE));
        //        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
        //        return;
        //    }

        //    //L'apparato va nello stato di "Not downloading" quando il firmware viene attivato 
        //    if (padl.status == (byte)padlStatus.NotDownloading)
        //    {
        //        LoggerManager.Debug(string.Format("ID {0} Firmware scaricato validato ed attivato.", sr.CODUTE));
        //        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
        //        return;
        //    }
        //}

        protected override void checkDwldStatusBeforeDwld(PADL padl, StrategyResult sr)
        {
            //Se c'è un check in corso non faccio partire il download
            if (padl.status == (byte)PadlStatus.Checking)
            {
                LoggerManager.Debug("ID {0} - Check in corso, non faccio partire il download.", sr.CODUTE);
                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                return;
            }

            ////L'apparato va nello stato di "Not downloading" quando il firmware viene attivato 
            //if ((padl.status == (byte)padlStatus.NotDownloading) && (isSameFirmware(sr, procedureData.firmwareDownloadData.firmwareFileName)) /*&& (isSameFirmware(procedureData.firmwareDownloadData.identify, sr.InternalInfo.internalSoftware.RunningID))*/)
            //{
            //    //Ho trovato l'apparato nello stato di "Not Downloading" se il firmware che sto scaricando è quello presente 
            //    //sull'apparato allora il download è terminato con successo. Altrimenti devo iniziare il download. 
            //    LoggerManager.Debug("ID {0} - Firmware scaricato validato ed attivato.", sr.CODUTE);
            //    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
            //    return;
            //}


            //L'apparato va nello stato di "Not downloading" quando il firmware viene attivato 
            if (padl.status == (byte)PadlStatus.NotDownloading)
            {
                //Questa condizione va bene sia che il comando provenga dalla coda Inbox che dalla coda Running.
                //Quando viene dalla Inbox vuol dire che sto tentando di scaricare nuovamente lo stesso firmware.
                //In tal caso non avvio lo scaricamento e dico che il comando è stato eseguito.
                //Se invece il comando viene dalla coda Running allora vuol dire che nella chiamata precedente è terminato
                //lo scaricamento ma l'apparato si era femato sulla verifica. Anche in questo caso devo indicare che il 
                //comando è stato eseguito, ma non devo avviare lo scaricamento.
                if (isSameFirmware(sr, procedureData.firmwareDownloadData.firmwareFileName))
                {
                    //Ho trovato l'apparato nello stato di "Not Downloading" se il firmware che sto scaricando è quello presente 
                    //sull'apparato allora il download è terminato con successo. Altrimenti devo iniziare il download. 
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Firmware scaricato validato ed attivato.", sr.CODUTE),
                    LoggerLevel.Debug, LoggerTypes.TextFile);
                    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                    return;
                }
                else
                {
                    //Qui devo discriminare i due casi: 
                    //Se il comando viene dalla Inbox vuol dire che sto iniziando lo scaricamento di un nuovo firmware: uno diverso
                    //da quello che è attivo sul misuratore, quindi devo iniziare un nuovo download.
                    //Se viene dalla Running lo stato è NotDownloading ed il firmware che sto scaricando è diverso da quello attico sul misuratore
                    //significa che è c'era un download in corso ma che è stato interrotto con un comando della Inbox, quindi devo 
                    //interrompere e dare il comando come fallito.
                    if (cmdQueue == CommandQueue.Running)
                    {
                        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Annullato; //Annullato o Ko?
                        return;
                    }
                }
            }


            if (padl.status == (byte)PadlStatus.CheckOk)
            {
                //C'è un firmware che è stato scaricato e non è ancora stato attivato. Non posso sapere se si tratta di un master o uno slave, 
                //posso conoscerne la identify ma non la versione. Non posso identificare con certezza quale è il firmware in attesa di attivazione
                //quindi non posso sapere se sto tentando di scaricare lo stesso firmware, nel qual caso dovrei dichierere riuscito lo scaricamento,
                //o se sto tentando di sovrascriverlo, nel qual caso dovrebbe partire un nuovo download.
                //Tuttavia, se scarico un firmware con data di attivazione nel futuro, lo stato mi va in checkOk ed il meter non interrompe la 
                //comunicazione dopo lo scaricamento, quindi lo stato viene letto nel metodo checkDwldStatusAfterDwld e l'esito del comando viene
                //stabilito subito dopo lo scaricamento, quindi quando cado in questo caso vuol dire che sto cercando di dare un nuovo comando
                //di download firmware prima che si sia attivato il vecchio firmware. Anche se questo dovrebbe essere permesso dalla specifica, 
                //CPL non lo consente, probabilmente perchè, prima di scaricare lo slave, devo essere sicuro che il master si sia attivato, quindi
                //CPL (eg16) impedisce lo scaricamento di un firmware quando ce ne è un'altro in attesa di attivazione. 
                //Perciò, visto il download di un duovo firmware fallirebbe e visto che nel caso di data di attivazione futura non dovremmo 
                //ritrovarci in questo caso perchè l'esito del comando dovrebbe essere stato determinato subito dopo la fine del download,
                //decido che quando trovo check ok dichiaro il download fallito.
                LoggerManager.Info("ID {0} - E' presente un firmware scaricato ed attivato ma in attesa di attivazione. Fermo il download che fallirebbe comunque", sr.CODUTE);
                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                return;
            }
        }

        protected bool isSameFirmware(StrategyResult sr, string fileName)
        {
            //Dal nome del file e dalla conoscenza di quale file sto scaricando ricavo la VFM o VFA che sto scaricando e la confronto con quella vecchia
            //sr.InternalInfo.internalSoftware.VFA 
            string[] parts = fileName.Split(new char[] { '_' });
            if ((fileName.Contains("_MSP_")))
            {
                //Sto scaricando il master
                //fileDownloading = CplFileDownloading.Master;
                if (parts[3] == sr.InternalInfo.internalSoftware.VFM)
                {
                    return true;
                }
            }
            else if ((fileName.Contains("_SL_")))
            {
                //fileDownloading = CplFileDownloading.Slave;
                if (parts[4] == sr.InternalInfo.internalSoftware.VFA)
                {
                    return true;
                }
            }
            return false;
        }


        protected override bool sendGroupByTL(List<SegmItem> group, CTR_DownloadData_TL downloadData_TL, ushort segment, byte channel, PADL padl,
                        Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            bool sent = false;
            LoggerManager.Debug("ID {0} - Inizio metodo", anagrafica.CODUTE);
            try
            {
                const byte maxNumAttempts = 3;
                byte numAttempts = 0;
                byte progressivo = 1;
                //Questo serve per fare in modo che nella ritrasmissione GruppoC abbia effettivamente il valore
                //del numero di segmenti contenuti nel gruppo (prima ci mettevo sempre progressivo che vale 8)
                byte gruppoC = 1;
                dwldGroupAckResult ackResult = new dwldGroupAckResult();
                bool ackArrived = false;
                CTRBaseProtocol protocol = (CTRBaseProtocol)baseProtocol;
                byte segmentsInGroup = (byte)group.Count;

                if (executeResult == CommunicationResult.OK)
                {
                    while ((sent == false) && (numAttempts < maxNumAttempts))
                    {
                        gruppoC = 1;
                        foreach (SegmItem segmentItem in group)
                        {
                            LoggerManager.Debug("ID {0} - *XX* group.IndexOf(segmentArray) = {1}   segmentItem.correctlyReceived = {2}, segmentItem.orderNumber = {3}",
                                anagrafica.CODUTE, group.IndexOf(segmentItem), segmentItem.correctlyReceived, segmentItem.orderNumber);
                            if ((numAttempts == 0) || ((numAttempts > 0) && (segmentItem.correctlyReceived == false)))
                            {
                                downloadData_TL.byWDB = GetNextSessionWriteDataBlock();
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
                                downloadData_TL.setByCodiceArray(segmentItem.segmData);

                                System.Threading.Thread.Sleep(50 * padl.to_pck);

                                //invio il segmento
                                //CTR_DownloadPacket pckD = new CTR_DownloadPacket(CTRBaseProtocol.broadcastAddress, 128, channel, downloadData_TL.structToByteArray());
                                CtrPacket pckD = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 128, channel, downloadData_TL);

                                LoggerManager.Debug("ID {0} - Preparato messaggio CTR_DownloadPacket per segmento {1} progressivo={2}/{3}",
                                    anagrafica.CODUTE, UintHelper.SwapUshort(downloadData_TL.wSegmento), progressivo, downloadData_TL.byGruppoS);

                                sendPacket(pckD, false, protocol);
                                LoggerManager.Debug("ID {0} - Segmento {1} inviato", anagrafica.CODUTE, UintHelper.SwapUshort(downloadData_TL.wSegmento));

                                gruppoC++;
                            }
                            progressivo++;
                        }
                        System.Threading.Thread.Sleep(50 * padl.to_pck);

                        progressivo = 1;

                        //Adesso che ho inviato tutti i segmenti del gruppo attendo l'ack
                        byte[] receivedArray = receivePacket();
                        CtrPacket answPack = new CtrPacket();
                        int nRx = protocol.Unpack(ref answPack, receivedArray, receivedArray.Length);
                        LoggerManager.Debug("ID {0} - Attesa risposta al CTR_DownloadPacket di fine gruppo", anagrafica.CODUTE);
                        ////int nRx = protocol.ReceiveUnpack(ref answPack, padl.to_ack * 1000 + AnswerTimeout);
                        LoggerManager.Debug("ID {0} - Dopo la ReceiveUnpack: nRx = {1}", anagrafica.CODUTE, nRx);
                        if (nRx > 0)
                        {
                            StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAckV8, CTRStruct.None);
                            //////DEBUGGGGGGGGG
                            ////if (UintHelper.SwapUshort(downloadData_TL.wSegmento) > 10)
                            ////{
                            ////    pktStatus = StatoPacchetto.Pacchetto_NACK;
                            ////}
                            //////DEBUGGGGGGGGG
                            if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                            {
                                LoggerManager.Debug("ID {0} - Ricevuto pacchetto valido al CTR_DownloadPacket di fine gruppo", anagrafica.CODUTE);
                                //qui devo esaminare il pacchetto ack e vedere se ho ricevuto tutti i pacchetti.
                                ackArrived = ((CTRV8_DataManager)BaseDataMan).groupAckExamin(answPack, ref ackResult);
                                if (ackArrived == true)
                                {
                                    if (ackResult.byGruppoR == group.Count)
                                    {
                                        //ha ricevuto correttamente tutti i segmenti del gruppo
                                        LoggerManager.Info("ID {0} - Ricevuti correttamente tutti i segmenti del gruppo", anagrafica.CODUTE);
                                        sent = true;
                                    }
                                    else
                                    {
                                        bool groupReceived = true;
                                        foreach (SegmItem segmentItem in group)
                                        {
                                            //segmentItem.correctlyReceived = ackResult.isSegmCorrectlyReceived(segmentItem.orderNumber);
                                            segmentItem.correctlyReceived = segmentItem.correctlyReceived || ackResult.isSegmCorrectlyReceived(segmentItem.orderNumber);
                                            groupReceived = groupReceived & segmentItem.correctlyReceived;
                                            LoggerManager.Debug("ID {0} - segmentItem.orderNumber = {1}, segmentItem.correctlyReceived = {2}", anagrafica.CODUTE,
                                                segmentItem.orderNumber, segmentItem.correctlyReceived);

                                            if (ackResult.isSegmCorrectlyReceived(segmentItem.orderNumber))
                                            {
                                                segmentsInGroup--;
                                            }
                                        }
                                        LoggerManager.Debug("ID {0} - groupReceived = {1}", anagrafica.CODUTE, groupReceived);
                                        LoggerManager.Debug("ID {0} - segmentsInGroup = {1}", anagrafica.CODUTE, segmentsInGroup);
                                        sent = groupReceived;

                                        //procedureData.firmwareDownloadData.downloadedSegments = (int)ackResult.wLastSegmReceived;
                                        //LoggerManager.Debug(string.Format("ID {0} Percentuale di avanzamento: {1:0.0}%",
                                        //    anagrafica.CODUTE,
                                        //    ((float)procedureData.firmwareDownloadData.downloadedSegments /
                                        //    (float)procedureData.firmwareDownloadData.totalSegments) * (float)100));
                                    }

                                    procedureData.firmwareDownloadData.downloadedSegments = (int)ackResult.wLastSegmReceived;
                                    LoggerManager.Debug("ID {0} - Percentuale di avanzamento: {1:0.0}%",
                                        anagrafica.CODUTE,
                                        ((float)procedureData.firmwareDownloadData.downloadedSegments /
                                        (float)procedureData.firmwareDownloadData.totalSegments) * (float)100);
                                }
                            }
                            else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                            {
                                //Customizzazione CPL per la ricezione di un NACK. I CPL inviano il Nack quando non hanno ricevuto il segmento
                                LoggerManager.Debug("ID {0} - Ricevuto pacchetto di tipo Nack al CTR_DownloadPacket di fine gruppo; per CPL vuol dire che non ho ricevuto l'unico segmento", anagrafica.CODUTE);

                                foreach (SegmItem segmentItem in group)
                                {
                                    segmentItem.correctlyReceived = false;
                                    LoggerManager.Debug("ID {0} - segmentItem.orderNumber = {1}, segmentItem.correctlyReceived = {2}", anagrafica.CODUTE,
                                        segmentItem.orderNumber, segmentItem.correctlyReceived);
                                    //segmentsInGroup--;
                                }

                                LoggerManager.Debug("ID {0} - groupReceived = false", anagrafica.CODUTE);
                                LoggerManager.Debug("ID {0} - segmentsInGroup = {1}", anagrafica.CODUTE, segmentsInGroup);
                                sent = false;

                                LoggerManager.Debug("ID {0} - Percentuale di avanzamento: {1:0.0}%",
                                    anagrafica.CODUTE,
                                    ((float)procedureData.firmwareDownloadData.downloadedSegments /
                                    (float)procedureData.firmwareDownloadData.totalSegments) * (float)100);
                            }
                            else
                            {
                                LoggerManager.Warn("ID {0} - Ricevuto pacchetto non di tipo Ack o Nack al CTR_DownloadPacket di fine gruppo; procedura di download abortita", anagrafica.CODUTE);
                                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                                break; //Esco dal while, non faccio nemmeno un secondo tentativo
                            }
                        }
                        else
                        {
                            //qui non devo mettere procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            //perchè potrebbe essere scaduto il timeout, nel qual caso deve restare
                            //procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InEsecuzione;
                            executeResult = protocol.mapReceiveError(nRx);
                            break;
                        }
                        if (sent == false)
                        {
                            numAttempts++;

                            if (numAttempts == maxNumAttempts)
                            {
                                LoggerManager.Debug("ID {0} - Download del gruppo fallito. Interrompo il download.", anagrafica.CODUTE);
                            }
                            else
                            {
                                LoggerManager.Debug("ID {0} - Alcuni segmenti non ricevuti. Tento un nuovo invio.", anagrafica.CODUTE);
                            }
                        }
                    }
                }
                else
                {
                    LoggerManager.Info("ID {0} - Per un errore di tipo {1} non avvio il download del gruppo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("ID {0} - Fine metodo", anagrafica.CODUTE);
            }
            return sent;
        }

        #endregion


        private enum CplFileDownloading
        {
            None,
            Master,
            Slave
        }

        #endregion


        #region Metodo Custom per abbassamento Flag dati invalidi

        //private void invalidFlagLower(byte channel, byte[] passw, StrategyResult sr)
        //{ 
        //    //La procedura per abbassare il flag di consumi anomali deve essere lanciata solo 
        //    //se la diagnostica istantane apresenta solo l'allarme di disallineamento clock
        //    //Se ci fosse qualche altro allarme alzato sarebbe meglio non lanciare la procedura. 
        //    //Quantomeno si dovrebbe verificare caso per caso.

        //    //1)Leggo la diagnostica istantanea e l'oggetto custom 81.A.0 e ne salvo il contenuto.
        //    //  L'oggetto 81.A.0 è formattato come l'oggetto 9.0.9
        //    getDataForInvalidFlagLower(channel, passw, sr);
        //    LoggerManager.Info(string.Format("ID {0} Diagnostica corrente: 0x{1:X4}", sr.CODUTE, ((CPLExtraInfo)sr.InternalInfo).customCplData.diagnosticaCorrente));
        //    LoggerManager.Info(string.Format("ID {0} Oggetto 81.A.0: 0x{1:X2}", sr.CODUTE, ((CPLExtraInfo)sr.InternalInfo).customCplData.valueOf81A0Object));


        //    //2)Verifico che ci sia solo l'allarme di disallineamento clock
        //    if (((CPLExtraInfo)sr.InternalInfo).customCplData.diagnosticaCorrente != 0x40)
        //    {
        //        LoggerManager.Warn(string.Format("ID {0} Diagnostica corrente: {1} non posso eseguire la procedura.", sr.CODUTE, ((CPLExtraInfo)sr.InternalInfo).customCplData.diagnosticaCorrente));
        //        return;
        //    }

        //    //3)Imposto il a 2 il valore dell'oggetto 81.A.0
        //    if (!write81A0CustomObject(2, channel, passw, sr))
        //    {
        //        LoggerManager.Warn(string.Format("ID {0} Scrittura nel registro custom 81.A.0 fallito.", sr.CODUTE));
        //        return;
        //    }

        //    //4)Da profilo administrator devo lanciare la Execute Function 91.A.0 con valore 1
        //    if (!send91A0CustomFunction(channel, passw, sr))
        //    {
        //        LoggerManager.Warn(string.Format("ID {0} Invio del comando custom 91.A.0 fallito.", sr.CODUTE));
        //        return;
        //    }

        //    //4)Ripristino il valore di 81.A.0 che mi ero salvato nel punto 2
        //    if (!write81A0CustomObject(((CPLExtraInfo)sr.InternalInfo).customCplData.valueOf81A0Object, channel, passw, sr))
        //    {
        //        LoggerManager.Warn(string.Format("ID {0} Scrittura nel registro custom 81.A.0 fallito.", sr.CODUTE));
        //        return;
        //    }

        //    //5)Per verifica rileggo la diagnostica istantanea.
        //    getDataForInvalidFlagLower(channel, passw, sr);
        //    LoggerManager.Info(string.Format("ID {0} Diagnostica corrente: 0x{1:X4}", sr.CODUTE, ((CPLExtraInfo)sr.InternalInfo).customCplData.diagnosticaCorrente));
        //    LoggerManager.Info(string.Format("ID {0} Oggetto 81.A.0: 0x{1:X2}", sr.CODUTE, ((CPLExtraInfo)sr.InternalInfo).customCplData.valueOf81A0Object));
        //}

        private bool invalidFlagLower(byte channel, byte[] passw, StrategyResult sr)
        {
            //La procedura per abbassare il flag di consumi anomali deve essere lanciata solo 
            //se la diagnostica istantanea presenta solo l'allarme di disallineamento clock
            //Se ci fosse qualche altro allarme alzato sarebbe meglio non lanciare la procedura. 
            //Quantomeno si dovrebbe verificare caso per caso.

            //0)Visto che la procedura è delicata aggiungo un controllo sulle versioni firmware: per gli Ecor4 deve essere maggioer sella 130L0R
            //e per gli egXX invece deve essere la 111F0R
            //CIA = ECOR4, CCA = CPL, VF = 130L0P
            if ((string.IsNullOrEmpty(sr.MeterInfo.CIA)) || (string.IsNullOrEmpty(sr.MeterInfo.VF)))
            {
                //se mancano la VF o il CIA non posso fare il controllo ed esco.
                LoggerManager.Warn("ID {0} - Non posso determinare la VF od il CIA. Non eseguo la procedura.", sr.CODUTE);
                return false;
            }

            //Controllo ssul CIA e la VF: eseguo la procedura solo per le nuove versioni di firmware e per i CIA ammessi.
            if (!
                (((sr.MeterInfo.CIA == "ECOR4") && (string.Compare(sr.MeterInfo.VF, "130L0R") >= 0)) ||
                (((sr.MeterInfo.CIA == "EG25") || (sr.MeterInfo.CIA == "EG16")) && (string.Compare(sr.MeterInfo.VF, "111F0R") >= 0)))
                )
            {
                LoggerManager.Warn("ID {0} - La VF {1} non è adatta. Non eseguo la procedura.", sr.CODUTE, sr.MeterInfo.VF);
                return false;
            }

            //1)Leggo la diagnostica istantanea e l'oggetto custom 81.A.0 e ne salvo il contenuto.
            //  L'oggetto 81.A.0 è formattato come l'oggetto 9.0.9
            getDataForInvalidFlagLower(channel, passw, sr);
            LoggerManager.Info("ID {0} - Diagnostica corrente: 0x{1:X4}", sr.CODUTE, ((CPLExtraInfo)sr.InternalInfo).customCplData.diagnosticaCorrente);
            LoggerManager.Info("ID {0} - Oggetto 81.A.0: 0x{1:X2}", sr.CODUTE, ((CPLExtraInfo)sr.InternalInfo).customCplData.valueOf81A0Object);


            //2)Verifico che ci sia solo l'allarme di disallineamento clock
            if (((CPLExtraInfo)sr.InternalInfo).customCplData.diagnosticaCorrente != 0x40)
            {
                LoggerManager.Warn("ID {0} - Diagnostica corrente: {1} non posso eseguire la procedura.", sr.CODUTE, ((CPLExtraInfo)sr.InternalInfo).customCplData.diagnosticaCorrente);
                return false;
            }

            bool ok81A0 = false;
            bool ok91A0 = false;
            //3)Imposto a 2 il valore dell'oggetto 81.A.0
            ok81A0 = write81A0CustomObject(2, channel, passw);
            LoggerManager.Info("ID {0} - Modifica del valore del registro custom 81.A.0 {1}.", sr.CODUTE, ok91A0 ? "riuscita" : "fallita");
            if (!ok81A0)
            {
                return false;
            }


            //4)Da profilo administrator devo lanciare la Execute Function 91.A.0 con valore 1
            ok91A0 = send91A0CustomFunction(channel, passw, sr);
            LoggerManager.Info("ID {0} - Invio del comando custom 91.A.0 {1}.", sr.CODUTE, ok91A0 ? "riuscito" : "fallito");

            //5)Ripristino il valore di 81.A.0 che mi ero salvato nel punto 2
            ok81A0 = write81A0CustomObject(((CPLExtraInfo)sr.InternalInfo).customCplData.valueOf81A0Object, channel, passw);
            LoggerManager.Info("ID {0} - Ripristino del valore del registro custom 81.A.0 {1}.", sr.CODUTE, ok91A0 ? "riuscito" : "fallito");

            //6)Per verifica rileggo la diagnostica istantanea.
            getDataForInvalidFlagLower(channel, passw, sr);
            LoggerManager.Info("ID {0} - Diagnostica corrente: 0x{1:X4}", sr.CODUTE, ((CPLExtraInfo)sr.InternalInfo).customCplData.diagnosticaCorrente);
            LoggerManager.Info("ID {0} - Oggetto 81.A.0: 0x{1:X2}", sr.CODUTE, ((CPLExtraInfo)sr.InternalInfo).customCplData.valueOf81A0Object);

            return true;
        }

        private void getDataForInvalidFlagLower(byte channel, byte[] passw, StrategyResult sr)
        {
            CTRObj[] registerBIDs = new CTRObj[] { CTRObj.DiagCorrente, CTRObj.Custom81A0Object };
            bool bResultFilled = true;
            AskForCategoryRegisterAnyAux(registerBIDs, 0, passw, sr, ref bResultFilled, false);
        }

        public override StrategyResult CreateStrategyResult()
        {
            StrategyResult sr = new StrategyResult(MeterConfiguration.TExtension.CTR);
            sr.InternalInfo = new CPLExtraInfo(sr.InternalInfo);
            return sr;
        }

        private CTRV8Q_ExecuteData prepareF91A0Packet(byte[] passw)
        {
            CTRV8Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.Custom91A0Object);
            reqData.setByFDataElementAtIndex((byte)1, 0);
            return reqData;
        }

        private bool send91A0CustomFunction(byte byChannel, byte[] passw, StrategyResult sr)
        {
            bool retVal = false;
            CTRV8Q_ExecuteData reqData = prepareF91A0Packet(passw);
            StatoComando esito = StatoComando.Ok;
            executeResult = SendWriteExecutePacket(CTRFunction.ExecuteV8, reqData, byChannel, anagrafica.CODUTE, out esito);
            if (esito == StatoComando.Ok)
            {
                retVal = true;
            }
            return retVal;
        }

        private bool write81A0CustomObject(byte value, byte byChannel, byte[] passw)
        {
            bool retVal = false;
            CTRQ_WriteRegisterData reqData = new CTRQ_WriteRegisterData();
            DateTime validityDate = DateTime.Now;
            byte[] bytesValidityDate = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };
            int index = 0;
            ushort id = (ushort)CTRObj.Custom81A0Object;

            reqData.byPASSW = passw;
            reqData.byDV = bytesValidityDate;
            reqData.byWDB = GetNextSessionWriteDataBlock();
            reqData.byPSES = 0;
            reqData.byNrObj = 1;
            reqData.byTypeAttw = 2;

            reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
            reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);
            reqData.setWObjectsElementAtIndex(value, index++);


            StatoComando esito = StatoComando.Ok;
            executeResult = SendWriteExecutePacket(CTRFunction.WriteV8, reqData, byChannel, anagrafica.CODUTE, out esito);
            if (esito == StatoComando.Ok)
            {
                retVal = true;
            }
            return retVal;
        }

        #endregion

        #region Metodo per il ripristino della visibilità di PH e TH dopo un aggiornamento firmware

        //Da chiamare con valore "2".
        private bool write81B0CustomObject(byte value, byte byChannel, byte[] passw)
        {
            bool retVal = false;
            CTRQ_WriteRegisterData reqData = new CTRQ_WriteRegisterData();
            DateTime validityDate = DateTime.Now;
            byte[] bytesValidityDate = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };
            int index = 0;
            ushort id = (ushort)CTRObj.Custom81B0Object;

            reqData.byPASSW = passw;
            reqData.byDV = bytesValidityDate;
            reqData.byWDB = GetNextSessionWriteDataBlock();
            reqData.byPSES = 0;
            reqData.byNrObj = 1;
            reqData.byTypeAttw = 2;

            reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
            reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);
            reqData.setWObjectsElementAtIndex(value, index++);


            StatoComando esito = StatoComando.Ok;
            executeResult = SendWriteExecutePacket(CTRFunction.WriteV8, reqData, byChannel, anagrafica.CODUTE, out esito);
            if (esito == StatoComando.Ok)
            {
                retVal = true;
            }
            return retVal;
        }

        #endregion
    }
}
