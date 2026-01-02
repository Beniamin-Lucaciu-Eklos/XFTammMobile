using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketMaddalena169Strategy : MBusUni13757Strategy  // Clyde CS
    {
        public PacketMaddalena169Strategy(StrategyRegistryEnhanced anagrafica, Maddalena169Protocol protocol = null) // Per la creazione dei preprotetti
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter, protocol)
        {
            _securityHelper = new Maddalena169SecurityHelper(anagrafica);
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketMaddalena169DataManager(_anagrafica.IDTLT, (TimeZoneHelper.Zone)_anagrafica.TMZ, _anagrafica.DST != DSTValue.Disabled, TimeZoneHelper.OFG_STANDARD_H2O);
        }

        protected override int GetByteToSkip(byte firstByteMsg)
        {
            return 0;     //Non c'è da tagliare nulla
        }

        #region Comandi (commentati)

        //protected override bool BuildPacketsFor_ShiftTime(PreProtected_ShiftTime mcr)
        //{
        //    Maddalena169Protocol.MaddalenaSetRelatineTimeStruct md = new Maddalena169Protocol.MaddalenaSetRelatineTimeStruct(_anagrafica);
        //    return ((En13757Protocol)_protocol).SendStruct(md);
        //}

        //protected override bool BuildPacketsFor_SetRadioChannel(PreProtected_RadioChannel mcr)
        //{
        //    Maddalena169Protocol.MaddalenaSetChannelStruct md = new Maddalena169Protocol.MaddalenaSetChannelStruct(_anagrafica);
        //    return ((En13757Protocol)_protocol).SendStruct(md);
        //}

        //protected override bool BuildPacketsFor_SetClearStatusFlags(PreProtected_SetClearStatusFlags mcr)
        //{
        //    return true;
        //}

        #endregion

    }

    internal class Maddalena169SecurityHelper : MBusSecurityHelper
    {
        public Maddalena169SecurityHelper(StrategyRegistryEnhanced anagrafica) // Per la creazione dei preprotetti
            : base(anagrafica) { }

        protected override En13757Protocol.Header ExtractHeader(PushMessage message)
        {
            return En13757Protocol.Header.CreateHeaderFromMaddalena169ShortTpl(message);
        }

        protected const int STORED_KEY_LENGHT = 256 * 2;
        protected const int MBUS_KEY_LENGHT = 16 * 2;


        /// <summary>
        /// Estrae la porzione di chiave in base all'indice indicato nell'header MBus
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        protected override byte[] FindKey()
        {
            string Key = Anagrafica.Profile.KEY_MANAGEMENT;
            if (Key.Length != STORED_KEY_LENGHT && Key.Length != MBUS_KEY_LENGHT)
                throw new Exception($"Wrong stored key length: {Anagrafica.Profile.KEY_MANAGEMENT.Length} instead of 32 or 512 char");

            string SelectedKey = Anagrafica.Profile.KEY_MANAGEMENT.Substring(MBUS_KEY_LENGHT * MBusHeader.Mode_X.Key_ID, MBUS_KEY_LENGHT);
            return StringByteHelper.StringToByteArray(SelectedKey);
        }
    }
}
