using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUnitsPP4FiorentiniHmeGprsStrategy : Dlms_UNITSpp4_Samgas_Strategy  // Clyde CS
    {
        public DlmsUnitsPP4FiorentiniHmeGprsStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            //Siccome non sono domestici hanno le curve abilitate di default
            HourlyLoadProfiles.IsImplemented = true;
            HourlyLoadProfiles.IsModuleActive= true;
            HourlyLoadProfiles.ActivationDate = DateTime.MinValue;
            ForceAskStatusValve = true;
        }

        protected override void PreSetFirmwareUpdateParameters()
        {
           CreateStandardParameters();          
        }

        public override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            //Come Texnopark
            switch (Grandezza)
            {
                case OutType.Tot_Vb_g:
                    return 0;
                case OutType.Tot_Vme_g:
                    return 1;
                case OutType.Qb_h: 
                    return 2;     
                default:
                    return -1;
            }
        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new UniTsFiorentiniHmeCommandsFromMdm(this);
            }
        }

        /// <summary>
        /// Metodo per la selezione degli OBIS da leggere con la periodiche veloci (ogni PUPD giorni)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.AddRange(BatteriesResidualInfoGroup);
            EntitiesToRead.Add((DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6));
        }

        protected override Dlms_UNITSpxx_DataManager.DlmsScript Setup_DLMS_script(string obisCode, UInt16 Selector)
        {
            return new Dlms_UNITSpxx_DataManager.DlmsScript(obisCode, Selector);
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class UniTsFiorentiniHmeCommandsFromMdm : UniTs_SAMGAS_CommandsFromMDM  // Clyde CS
    {
        public UniTsFiorentiniHmeCommandsFromMdm(DlmsBaseStrategy strategy) : base(strategy) { }

        protected override void BuildParameterForPdrSet(DataParametersBuilder dpb, string sPDRcode)
        {
            dpb.AddVisibleString(sPDRcode);
        }
    }
}
