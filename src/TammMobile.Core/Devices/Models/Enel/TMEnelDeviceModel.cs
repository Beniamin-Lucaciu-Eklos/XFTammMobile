using System;
using System.Collections.Generic;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Core.Devices
{
    public abstract class TMEnelDeviceModel : DeviceModel
    {
        protected TMEnelDeviceModel(DeviceModelKind modelKind, MdmServiceKind service, string swFeature = null)
            : base(service,
                  TMManufacturer.Smpr,
                  modelKind,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.EnelSmpr,
                  ProtocolVersion.UNDEFINED,
                  MdmSecurityKeyKind.Installer.EnvelopInArray(),
                  CommunicationProfile.Undefined,
                  new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENEL },
                  new UIModelParamInfo[] { new UIModelParamInfo(UIModelParam.ENEL) },
                  Array.Empty<SequenceModelParam>(),
                  new List<DeviceActivityCode>
                  {
                    DeviceActivityCode.Installation,
                    DeviceActivityCode.Removal,
                    DeviceActivityCode.SupplyActivation,
                    DeviceActivityCode.SupplyActivationPostArrearage,
                    DeviceActivityCode.SupplyReductionForArrearage,
                    DeviceActivityCode.SupplyDisconnection,
                    DeviceActivityCode.SupplyDisconnectionForArrearage,
                    DeviceActivityCode.Reprogramming,
                    DeviceActivityCode.TariffReprogramming,
                    DeviceActivityCode.DisplayReprogramming,
                    DeviceActivityCode.LanguageReprogramming,
                    DeviceActivityCode.ContractDataVariations,
                    DeviceActivityCode.Shifting,
                    DeviceActivityCode.DiagnosticsReset,
                    DeviceActivityCode.AccountTransfer,
                    DeviceActivityCode.DataReadings
                  },
                  swFeature,
                  Array.Empty<Calibro>())
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForSmprIntegration);
            Manufacturer = EnelHelper.EnelManufacturer;
        }
    }
}
