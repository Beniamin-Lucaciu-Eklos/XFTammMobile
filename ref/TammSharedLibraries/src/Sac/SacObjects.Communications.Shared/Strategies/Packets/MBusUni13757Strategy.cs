using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies.Packets
{
    public abstract class MBusUni13757Strategy : AbstractPacketBaseStrategy
    {
        public MBusUni13757Strategy(StrategyRegistryEnhanced anagrafica, DeviceConfiguration.tExtension DeviceType, BaseProtocol protocol = null)
            : base(anagrafica, DeviceType, protocol)
        { }

        protected override void EstractDataManagerData(PushMessage dataMessage, IStrategyResult sr)
        {
            MBusSecurityHelper mbh = (_securityHelper as MBusSecurityHelper);
            sr.DiagnosticInformation.AddRange(((MBusDataManager)_dataManager).GetDiagnosticFromStatus(mbh.GetStatus()));
            switch (mbh.GetFrameType())
            {
                case En13757Helper.FrameType.Long_Device_Response:
                    throw new Exception("Not implemented yet");
                case En13757Helper.FrameType.Short_Device_Response:
                    throw new Exception("Not implemented yet");
                case En13757Helper.FrameType.Short_Compact_Frame:
                case En13757Helper.FrameType.Compact_Frame_No_Header:
                    ((MBusDataManager)_dataManager).EstraiCompactDati(dataMessage, sr);
                    break;
                case En13757Helper.FrameType.Short_Full_Frame:
                case En13757Helper.FrameType.Short_Extended_Link_Frame:
                    _dataManager.EstraiDati(dataMessage, sr);
                    break;
                default:
                    throw new Exception("Not implemented yet");
            }
        }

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

        #region Utilità private

        protected override int GetByteToSkip(byte firstByteMsg)
        {
            switch (firstByteMsg)
            {
                case 0x00:
                    return 1;
                default:
                    return 10;
            }
        }

        protected override IEnumerable<OutType>[] GetReadingsFamilies()
        {
            OutType[] Family_1 = new OutType[] {
                OutType.Tot_Vm_g,
                OutType.Tot_Vme_g,
                OutType.Tot_Vm_pf,
                OutType.Tot_Vmr_g,
                OutType.Qm_max_g,           //Modificato 26/01/22 con le nuove grandezze per il servizio idrico
                OutType.Qm_min_g,           //Modificato 26/01/22 con le nuove grandezze per il servizio idrico
                OutType.Vm_night_g
            };
            return new OutType[][] { Family_1 };
        }

        #endregion

    }

    internal class MBusSecurityHelper : SecurityHelper
    {
        protected En13757Protocol.Header MBusHeader;

        public MBusSecurityHelper(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica)
        { }

        public override MeterCommunicationResult DecryptPayload(PushMessage dataMessage)
        {
            MBusHeader = ParseHeader(dataMessage);
            return base.DecryptPayload(dataMessage);
        }

        public byte GetStatus()
        {
            return MBusHeader.STATUS;
        }

        public En13757Helper.FrameType GetFrameType()
        {
            return MBusHeader.CI;
        }

        protected override byte[] ExtractIV(PushMessage push)
        {
            return MBusHeader.Mode_X.DefaultIV;
        }
        protected override byte[] ExtractEncrypted(PushMessage push)
        {
            return MBusHeader.Mode_X.Encrypted_Data;
        }

        protected override byte[] Decrypter(byte[] data, byte[] key, byte[] iv)
        {
            MBusHeader.Mode_X.Key = key;
            MBusHeader.Mode_X.IV = iv;
            if (!MBusHeader.Mode_X.Decrypter())
                return new byte[0];
            return MBusHeader.Mode_X.Decrypted_Data;
        }
        protected override bool DecodeCheckPassed(PushMessage push, byte[] data)
        {
            return MBusHeader.Mode_X.Authentication();
        }

        //--------------------------------------------------------------------

        protected En13757Protocol.Header ParseHeader(PushMessage dataMessage)
        {
            try
            {
                return ExtractHeader(dataMessage);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {Anagrafica.IDTLT} - Exception decoding timestamp: {ex.Message}");
            }
            return null;
        }
        /// <summary>
        /// Sceglie il tipo di header in base al primo byte (CI-field) e ne fa il parsing
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        protected virtual En13757Protocol.Header ExtractHeader(PushMessage message)
        {
            switch (message.Payload[0])
            {
                case 0x69:
                case 0x78:
                case 0x79:
                    return En13757Protocol.Header.CreateHeaderFromNoTpl(message);
                case 0x7A:
                case 0x7B:
                    return En13757Protocol.Header.CreateHeaderFromShortTpl(message);
                case 0x7E:
                    return En13757Protocol.Header.CreateHeaderFromLongTpl(message);
                default:
                    throw new ArgumentException($"CI field 0x{message.Payload[0]:X2} not implemented yet");
            }
        }

        public En13757Protocol.Header ExtractHeaderForTest(PushMessage message)
        {
            return ExtractHeader(message);
        }


    }
}
