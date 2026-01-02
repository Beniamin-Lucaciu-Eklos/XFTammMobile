using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IDeviceToSupplyPointLinkInfoCommandContentV1 : ICommandContent
    {
        DateTime? InstallationDate { get; set; }

        DateTime? RemovalDate { get; set; }
    }
}
