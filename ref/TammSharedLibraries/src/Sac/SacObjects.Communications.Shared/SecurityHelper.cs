using SACObjects.Abstractions;
using SharedDataStore;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public abstract class SecurityHelper
    {
        protected StrategyRegistryEnhanced Anagrafica;  //Simone§ Potrebbe essere sostituita dal suo IDTLT per i LOG e dal Profile per le chiavi?

        public SecurityHelper(StrategyRegistryEnhanced anagrafica)
        {
            Anagrafica = anagrafica;
        }

        public virtual MeterCommunicationResult DecryptPayload(PushMessage dataMessage)
        {
            try
            {
                byte[] Key = FindKey();
                if (Key == null)
                    LoggerManager.Debug($"Id {Anagrafica.IDTLT} - Key not found");
                byte[] IV = ExtractIV(dataMessage);
                if (IV != null)
                    LoggerManager.Debug($"Id {Anagrafica.IDTLT} - IV for decode {StringByteHelper.ByteArrayToString(IV)}");
                byte[] Encrypted = ExtractEncrypted(dataMessage);
                LoggerManager.Debug($"Id {Anagrafica.IDTLT} - Encrypted Data Extract for decode {StringByteHelper.ByteArrayToString(Encrypted)}");
                byte[] decryptedPayload = SecureDecrypt(Encrypted, Key, IV);
                if (decryptedPayload is null)
                    return MeterCommunicationResult.KO_SecurityError;
                if (!decryptedPayload.SequenceEqual(Encrypted))
                    LoggerManager.Info($"Id {Anagrafica.IDTLT} - Decrypted payload {StringByteHelper.ByteArrayToString(decryptedPayload)}");

                if (!DecodeCheckPassed(dataMessage, decryptedPayload))
                {
                    LoggerManager.Warn($"Id {Anagrafica.IDTLT} - Validity check failed after decode");
                    return MeterCommunicationResult.NOK_MalformedPacket;
                }
                RebuildDataMessage(dataMessage, decryptedPayload);
            }

            catch (Exception ex)
            {
                LoggerManager.Error($"ID {Anagrafica.IDTLT} - Error decoding push: {ex.Message}", ex);
                return MeterCommunicationResult.KO_InternalError;
            }
            return MeterCommunicationResult.OK_OK;
        }

        /// <summary>
        /// Scelta della chiave da utilizzare 
        /// </summary>
        /// <returns></returns>
        protected virtual byte[] FindKey()
        {
            // Questo controllo sarebbe utile ma siamo sicuri che le chiavi sono sempre di un numero fisso di byte
            //if (!IsSecurityMaterialAvailable)
            //  throw new Exception();
            return StringByteHelper.StringToByteArray(Anagrafica.Profile.KEY_MANAGEMENT);
        }
        /// <summary>
        /// Estrazione dell' IV
        /// </summary>
        /// <param name="push"></param>
        /// <returns></returns>
        protected virtual byte[] ExtractIV(PushMessage push)
        {
            return new byte[16];
        }

        /// <summary>
        /// Estrazione del messaggio cifrato dai dati ricevuti
        /// </summary>
        /// <param name="push">Push ricevuta</param>
        /// <returns>Messaggio cifrato</returns>
        protected virtual byte[] ExtractEncrypted(PushMessage push)
        {
            return push.Payload;
        }

        private byte[] SecureDecrypt(byte[] data, byte[] key, byte[] iv)
        {
            try
            {
                return Decrypter(data, key, iv);
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"ID {Anagrafica.IDTLT} - Error decoding push: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Decodifica della PDU cifrata
        /// </summary>
        /// <param name="Data">Messaggio cifrato</param>
        /// <param name="Key">Chiave</param>
        /// <param name="IV">Vettore di inizializzazione</param>
        /// <returns>Messaggio in chiaro</returns>
        protected abstract byte[] Decrypter(byte[] data, byte[] key, byte[] iv);

        /// <summary>
        /// Verifica la validità del messaggio decifrato
        /// </summary>
        /// <param name="push">Push originale che potrebbe contenere info utili alla validazione</param>
        /// <param name="data">Messaggio decifrato</param>
        /// <returns>True se valido</returns>
        protected virtual bool DecodeCheckPassed(PushMessage push, byte[] data)
        {
            return true;
        }

        /// <summary>
        /// Ricostruisce il payload ricevuto inserendo il codice decifrato al posto di quello cifrato (mantenendo quindi le parti già in chiaro che potrebbero comunque essere utili)
        /// </summary>
        /// <param name="dataMessage"></param>
        /// <param name="decryptedPayload"></param>
        protected virtual void RebuildDataMessage(PushMessage dataMessage, byte[] decryptedPayload)
        {
            dataMessage.Payload = decryptedPayload;
        }
    }
}
