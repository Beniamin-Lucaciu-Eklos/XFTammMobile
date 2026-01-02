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
    public class PacketWatertechBStrategy : MBusUni13757Strategy
    {
        readonly TimeSetConstraint TimeLimitToSkipSetClock;
        public PacketWatertechBStrategy(StrategyRegistryEnhanced anagrafica, WatertechProtocol protocol = null)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter, protocol)
        {
            _securityHelper = new WatertechBSecurityHelper(anagrafica);
            TimeLimitToSkipSetClock = TimeLimitsCache.GetTimeConstraint(anagrafica.DISCO, ConnectionType.RF, ServiceType.Water);
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketWatertechBDataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, _anagrafica.DST != DSTValue.Disabled, TimeZoneHelper.OFG_STANDARD_H2O);
        }

        protected override int GetByteToSkip(byte firstByteMsg)
        {
            if (firstByteMsg == 0x69 || firstByteMsg == 0x7A || firstByteMsg == 0x7B || firstByteMsg == 0x7E || firstByteMsg == 0x1E)
                return base.GetByteToSkip(firstByteMsg);
            return 0;
        }

        protected override int UpdateStrategyRegistryFrameCounter()
        {
            // Come da mail di Michele Bissanti Esempio: se si stima 10 giorni di ritardo tra ultima PUSH ricevuta e invio comando, allora usare UMI ULTIMA PUSH + 3*10, perchè il device invia 3 PUSH al giorno. Il device, 
            int FC = (3 * 4) + (_anagrafica.Parameters.parameters.FCON ?? 1);
            _anagrafica.Parameters.parameters.FCON = FC;
            return FC;
        }

        protected override int? ExtractFC(PushMessage dataMessage)
        {
            //Recupero l'UMI come frame counter
            int n = dataMessage.Payload.Length;
            if (dataMessage.Payload[n - 7] == 0x04 && dataMessage.Payload[n - 6] == 0xFD && dataMessage.Payload[n - 5] == 0x08)
            {
                int result = BitConverter.ToInt32(dataMessage.Payload, n - 4);
                LoggerManager.Debug($"ID {_anagrafica.IDTLT} - UMI from device: {result}");
                return result;
            }
            return null;
        }

        #region Command

        protected override bool BuildPacketsFor_ShiftTime(PreProtected_ShiftTime mcr)
        {
            WatertechProtocol.WatertechSetRelativeTimeStruct wt = new WatertechProtocol.WatertechSetRelativeTimeStruct(_anagrafica, mcr.ShiftDateTime);
            return ((En13757Protocol)_protocol).SendStruct(wt);
        }

        //protected override bool BuildPacketsFor_SetRadioChannel(PreProtected_RadioChannel mcr)
        //{
        //    WatertechProtocol.WatertechSetChannelStruct wt = new WatertechProtocol.WatertechSetChannelStruct(anagrafica, mcr.RadioChannel);
        //    return ((En13757Protocol)baseProtocol).SendStruct(wt);
        //}

        //protected override bool BuildPacketsFor_SetClearStatusFlags(PreProtected_SetClearStatusFlags mcr)
        //{
        //    WatertechProtocol.WatertechSetClearStatusFlagStruct wt = new WatertechProtocol.WatertechSetClearStatusFlagStruct(anagrafica);
        //    return true;
        //}

        //protected override bool BuildPacketsFor_GetAuxiliaryDataRequest(PreProtected_GetAuxiliaryDataRequest mcr)
        //{
        //    WatertechProtocol.WatertechGetAuxData wt = new WatertechProtocol.WatertechGetAuxData(anagrafica);
        //    return ((En13757Protocol)baseProtocol).SendStruct(wt);
        //}

        #endregion

        #region Richieste comandi (Autogenerazione delle richieste in base alle StrategyResult)

        public override List<PreProtected_BaseRequest> GenerateRequests(IEnumerable<IStrategyResult> Risultati, bool DaysLimitationActive, bool FlagCF20SkipActive)
        {
            //Inserire la richiesta set del clock
            List<PreProtected_BaseRequest> Requests = new List<PreProtected_BaseRequest>();
            //Gestione orologio
            if (!DaysLimitationActive || !CalendarHelper.IsNearMonthBegin(DateTime.Today, 3, 5))
                Requests.AddRange(RequestsForShiftTime(Risultati));
            return Requests;
        }

        protected List<PreProtected_BaseRequest> RequestsForShiftTime(IEnumerable<IStrategyResult> Risultati)
        {
            IStrategyResult lastPush = Risultati.Where(t => t.MeterInfo != null && t.MeterInfo.ClockDisplacement.HasValue).OrderByDescending(t => t.CommunicationStartTime).FirstOrDefault();
            if (lastPush == null)
            {
                LoggerManager.Debug($"ID {_anagrafica.IDTLT} - PUSH from meter doesn't contain timestamp");
                return new List<PreProtected_BaseRequest>();
            }

            if ((DateTime.Now - lastPush.CommunicationStartTime).Duration() > TimeSpan.FromDays(15))
            {
                LoggerManager.Info($"ID {_anagrafica.IDTLT} - GW timestamp not correct: {lastPush.CommunicationStartTime}");
                return new List<PreProtected_BaseRequest>();
            }

            double deltaSeconds = lastPush.MeterInfo.ClockDisplacement.Value;
            TimeSpan deltaTime = TimeSpan.FromSeconds(deltaSeconds).Duration();
            LoggerManager.Debug($"ID {_anagrafica.IDTLT} - Clock is out of sync for {deltaTime} sec");
            List<PreProtected_BaseRequest> Result = new List<PreProtected_BaseRequest>();
            if (deltaTime > TimeLimitToSkipSetClock.Upper)
            {
                LoggerManager.Warn($"ID {_anagrafica.IDTLT} - clock set skip: {deltaSeconds} is too high)");
            }
            else if (deltaTime > TimeLimitToSkipSetClock.Lower)
            {
                if (deltaTime > TimeSpan.FromSeconds(300))      //Limite 5 minuti (ma fissato da chi?)
                {
                    LoggerManager.Info($"ID {_anagrafica.IDTLT} - Building command SHIFT TIME: {deltaSeconds}s)");
                    PreProtected_ShiftTime SetClockPacket = new PreProtected_ShiftTime() { TipoComando = TipoComando.Unsolicited, IDTLT = _anagrafica.IDTLT, ShiftDateTime = (short)(lastPush.MeterInfo.ClockDisplacement.Value) };
                    Result.Add(SetClockPacket);
                }
                else
                {
                    LoggerManager.Warn($"ID {_anagrafica.IDTLT} - clock set skip: {deltaSeconds} is below internal threshold of 5'");
                }
            }
            return Result;
        }

        #endregion
    }

    internal class WatertechBSecurityHelper : MBusSecurityHelper
    {
        public WatertechBSecurityHelper(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica) { }

        protected override En13757Protocol.Header ExtractHeader(PushMessage message)
        {
            if (message.Payload[0] != 0x7A)
                return En13757Protocol.Header.CreateHeaderFromWatertechShortTpl(message);
            else
                return base.ExtractHeader(message);
        }

        //Tolgo dal Payload la parte finale in chiaro di 7 byte che contiene l'UMI
        protected override byte[] ExtractEncrypted(PushMessage push)
        {
            //In caso di GW Olivetti le informazioni WMBus non sono presenti mentre nel caso di GW Terranova ci sono
            //Terranova: push.Payload = 5 byte + payload + 7 byte
            //Olivetti:  push.Payload = 0 byte + payload + 7 byte

            if (MBusHeader != null)
                return base.ExtractEncrypted(push);
            else
            {
                byte[] result = new byte[push.Payload.Length - 7];
                Array.Copy(push.Payload, 0, result, 0, result.Length);
                return result;
            }
        }

        protected override byte[] ExtractIV(PushMessage push)
        {
            if (MBusHeader != null)
                return base.ExtractIV(push);
            else
            {
                byte[] Result = new byte[16] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
                Array.Copy(MacAddress.ConvertFromLDNWithUNITS(push.IDTLT), 0, Result, 0, 8);
                return Result;
            }
        }

        protected override byte[] Decrypter(byte[] Data, byte[] Key, byte[] IV)
        {
            if (MBusHeader != null)
                return base.Decrypter(Data, Key, IV);
            else
                return AESCryptoHelper.DecryptAes128Cbc(Data, Key, IV, AESCryptoHelper.CryptoSource.Watertech);
        }

        //Non è possibile effettuare il test standard perché il primo blocco potrebbe essere decodificato male in caso di assenza dell'ACC (GW Olivetti)
        //I byte oltre il primo blocco sono però corretti e possono essere verificati
        protected override bool DecodeCheckPassed(PushMessage push, byte[] data)
        {
            if (MBusHeader != null)
                return base.DecodeCheckPassed(push, data);
            else
                return (data[16] == 0x6D && data[23] == 0x04 && data[24] == 0x13 && data[35] == 0x3B && data[47] == 0x84);
        }
    }
}
