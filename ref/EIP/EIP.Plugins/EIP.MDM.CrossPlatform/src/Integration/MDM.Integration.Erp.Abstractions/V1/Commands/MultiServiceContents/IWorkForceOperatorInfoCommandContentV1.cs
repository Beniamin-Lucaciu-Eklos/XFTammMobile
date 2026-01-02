using System.Collections.Generic;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IWorkForceOperatorInfoCommandContentV1 : ICommandContent
    {
        string Description { get; set; }

        string Email { get; set; }

        List<string> OperationalUnitExternalId { get; set; }
    }
}
