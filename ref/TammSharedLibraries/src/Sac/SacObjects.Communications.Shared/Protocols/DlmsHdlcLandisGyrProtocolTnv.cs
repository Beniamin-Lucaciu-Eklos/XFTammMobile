using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Devices;
using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public class DlmsHdlcLandisGyrProtocolTnv : DlmsHdlcSNProtocolTnv
    {
        public DlmsHdlcLandisGyrProtocolTnv(IBaseDevice device) 
            : base(device) { }

        #region Override per aggiunta delle nounce ai decoder

        public override DlmsDecoderParameters CreateDlmsNoSecDecoderParameters()
        {
            DlmsDecoderParameters Parameters = base.CreateDlmsNoSecDecoderParameters();
            Parameters.dlmsChannelParameters.nuance = Parameters.dlmsChannelParameters.nuance | Tsm.Dlms.DlmsNuance.PreserveAllUserInformation;
            return Parameters;
        }

        public override DlmsDecoderParameters CreateDlmsLLSDecoderParameters(StrategyRegistryEnhanced anagrafica)
        {
            DlmsDecoderParameters Parameters = base.CreateDlmsLLSDecoderParameters(anagrafica);
            Parameters.dlmsChannelParameters.nuance = Parameters.dlmsChannelParameters.nuance | Tsm.Dlms.DlmsNuance.PreserveAllUserInformation;
            return Parameters;
        }

        #endregion Override per aggiunta delle nounce ai decoder
    }
}
