using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;


namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketG2Strategy : AbstractPacketBaseStrategy
    {
        public PacketG2Strategy(StrategyRegistryEnhanced anagrafica, LoraProtocol protocol = null)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter, protocol)
        {
            _securityHelper = new G2LoRaSecurityHelper(anagrafica);
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new Packet_G2_DataManager(_anagrafica.IDTLT, (TimeZoneHelper.Zone)_anagrafica.TMZ, true, TimeSpan.FromHours(_anagrafica.OFGC));
        }

        public Packet_G2_DataManager _PacketDataManager { get { return (Packet_G2_DataManager)_dataManager; } }

        protected override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {

            switch (Grandezza)
            {
                case OutType.Tot_Vm_g:
                    return 0;
                case OutType.Qm_1h:
                    return 1;
                default:
                    return -1;
            }
        }

        #region Richieste comandi (Autogenerazione delle richieste in base alle StrategyResult)

        /// <summary>
        /// Generazione di eventuali richiesta a seguito dei dati ricevuti
        /// </summary>
        /// <param name="Risultati">Dati ricevuti</param>
        /// <returns>Lista di richieste da inoltrare al dispositivo</returns>
        public override List<PreProtected_BaseRequest> GenerateRequests(IEnumerable<IStrategyResult> Risultati, bool DaysLimitationActive, bool FlagCF20SkipActive)
        {
            //Inserire la richiesta set del clock
            List<PreProtected_BaseRequest> Requests = new List<PreProtected_BaseRequest>();
            Requests.AddRange(RequestsForShiftTime(Risultati));
            return Requests;
        }

        protected List<PreProtected_BaseRequest> RequestsForShiftTime(IEnumerable<IStrategyResult> Risultati)
        {
            //Il DST non è gestito (confermato da mail di G2 del 26-03-2021 ing. Trani
            //Però abbiamo deciso di rimettere il clock per cui a tutti gli effetti è come se lo gestisse

            const double TIMELIMIT = 3600;
            TimeSetConstraint ValidatoreSincronia = new TimeSetConstraint(TimeSpan.FromMinutes(2), TimeSpan.FromHours(2));

            List<PreProtected_BaseRequest> Result = new List<PreProtected_BaseRequest>();
            double? deltaSeconds = Dlms_UNITSpm1_Strategy.TimeOffsetToSet(_anagrafica.IDTLT, Risultati, ValidatoreSincronia, TIMELIMIT);
            if (deltaSeconds.HasValue)
            {
                LoggerManager.Debug($"ID {_anagrafica.IDTLT} - Building command request for SHIFT TIME: {deltaSeconds}s ({(int)(deltaSeconds / 60)}'{Math.Abs(deltaSeconds.Value % 60):00}\")");
                Result.Add(new PreProtected_ShiftTime() { TipoComando = TipoComando.Unsolicited, IDTLT = _anagrafica.IDTLT, ShiftDateTime = (short)deltaSeconds });
            }
            return Result;
        }

        protected override bool BuildPacketsFor_ShiftTime(PreProtected_ShiftTime mcr)
        {
            if (IsSetClockEnabled())
            {
                //Es.: 0x 06 D5 08 07   -> 0x0807 => 1800 secondi  (0x0708)
                byte[] delta = BitConverter.GetBytes((mcr as PreProtected_ShiftTime).ShiftDateTime);
                byte[] packet = new byte[] { 0x06, 0xD5, delta[0], delta[1] };
                (_protocol as LoraProtocol).CreatePacket(packet, 50);
                return true;
            }
            else
            {
                LoggerManager.Info($"ID {_anagrafica.IDTLT} - Set clock is not allowed by meter configuration");
                return false;
            }
        }
        /// <summary>
        /// Se NCLK="X" il set del clock è inibito
        /// </summary>
        /// <returns></returns>
        private bool IsSetClockEnabled()
        {
            return (_anagrafica.Registry.NCLK != "X");
        }

        #endregion
    }

    internal class G2LoRaSecurityHelper : SecurityHelper
    {
        public G2LoRaSecurityHelper(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica)
        { }


        protected override byte[] ExtractEncrypted(PushMessage push)
        {
            //La trama è composta da NumeroTrama + Status + Payload cifrato
            //Es. 70 11 a331157df4747d8bbeb7bd2c93c9546e8e2ba68dae9f87ff2b48aadb59d9f71c
            return push.Payload.Skip(2).ToArray();
        }

        protected override byte[] Decrypter(byte[] Data, byte[] Key, byte[] IV)
        {
            try
            {
                return AESCryptoHelper.DecryptAes128Ecb(Data, Key);
                //return AESCryptoHelper.Decrypt_AES(Data, Key, IV, 128, System.Security.Cryptography.CipherMode.ECB, System.Security.Cryptography.PaddingMode.Zeros);
            }
            catch (Exception)
            {
                //Potrebbe non essere cifrata
                if (Data.Length == 30)
                    return Data;
                else
                    throw;
            }
        }

        /// <summary>
        /// Ricostruisce il payload ricevuto inserendo il codice decifrato al posto di quello cifrato (mantenendo quindi le parti già in chiaro che potrebbero comunque essere utili)
        /// </summary>
        /// <param name="dataMessage"></param>
        /// <param name="decryptedPayload"></param>
        protected override void RebuildDataMessage(PushMessage dataMessage, byte[] decryptedPayload)
        {
            //Ricostruisco il payload con l'intestazione e lo stato 
            byte[] NewPayload = new byte[decryptedPayload.Length + 2];
            NewPayload[0] = dataMessage.Payload[0]; //Tipo di frame
            NewPayload[1] = dataMessage.Payload[1]; //Status
            Array.Copy(decryptedPayload, 0, NewPayload, 2, decryptedPayload.Length); //Payload in chiaro
            dataMessage.Payload = NewPayload;
        }
    }
}
