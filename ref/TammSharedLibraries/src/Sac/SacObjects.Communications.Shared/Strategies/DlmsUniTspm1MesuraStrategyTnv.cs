using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspm1MesuraStrategyTnv : DlmsUniTspm1StrategyTnv
    {
        public DlmsUniTspm1MesuraStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica)
            : base(protocol, anagrafica)
        {
            BaseDataMan = new DlmsUniTspm1MesuraDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
        }

        protected override bool BuildPacketsFor_CF10(PreProtected_CF10 mcr)
        {
            return BuildPreprotectedWithoutCF10SetRequest(mcr);
        }

        protected override byte[] GetSendDestination()
        {   //Leggendo la CF10 del MESURA nel Destination c'ho trovato un indirizzo IP???
            //Proviamo a usarlo nella speranza che il meter accetti la CF10
            return StringByteHelper.StringToByteArray("34302E3131392E3132392E3133373A313031303000");
        }

        /// <summary>
        /// Sniffando la CF10 del Mesura_169 sembra che il messageType debba essere AXDR (00)
        /// </summary>
        /// <param name="messageType"></param>
        /// <returns></returns>
        protected override CF10_11_MessageType ForceRightMessageType(CF10_11_MessageType messageType)
        {
            return CF10_11_MessageType.AXDR;
        }

    }
}
