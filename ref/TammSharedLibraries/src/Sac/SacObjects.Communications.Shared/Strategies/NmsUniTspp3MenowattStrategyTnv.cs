using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies
{
    public class NmsUniTspp3MenowattStrategyTnv : NmsUniTspp3StrategyTnv
    {
        public NmsUniTspp3MenowattStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(120);
            //email di Gianluca Dolicini di mercoledì 29/03/2017 13:08
            /*
             * il sistema lo gestisce a buffer quindi non ci sono problemi, unica accortezza e quella di limitare il numero di entry anche in questo caso. 
             * Con un numero di circa 30 entry non dovremmo avere problemi.
            */
            SINGLE_ENROLLMENT_REQUEST_SIZE = 30;
            base.BaseDataMan = new NmsDlmsUniTsDataManagerTnv(TimeZoneHelper.OFG_STANDARD_GAS, (TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DST != DSTValue.Disabled);
            BaseDataMan.EventsInfoMapper = EventInfoMapper;
        }

        protected override int MAX_Command_Buffer_Size
        {
            get
            {
                //email di Gianluca Dolcini di mercoledì 29/03/2017 12:56
                /*
                 * Per quello che concerne la dimensione massima da elaborare nelle comunicazioni eseguite senza andare in timeout eravamo arrivati anche a più di 15KB.
                 * Credo che per motivi di sicurezza ridurre alla dimensione di 2,5KB sarebbe ottimale. 
                */
                return 2500;
            }
        }
    }
}
