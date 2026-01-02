using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketMaddalenaLoRaStrategy : MBusUni13757Strategy
    {
        public PacketMaddalenaLoRaStrategy(StrategyRegistryEnhanced anagrafica, En13757Protocol protocol = null) // Per la creazione dei preprotetti
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter, protocol)
        {
            _securityHelper = new MaddalenaLoRaSecurityHelper(anagrafica);
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketMaddalenaLoRaDataManager(idtlt, (TimeZoneHelper.Zone)_anagrafica.TMZ, _anagrafica.DST != DSTValue.Disabled, TimeZoneHelper.OFG_STANDARD_H2O);
        }

        protected override int GetByteToSkip(byte firstByteMsg)
        {
            return 0;
        }

        protected override void EstractDataManagerData(PushMessage dataMessage, IStrategyResult sr)
        {
            base.EstractDataManagerData(dataMessage, sr);
            if (sr.CommunicationResult == MeterCommunicationResult.OK_OK)
            {
                //Il calcolo del ClockDisplacement lo faccio dopo perchè l'estrazione del timestamp avviene nella base

                //Segnale
                //Non c'è nella Measurement frame (c'è quello del gateway)
                //Per il Maddalena arriva con un'altro tipo di frame (Status frame) che al momento non estraiamo
                //if (dataMessage.Info169 != null)            
                //    sr.MeterInfo.RadioSignal1 = dataMessage.Info169.RSSI * 2 - 130;    //In dbm come da 5.11 di EN13757-3:2011 (a parte i valori estremi)

                //Clock
                //Ora del meter quando ha spedito la push (presa dall'header) in UTC
                UInt32? Timestamp = (_securityHelper as MaddalenaLoRaSecurityHelper).GetTimestampOfSend();
                if (Timestamp.HasValue)
                {
                    UInt32 GwTime = new EpochLibrary.Epoch(2013, DateTimeKind.Utc).FromDateTime(dataMessage.UtcTimestamp);
                    sr.MeterInfo.ClockDisplacement = (int)(Timestamp - GwTime);
                }
            }
        }

        protected override IEnumerable<OutType>[] GetReadingsFamilies()
        {
            OutType[] Family_1 = new OutType[] {
                OutType.Tot_Vm_g,
                OutType.Tot_Vm
            };
            return new OutType[][] { Family_1 };
        }
    }

    internal class MaddalenaLoRaSecurityHelper : MBusSecurityHelper
    {
        public MaddalenaLoRaSecurityHelper(StrategyRegistryEnhanced anagrafica) // Per la creazione dei preprotetti
            : base(anagrafica) { }


        protected override En13757Protocol.Header ExtractHeader(PushMessage message)
        {
            return En13757Protocol.Header.CreateHeaderFromMaddalenaLoRaShortTpl(message);
        }

        /// <summary>
        /// Estrae la porzione di chiave in base all'indice indicato nell'header MBus
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        protected override byte[] FindKey()
        {
            //Controllo la lunghezza della stringa: se inserite chiavi a 16 byte deve essere 492 caratteri altrimenti il doppio
            int passo;
            if (Anagrafica.Profile.KEY_MANAGEMENT.Length == 480)  //15 chiavi da 16 byte
                passo = 32; //caratteri, non byte
            else if (Anagrafica.Profile.KEY_MANAGEMENT.Length == 960) //15 chiavi da 32 byte (di cui userò solo la prima metà)
                passo = 64;
            else
            {
                //Chiave non valida, proviamo a generare eccezione e vediamo che succede
                throw new Exception($"Wrong stored key length: {Anagrafica.Profile.KEY_MANAGEMENT.Length} instead of 480 or 960 char");
            }

            string KeyToUse = Anagrafica.Profile.KEY_MANAGEMENT.Substring(passo * (MBusHeader.Mode_X.Key_ID - 1), 32);  //La chiave che serve a noi sono solo i primi 16 byte (32 caratteri) anche se la chiave fosse di 32
            return StringByteHelper.StringToByteArray(KeyToUse);
        }

        public UInt32? GetTimestampOfSend()
        {
            //Questo test è praticamente inutile perché il MaddalenaLoRaShortTpl è un Mode8
            if (MBusHeader.Mode_X is En13757Protocol.Mode8 m8)
                return BitConverter.ToUInt32(m8.Timestamp, 0);
            else
                return null;
        }
    }
}
