using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketDigicomTLOGStrategy : AbstractPacketBaseStrategy
    {
        public PacketDigicomTLOGStrategy(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter)
        { }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new Packet_Digicom_TLOG_DataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, _anagrafica.DST != DSTValue.Disabled, TimeSpan.FromHours(_anagrafica.OFGC));
        }

        protected override int GrandezzaPerTraceMeasure(OutType Grandezza) => -1;

        protected override bool PacketValidityCheckPassed(PushMessage push)
        {
            // il primo byte indica la lunghezza del pacchetto (elettrico e pressione) mentre quelle del rumore sono sempre 24
            return push.Payload[0] == push.Payload.Length - 1 || push.Payload.Length == 24;
        }

        protected override void Cleanup(IStrategyResult sr)
        {
            if (sr.Events != null)
            {
                //Rimozione eventi già noti
                uint.TryParse(_anagrafica.CODEVE1, out uint codeve);
                sr.Events.RemoveAll(t => t.ProgressivoEvento <= codeve);
            }
            base.Cleanup(sr);
        }
    }
}
