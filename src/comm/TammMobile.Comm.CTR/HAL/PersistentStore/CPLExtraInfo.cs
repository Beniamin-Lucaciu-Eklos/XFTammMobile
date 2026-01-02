using TammMobile.Comm.Ctr.Types;

namespace TammMobile.Comm.Ctr.HAL.PersistentStore
{
    public class CPLExtraInfo : ExtraInfo
    {
        public CustomCplData customCplData;

        public CPLExtraInfo(ExtraInfo ei)
        {
            this.clockValue = ei.clockValue;
            this.gestioneAutomaticaOraLegale = ei.gestioneAutomaticaOraLegale;
            this.internalSoftware = ei.internalSoftware;
            this.InfoSostituzioneBatteria = ei.InfoSostituzioneBatteria;
            this.wEventiDaCancellare = ei.wEventiDaCancellare;
            this.wLastConsecutiveEventId = ei.wLastConsecutiveEventId;
            this.rtData = ei.rtData;
            this.FASTresult = ei.FASTresult;
            this.customCplData = new CustomCplData();
        }
    }

    public class CustomCplData
    {
        public ushort diagnosticaCorrente;
        public byte valueOf81A0Object;
    }
}
