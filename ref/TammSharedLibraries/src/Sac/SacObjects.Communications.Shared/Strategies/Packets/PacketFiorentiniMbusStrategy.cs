using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketFiorentiniMbusStrategy : MBusUni13757Strategy
    {
        public PacketFiorentiniMbusStrategy(StrategyRegistryEnhanced anagrafica) : base(anagrafica, DeviceConfiguration.tExtension.GasMeter)
        {
            _securityHelper = new FiorentiniMBusSecurityHelper(anagrafica);
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketFiorentiniMbusDataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, _anagrafica.DST != DSTValue.Disabled, TimeZoneHelper.OFG_STANDARD_H2O);
        }

        protected override int GetByteToSkip(byte firstByteMsg) => 0;

        protected override byte[] TrimMessage(byte[] message)
        {
            //2101 è 60 byte (tutto)
            //2103 è 61 byte (gli ultimi di message che dovrebbe essere lungo 94 byte)
            return (message.Length > 60) ?
                message.Skip(message.Length - 61).ToArray():    //Prendo gli ultimi 61 byte
                message;                                        //o tutto quanto
        }

        ///// <summary>
        ///// Processes the incoming PushMessage by extracting and setting relevant fields in the strategy result (sr).
        ///// Converts the payload from bytes to string, splits it by ';', and assigns the first part as the CNCID.
        ///// If Info169 is present, sets the radio signal strength in the strategy result.
        ///// Extracts the report template and the packet string from the split parts.
        ///// Converts the packet string to a byte array and validates it using CheckmBusPacket.
        ///// If the packet is invalid, logs an error. Otherwise, updates the payload with the validated packet.
        ///// Returns the updated PushMessage and strategy result.
        ///// </summary>
        ///// <param name="dataMessage">The incoming message containing the payload and optional Info169.</param>
        ///// <param name="sr">The strategy result object to populate with extracted data.</param>
        ///// <returns>A tuple containing the updated PushMessage and strategy result.</returns>
        //protected override (PushMessage, IStrategyResult) SetSrFieldsAndCleanPushMessage(PushMessage dataMessage, IStrategyResult sr)
        //{
        //    //Ritrasformo il payload in stringa
        //    string payload = Encoding.UTF8.GetString(dataMessage.Payload);

        //    //Faccio lo split della riga usando il ';' come separatore
        //    string[] parts = payload.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

        //    sr.CNCID = parts[0]; // CncId
        //    if (dataMessage.Info169 != null)
        //        sr.MeterInfo.RadioSignal1 = unchecked((sbyte)dataMessage.Info169.RSSI);
        //    string reportTemplate = parts[parts.Length - 1]; // reportTemplate
        //    string strPacket = parts[parts.Length - 2];

        //    byte[] MbusPacket = GetMBusPacket(StringByteHelper.StringToByteArray(strPacket), reportTemplate);

        //    if (MbusPacket == null)
        //        LoggerManager.Error($"Invalid mBus packet");

        //    dataMessage.Payload = MbusPacket;
        //    return (dataMessage, sr);
        //}


        // Nel caso di Fiorentini non è necessario convertire il timestamp, in quanto il timestamp è già in ora locale (Remote).
        protected void ConvertTimestamp(PushMessage dataMessage, IStrategyResult sr)
        {
            //Attualmente la dataMessage.UtcTimestamp è in orario remoto
            sr.CommunicationStartTime = dataMessage.UtcTimestamp;

            //Metto nella push message la data in UTC in modo che sia corretta per la decodifica che seguirà
            dataMessage.UtcTimestamp = _dataManager.BaseTime.ConvertRemoteToUTC(dataMessage.UtcTimestamp);
        }
    }

    internal class FiorentiniMBusSecurityHelper : MBusSecurityHelper
    {
        public FiorentiniMBusSecurityHelper(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica)
        { }

        protected override En13757Protocol.Header ExtractHeader(PushMessage message)
        {
            return En13757Protocol.Header.CreateHeaderFromFiorentiniMBusShortEll(message);
        }

        /// <summary>
        /// Calcola la chiave effimera (Ephemeral Key) necessaria per la decodifica dei messaggi cifrati secondo la modalità Mode7 del protocollo EN13757.
        /// Utilizza la Master Key di gestione, il KeyId, il Message Counter, il MeterId e il PaddingNumber per costruire il payload della chiave.
        /// Il payload viene composto concatenando: KeyID || MessageCounter || MeterID || Padding.
        /// Successivamente, viene calcolato il CMAC AES del payload utilizzando la Master Key come chiave.
        /// Se l'header non è di tipo Mode7 o mancano i campi necessari, viene sollevata un'eccezione.
        /// </summary>
        /// <returns>Array di byte rappresentante la chiave effimera calcolata.</returns>
        protected override byte[] FindKey()
        {
            byte[] masterKey = base.FindKey();
            if (MBusHeader?.Mode_X is not En13757Protocol.Mode7 mode)
                throw new InvalidOperationException("Mode7 header is missing or invalid.");

            // Verifica presenza dei campi necessari
            if (mode.MessageCounter == null || mode.MeterId == null || mode.PaddingNumber == null)
                throw new InvalidOperationException("Missing required fields for ephemeral key derivation.");

            // Costruisci il KeyPayload: KeyID || MessageCounter || MeterID || Padding
            List<byte> keyPayload = new List<byte> { mode.Key_ID };
            keyPayload.AddRange(mode.MessageCounter);
            keyPayload.AddRange(mode.MeterId);
            keyPayload.AddRange(mode.PaddingNumber);
            //byte[] msg = new byte[1 + mode.MessageCounter.Length + mode.MeterId.Length + mode.PaddingNumber.Length];
            //msg[0] = mode.Key_ID;
            //Buffer.BlockCopy(mode.MessageCounter, 0, msg, 1, mode.MessageCounter.Length);
            //Buffer.BlockCopy(mode.MeterId, 0, msg, 1 + mode.MessageCounter.Length, mode.MeterId.Length);
            //Buffer.BlockCopy(mode.PaddingNumber, 0, msg, 1 + mode.MessageCounter.Length + mode.MeterId.Length, mode.PaddingNumber.Length);

            AES_CMAC aes = new AES_CMAC(masterKey);
            return aes.CalcolaAesCmac(keyPayload.ToArray());
        }

    }
}
