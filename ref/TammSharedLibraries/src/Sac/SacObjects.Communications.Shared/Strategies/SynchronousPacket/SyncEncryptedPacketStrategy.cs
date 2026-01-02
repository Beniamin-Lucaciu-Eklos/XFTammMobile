using SACObjects.Abstractions;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies.SynchronousPacket
{
    public abstract class SyncEncryptedPacketStrategy : SynchronousAbstractPacketBaseStrategy
    {
        protected SyncEncryptedPacketStrategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
        : base(protocol, anagrafica, commands)
        {
        }

        protected override MeterCommunicationResult DecryptPayload(PushMessage dataMessage)
        {
            try
            {
                byte[] Key = FindKey();
                if (Key == null)
                    LoggerManager.Debug($"Id {Id} - Key not found");
                byte[] IV = ExtractIV(dataMessage);
                if (IV != null)
                    LoggerManager.Debug($"Id {Id} - IV for decode {StringByteHelper.ByteArrayToString(IV)}");
                byte[] Encrypted = ExtractEncrypted(dataMessage);
                LoggerManager.Debug($"Id {Id} - Encrypted Data Extract for decode {StringByteHelper.ByteArrayToString(Encrypted)}");
                byte[] decryptedPayload = Decrypter(Encrypted, Key, IV);

                if (!decryptedPayload.SequenceEqual(Encrypted))
                    LoggerManager.Info($"Id {Id} - Decrypted payload {StringByteHelper.ByteArrayToString(decryptedPayload)}");

                if (!MessageValidityCheckPassed(dataMessage, decryptedPayload))
                {
                    LoggerManager.Warn($"Id {Id} - Validity check failed after decode");
                    return MeterCommunicationResult.NOK_MalformedPacket;
                }
                RebuildDataMessage(dataMessage, decryptedPayload);
            }

            catch (Exception ex)
            {
                LoggerManager.Error($"ID {Id} - Error decoding push: {ex.Message}", ex);
                return MeterCommunicationResult.KO_InternalError;
            }
            return MeterCommunicationResult.OK_OK;
        }

        /// <summary>
        /// Ripulisce eventuali parti del Payload decifrato che sono utili solo per la verifica della corretta decifratura
        /// </summary>
        /// <param name="dataMessage"></param>
        /// <param name="decryptedPayload"></param>
        protected virtual void RebuildDataMessage(PushMessage dataMessage, byte[] decryptedPayload)
        {
            dataMessage.Payload = decryptedPayload;
        }

        /// <summary>
        /// Scelta della chiave da utilizzare 
        /// </summary>
        /// <returns></returns>
        private byte[] FindKey()
        {
            return StringByteHelper.StringToByteArray(anagrafica.Profile.KEY_MANAGEMENT);
        }

        /// <summary>
        /// Estrazione dell' IV
        /// </summary>
        /// <param name="push"></param>
        /// <returns></returns>
        protected abstract byte[] ExtractIV(PushMessage push);

        /// <summary>
        /// Estrazione del messaggio cifrato dai dati ricevuti
        /// </summary>
        /// <param name="push">Push ricevuta</param>
        /// <returns>Messaggio cifrato</returns>
        protected abstract byte[] ExtractEncrypted(PushMessage push);

        /// <summary>
        /// Decodifica della PDU cifrata
        /// </summary>
        /// <param name="Data">Messaggio cifrato</param>
        /// <param name="Key">Chiave</param>
        /// <param name="IV">Vettore di inizializzazione</param>
        /// <returns>Messaggio in chiaro</returns>
        protected abstract byte[] Decrypter(byte[] Data, byte[] Key, byte[] IV);

        /// <summary>
        /// Verifica che il messaggio decifrato contenga dati validi
        /// </summary>
        /// <param name="data">Messaggio decifrato</param>
        /// <returns>True se valido</returns>
        protected abstract bool MessageValidityCheckPassed(PushMessage push, byte[] data);
    }
}

