using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class ContazNBIoTRev01DataManager : ContazNBIoTDataManager
    {
        public ContazNBIoTRev01DataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }

        #region estrazione oggetti

        #region estrazione Oggetto 4

        protected override bool ExtractStatus(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
            //Spostandomi avanti di 26 bytes arrivo fino ad NBPckSend
            //NBPckSend è il primo long del pacchetto. 
            //Qui come long intendo un intero di 4 bytes come definito nella documentazione di Contazara
            index += 26;

            //Spostandomi avanti di 16 bytes arrivo fino ad CzTime.
            index += 16;

            bool goodExtraction = ExtractBatteryTimeValues(receivedPacket, sr, ref index);

            //Sono arrivato a SwRst 
            //SwRst è un int (sempre secondo la documentazione di Contazara è un intero su 2 bytes)

            //Spostandomi avanti di 6 bytes arrivo fino ad GsmSq
            //GsmSq è un char ed è interessante perchè contiene il campo GSM
            index += 6;
            goodExtraction &= ExtractGsmSignalQuality(receivedPacket, sr, ref index);

            goodExtraction &= ExtractSignalQualityValues(receivedPacket, sr, ref index);

            try
            {
                //Estrazione Vbat
                int fieldLen = 2;
                short vbat = BitConverter.ToInt16(receivedPacket, index);
                index += fieldLen;

                //Carica della batteria
                //BatteryCharge4 è il dato che poi, nel database viene salvato in BATM: la batteria del modem.
                //Il posto è giusto, questa è la bateria dell'hub e quindi del modem, ma il valore no.
                //Questa è una tensione. Invece deve essere espressa in ore di vita rimanenti.
                //Utilizzo il solito stratagemma: metto -1 per indicare che la batteria è scarica e 999999 per 
                //indicare che la batteria è carica.

                //Nella email di Javier di lunedì 10 febbraio 2020 11:35
                //Si dice che la batteria è espressa in millivolt e che la batteria è scarica quando è al di sotto dei 3,5 volt
                sr.MeterInfo.BatteryDataLogger = (vbat < 3500) ? -1 : 999999;
            }
            catch (Exception)
            {
                LoggerManager.Warn($"Id {sr.IDTLT} Error in extracting battery value");
                return false;
            }

            if (!goodExtraction)
                LoggerManager.Warn($"Id {sr.IDTLT} Error in extracting status");

            return goodExtraction;
        }

        #endregion estrazione Oggetto 4


        #region estrazione Oggetto 1

        protected override void ExtractManualConnectionsNumber(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
            ((CtzExtraInfo)sr.InternalInfo).maxManualConnections = receivedPacket[index++];
        }

        #endregion estrazione Oggetto 1


        #region estrazione Oggetto 8

        protected override bool ExtractConnectionParams(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
            bool extracted = base.ExtractConnectionParams(receivedPacket, sr, ref index);
            if (!extracted)
                return false;

            //Per rilevare gli errori di estrazione potrei mettere un blocco try - catch per ogni dato estratto
            //Ma le possibili eccezioni sono soprattutto quelle relative all'indice o al fatto che l'array è nullo.
            //Se ci sono ecezioni di questo tipo non sono in grado di continuare l'estrazione per il dato successivo 
            //perchè il pacchetto o l'indice non sono come dovebbero essere. 
            //Quindi metto un solo blocco try - catch ed in caso di eccezione dichiaro che l'estrazione è fallita ed 
            //abbandono il pacchetto.

            try
            {
                //Modo RAI
                ((CtzExtraInfo)sr.InternalInfo).RAIMode = receivedPacket[index++];

                //Requested active timer T3324
                int i;
                ((CtzExtraInfo)sr.InternalInfo).RATTimer = new byte[9];
                for (i = 0; i < 9; i++)
                {
                    ((CtzExtraInfo)sr.InternalInfo).RATTimer[i] = receivedPacket[index++];
                }

                //Requested periodic TAU T3412
                ((CtzExtraInfo)sr.InternalInfo).TAUTimer = new byte[9];
                for (i = 0; i < 9; i++)
                {
                    ((CtzExtraInfo)sr.InternalInfo).TAUTimer[i] = receivedPacket[index++];
                }

                //Requested eDRX
                ((CtzExtraInfo)sr.InternalInfo).eDRX = new byte[5];
                for (i = 0; i < 5; i++)
                {
                    ((CtzExtraInfo)sr.InternalInfo).eDRX[i] = receivedPacket[index++];
                }

                //Requested bands
                ((CtzExtraInfo)sr.InternalInfo).bands = new byte[5];
                for (i = 0; i < 5; i++)
                {
                    ((CtzExtraInfo)sr.InternalInfo).bands[i] = receivedPacket[index++];
                }
            }
            catch (Exception)
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Error in extracting connection parameters");
                return false;
            }

            return true;
        }

        #endregion estrazione Oggetto 8


        #endregion estrazione oggetti

        #region estrazione record

        protected override bool ExtractBasicRecord(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo)
        {
            base.ExtractBasicRecord(receivedPacket, ref index, recordInfo);
            if ((recordInfo.RecordType & 0x80) == 0x80)
            {
                //Qui devo estrarre il Jfield. Per adesso mi limito a saltarlo.
                byte jfieldLen = receivedPacket[index++];
                index += jfieldLen;
            }
            return true;
        }


        protected override bool GetRecordLength(byte[] receivedPacket, byte recordType, int startRecordIndex, out int recordLen)
        {
            recordLen = -1;
            int cz20BasicRecordLen = 40;
            int jfieldLenIndex = startRecordIndex + cz20BasicRecordLen;
            int jfieldLen;
            switch (recordType)
            {
                case 0x00: //Lettura basica Protocollo CZ2000
                case 0x01: //Lettura estesa Protocollo CZ2000
                case 0x02: //Lettura completa Protocollo CZ2000
                    if (!base.GetRecordLength(receivedPacket, recordType, startRecordIndex, out recordLen))
                        return false;
                    break;

                case 0x80: //Lettura basica Protocollo CzBus2.0
                case 0x81: //Lettura estesa Protocollo CzBus2.0
                    if (!base.GetRecordLength(receivedPacket, recordType, startRecordIndex, out recordLen))
                        return false;
                    jfieldLen = receivedPacket[jfieldLenIndex];
                    recordLen = recordLen + jfieldLen + 1;
                    break;

                case 0x82:
                    //Lettura completa Protocollo CzBus2.0
                    jfieldLen = receivedPacket[jfieldLenIndex];
                    recordLen = cz20BasicRecordLen + jfieldLen + 1;
                    recordLen += GetPagesLength(receivedPacket, recordLen, startRecordIndex);
                    break;

                case 0x84:
                    //Lettura di tipo 04 Protocollo CzBus2.0
                    jfieldLen = receivedPacket[jfieldLenIndex];
                    recordLen = cz20BasicRecordLen + jfieldLen + 1;
                    recordLen += 20;
                    break;
            }

            //Se ancora non ho trovato la lunghezza del record vedo se è un record orario
            if (recordLen == -1)
            {
                //Record orario: tipo 0xN3 con il byte 7 alzato perchè è un record del protocollo CzBus2.0
                //Quindi N va da 9 a F. Ci sono 3 bytes per esprimere il numero di giorni contenuti nel record
                //quindi un record orario può contenere un massimo di 7 giorni. Proprio il massimo numero di 
                //giorni che un meter riesce a contenere. 
                byte protocolType = (byte)(recordType & 0xF0);
                if (((protocolType >= 0x90) && (protocolType <= 0xF0)) &&  //Condizione sul Nibble alto
                    ((recordType & 0x0F) == 0x03))                         //Condizione sul Nibble basso
                {
                    jfieldLen = receivedPacket[jfieldLenIndex];
                    //int numbOfSamples = ((byte)(recordType & 0x7F) >> 4) * 24;
                    //recordLen = 2 * numbOfSamples + 55 + jfieldLen + 1;
                    if (!base.GetRecordLength(receivedPacket, recordType, startRecordIndex, out recordLen))
                        return false;
                    recordLen = recordLen + jfieldLen + 1;
                }
            }

            //Se ancora non ho trovato la lunghezza del record è un record di tipo sconosciuto
            if (recordLen == -1)
            {
                LoggerManager.Warn($"Unknown record type 0x{recordType:X2}. Can't jump record.");
                return false;
            }
            return true;
        }

        #endregion estrazione record
    }
}
