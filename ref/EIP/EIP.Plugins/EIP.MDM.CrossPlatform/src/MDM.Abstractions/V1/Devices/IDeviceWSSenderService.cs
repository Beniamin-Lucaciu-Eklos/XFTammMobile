using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices
{
    public interface IDeviceWSSenderService
    {
        string GetServerFeatures(string hesPluginId);

        string GetWSAddress(string hesPluginId);

        void SendToWS(QueueCommandV1 queueCommand, string address, string messageToSend, string hesPluginId, List<MdmHesPluginKind> allowedHesPluginKind);
    }
}
