using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IRemoveDeviceToSupplyPointLinkFromHesCommandContentV1 : ICommandContent
    {
        DateTime? RemovalDate { get; set; }
    }
}
