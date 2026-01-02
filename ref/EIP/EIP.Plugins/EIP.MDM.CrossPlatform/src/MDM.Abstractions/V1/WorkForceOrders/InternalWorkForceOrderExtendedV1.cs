using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    [ExcludeFromCodeCoverage]
    public class InternalWorkForceOrderExtendedV1 : InternalWorkForceOrderV1
    {
        public InternalCommandV1 HesCommand { get; set; }

        public TammMobileActivityOutcomeV1 WorkForceOutcome { get; set; }

        public InternalCommandV1 WorkForceCommand { get; set; }

        public InternalCommandExtraInfoV1 WorkForceCommandExtraInfo { get; set; }

        public IEnumerable<ReadingBaseInfoV1> Readings { get; set; }

        //TODO [CR] utilizzare OVHelper per eseguire toString nel formato Nome:Valore,....Essenziale che il Nome sia l'MdmProperty
        public override string ToString()
        {
            return $"{base.ToString()}";
        }
    }
}