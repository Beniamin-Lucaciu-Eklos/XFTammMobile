using SACObjects.Communications.Protocols;
using SharedDataStore;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4TexnoparkStrategyTnv : DlmsUniTspp4SamgasStrategyTnv
    {

        private static readonly List<string> SupportedVersions = new List<string> { "0215/0571", "0215/0572", "0217/0575", "2.15/5.71", "2.15/5.72", "2.15/5.75" };

        public DlmsUniTspp4TexnoparkStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            HourlyLoadProfiles.IsImplemented = true;
            //IsGetWithListSupported = true; TODO Utilizzabile con tutte le versioni?

            BaseDataMan.EventsInfoMapper = EventInfoMapper;
            //Gestione dell'ICCID
            ObisICCID = DlmsObjectId.IntegratedCircuitCardIDTexnopark;
            EnableICCID = SupportedVersions.Contains(anagrafica.VF);
        }

        public override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.Tot_Vb_g:
                    return 0;
                case OutType.Tot_Vme_g:
                    return 1;
                case OutType.Qb_h: //Per i CTR Qb_h è l'unica grandezza garantita e quindi deve essere su TM1. 
                    return 2;      //Invece per i Texnopark, siccome hanno anche la Tot_Vb_g è stata scelta un'altra numerazione        
                default:
                    return -1;
            }
        }


        protected override bool SnapshotReadRequired(IStrategyResult sr)
        {
            //Nel caso specifico del Texnopark, essendo GPRS, non mi aspetto che sia stato letto un periodo di fatturazione durante gli
            // step precedenti della strategia. Se fosse un NB-IoT o un UNITS-12 invece potremmo aver ricevuto una CF49 o CF20 e 
            //quindi andrebbe complicato l'algoritmo per evitare di rileggere dati che già abbiamo ricevuto
            uint last_read = codeves.GetLastKnown(LogSource.communication);

            LoggerManager.Debug($"ID {sr.IDTLT} - Snapshots: last read is #{last_read}, available is #{sr.InternalInfo.wSnapshot ?? 0}");

            return (sr.InternalInfo?.wSnapshot > last_read);
        }


        protected override bool LoadSnapshot(IStrategyResult sr)
        {
            //Se sono qua sr.InternalInfo.wSnapshot non è null

            uint last_read = codeves.GetLastKnown(LogSource.communication);
            if (sr.InternalInfo.wSnapshot == (last_read + 1))
            {
                //Se manca solo l'ultimo snapshot lo chiedo con la CF20 
                return base.LoadSnapshot(sr);
            }
            else
            {   //Ne mancano più di uno, richiedo il buffer dello Snapshot Period Data (7-0:98.11.0.255 attr.2)
                //Faccio accesso selettivo con lo Snapshot/Billing Period Counter come indice               
                return ReadSnapshotPeriodDataBuffer(sr, DlmsObjectId.Dbase_Billing, DlmsObjectId.SnapshotPeriodCounter, last_read);
            }
        }
    }
}
