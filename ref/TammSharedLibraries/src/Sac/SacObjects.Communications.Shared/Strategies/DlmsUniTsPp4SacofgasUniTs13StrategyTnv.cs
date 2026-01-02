using SACObjects.Abstractions.SharedHelpers;
using PersistentStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    /// <summary>
    /// Strategy class for handling DLMS UNI-TS PP4 SACOFGAS UNITS-13 specific operations.
    /// </summary>
    public class DlmsUniTsPp4SacofgasUniTs13StrategyTnv : DlmsUniTs13StrategyTnv
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DlmsUniTsPp4SacofgasUniTs13StrategyTnv"/> class.
        /// </summary>
        /// <param name="protocol">The DLMS protocol instance.</param>
        /// <param name="anagrafica">The strategy registry enhanced instance.</param>
        /// <param name="commands">The commands container instance.</param>
        public DlmsUniTsPp4SacofgasUniTs13StrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
           : base(protocol, anagrafica, commands)
        {
            protocol.InvokeIdCheck = true;
            BaseDataMan = new DlmsUniTs13Pp4SacofgasDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            BaseDataMan.EventsInfoMapper = EventInfoMapper;

            // La richiesta con liste non è supportata da questo dispositivo
            IsGetWithListSupported = false;

            // Il SACOFGAS_NBIOT_UNITS13 usa la modalità connection-less. La norma UNITS-13 specifica che si deve usare il metodo shift già specificato
            // nella classe base

            // [Update del 03/03/25]: La riunione con Marco Capitani ha dimostrato che non è necessario limitare il numero di giorni per la richiesta di giorni
            // per adesso lasciamo il codice commenatto ma probabilmente sarà possibile eliminarlo.
            ////////////Come da contatto con Marco Capitani in data 27/02/2025. Il dispositivo riesce a comporre pacchetti con al 
            ////////////massimo 10 giorni al suo interno. Quindi abbassiamo il limite da 13 a 10
            //////////base.MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 10;
            //////////CreateDlmsBlockRequestHelper(BaseDataMan as DlmsDataManagerTnv);

            // Se si chiedono più di 7 eventi, il dispositivo o risponde con OtherReason, oppure inizia a mandare pacchetti frammentati che
            // (ovviamente) non si riescono ad interpretare
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 7;
            MAX_NUMBER_OF_EVENTS_REQ_PER_SESSION = 5; // Il dispositivo è soggetto a Timeout
        }

        public override void CheckNbiotSetup(StrategyCommand Sc, ref StatoComando tmpEsito, ref string ErrorMsg)
        {
            //Il Sacofgas ha l'obis UNITS-12 con struttura da 8. (Testato con meter reale da Lorenzo)
            CheckNbiotSetup(DlmsObjectId.NBIoT_Setup, 8, Sc, ref tmpEsito, ref ErrorMsg);
        }

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get { return new UniTsSacofgasNbIoTCommandsFromMdmTnv(this, false, false, UNITSType.UDP_NBIOT); }
        }

        public class UniTsSacofgasNbIoTCommandsFromMdmTnv : UniTs13CommandsFromMdmTnv
        {
            public UniTsSacofgasNbIoTCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy, bool Use_UNITS_Strategy, bool useCF41, UNITSType type) : base(strategy, Use_UNITS_Strategy, useCF41, type)
            {
            }

            protected override List<DlmsRequestData> CommandSetNBIOTSETUP(string Plmn, string Earfcn, string T_3412, string T_3324, string energy_strategy)
            {
                //Il Sacofgas ha l'obis UNITS-12 con struttura da 8. (Testato con meter reale da Lorenzo)
                return CommandSetNBIOTSETUP(DlmsObjectId.NBIoT_Setup, Plmn, Earfcn, T_3412, T_3324, energy_strategy, 8);
            }

        }

    }
}
