using SACObjects.Communications.DataManagers.DLMS;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4SiconiaVmNbIoTStrategyTnv : DlmsUniTspp4SiconiaNbIoTStrategyTnv
    {
        public DlmsUniTspp4SiconiaVmNbIoTStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
        : base(protocol, anagrafica, commands)
        {
            //Il Version Helper serve solo per evitare che entri in funzione il VersonHelper creato nella classe padre
            //in pratica non serve e potrebbe essere semplicemnte annullato
            DeviceFirmwareVersion = new SiconiaVmNbiotFirmwareVersion(anagrafica.VF);
            BaseDataMan = new DlmsUniTspp4SiconiaVmNbIoTDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ, ModulesCache.IsAuthorized(anagrafica.DISCO,ModulesCache.MODULOPGVSAGEMCOM));
            HourlyLoadProfiles.IsImplemented = false;
        }

        protected override bool DBaseReadRequired { get { return true; } }

        protected override void TraceMeasuresUpdate()
        {
            TraceMeasuresUpdate(OutType.Tot_Vm_g);
            TraceMeasuresUpdate(OutType.Tot_Vme_g);
            if (HourlyLoadProfiles.IsAuthorized)
                TraceMeasuresUpdateSubDay(OutType.Qm_1h, TimeSpan.FromHours(1));
        }

        public override List<DlmsDataParameter> SetDisconnectControl(string Operation, bool ClosingWithSnapshot, DateTime ActivationDate, string Password, UInt16 OpenValidityTime)
        {
            //La classe padre imposta una chiusura nel (leggero) futuro se la data di esecuzione è nel passato.
            //Purtroppo questo Siconia non gestisce bene le azioni nel futuro quindi dobbiamo evitare il metodo del 'padre'
            //Il controllo per bloccare richieste di esecuzione nel futuro è stato inserito in fase di accettazione dei comandi
            return SetDisconnectControlStandard(Operation, ClosingWithSnapshot, ActivationDate, Password, OpenValidityTime);
        }


        #region Comandi

        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new UniTspp4SiconiaVmNbIoTCommandsFromMdmTnv(this);
            }
        }

        public class UniTspp4SiconiaVmNbIoTCommandsFromMdmTnv : UniTsSiconiaNbIoTCommandsFromMdmTnv
        {
            public UniTspp4SiconiaVmNbIoTCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy)
            { }

            protected override DataParametersBuilder composePushSchedulerList(DlmsDateTime[] SchedulerExecutionTime)
            {
                // Il siconia ntc vuola una strutura di quantro execution time con octet string 000000 nel caso di non valorizzazione
                DataParametersBuilder parametersList = new DataParametersBuilder();
                parametersList.OpenArray();
                foreach (DlmsDateTime ExecutionTime in SchedulerExecutionTime)
                {
                    parametersList.OpenStructure();
                    parametersList.AddOctetString(ExecutionTime?.AsValueForTimeType ?? new byte[4]);
                    parametersList.AddOctetString(ExecutionTime?.AsValueForDateType ?? new byte[5]);
                    parametersList.CloseStructure();
                }
                parametersList.CloseArray();
                return parametersList;
            }

            protected override void UpdateDays(DlmsDateTime dt)
            {
                if (dt.day == 0xFF && dt.dayofweek == 0xFF)
                {
                    dt.day = 1;
                    dt.dayofweek = 0xD8;
                }
            }

        }

        #endregion Comandi

    }
}
