using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;

namespace TammMobile.Contracts.Devices
{
    public interface IKnownDeviceModels
    {
        ITMDeviceModel GetUndefinedDeviceModel();
        ITMDeviceModel GetKnownDeviceModel(string modelNameDBValue);
        ITMDeviceModel GetKnownDeviceModel(DeviceModelKind modelKind);
        List<ITMDeviceModel> GetKnownDeviceModels(string manufacturer, string type, CommunicationProfile commProfile);
        ITMDeviceModel Find(DeviceModelKind modelKind);
        List<ITMDeviceModel> FilterBy(string manufacturer, string type, CommunicationProfile commProfile);
    }
}
