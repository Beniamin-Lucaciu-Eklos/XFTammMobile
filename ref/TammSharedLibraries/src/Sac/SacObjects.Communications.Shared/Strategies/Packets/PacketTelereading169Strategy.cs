using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketTelereading169Strategy : MBusUni13757Strategy
    {
        public PacketTelereading169Strategy(StrategyRegistryEnhanced anagrafica, Telereading169Protocol protocol = null)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter, protocol)
        { }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketTelereading169DataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, _anagrafica.DST != DSTValue.Disabled, TimeZoneHelper.OFG_STANDARD_H2O);
        }

        #region Comandi (commentati)

        //protected override bool BuildPacketsFor_ShiftTime(PreProtected_ShiftTime mcr)
        //{
        //    return true;
        //}

        //protected override bool BuildPacketsFor_SetRadioChannel(PreProtected_RadioChannel mcr)
        //{
        //    return true;
        //}

        //protected override bool BuildPacketsFor_SetClearStatusFlags(PreProtected_SetClearStatusFlags mcr)
        //{
        //    return true;
        //}

        #endregion
    }

    internal class TelereadingSecurityHelper : MBusSecurityHelper
    {
        public TelereadingSecurityHelper(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica) { }

        protected override En13757Protocol.Header ExtractHeader(PushMessage message)
        {
            if (message.Payload[0] != 0x7A)
                return null;
            else
                return base.ExtractHeader(message);
        }
    }
}
