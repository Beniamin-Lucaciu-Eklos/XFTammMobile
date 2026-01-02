using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspp4SonataDataManagerTnv : DlmsUniTsSonataNbIoTDataManagerTnv
    {
        public DlmsUniTspp4SonataDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
            : base(OFG, RemoteZone)
        {
            ActualLogSources.Clear();
            ActualLogSources.Insert(DlmsObjectId.EventLog2_SONATA, DlmsObjectId.MetrologicalEventCounter, LogSource.metrological);
        }

        protected override ValidityCheck CheckMeasureWithDiagnostic(byte[] status)
        {
            return ValidityCheck.Ok; // Non invalidiamo le letture per i meter H2O Uni-TS.
        }
    }
}
