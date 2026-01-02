using System;
using TammMobile.Comm.IEC21.Attributes;
using TammMobile.Comm.IEC21.Attributes.Elster.General;
using TammMobile.Comm.IEC21.Attributes.Emh;
using TammMobile.Comm.IEC21.Attributes.Iskra;
using TammMobile.Comm.IEC21.Attributes.LandisGyrIec;
using TammMobile.Comm.IEC21.Attributes.Metersit.General;
using TammMobile.Comm.IEC21.Attributes.Siemens.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;

namespace TammMobile.Comm.IEC21
{
    public class IEC21IdentityData : DeviceIdentityData, IIEC21IdentityData
    {
        public IEC21IdentityData(ITMDevice device)
            : base(device)
        {
            Initialize();
        }

        private void Initialize()
        {
            DeviceOperationMap operationMap = IEC21OperationMapResolver.DoIt(Model.Kind);

            SerialNumber = Model.Kind switch
            {
                DeviceModelKind.IskraMT831
                or DeviceModelKind.IskraMT851
                or DeviceModelKind.IskraMT860 => operationMap.CreateFieldIfSupported<SerialNumberForIskraAttribute>(Device, DeviceOperationKind.SRN_G, TammDeviceFieldModelParam.LDN, true),

                DeviceModelKind.EmhLZQJ => operationMap.CreateFieldIfSupported<SerialNumberForEmhAttribute>(Device, DeviceOperationKind.SRN_G, TammDeviceFieldModelParam.LDN, true),

                DeviceModelKind.Siemens7E => operationMap.CreateFieldIfSupported<IEC21SiemensSRNAttribute>(Device, DeviceOperationKind.SRN_G, TammDeviceFieldModelParam.LDN, true),

                DeviceModelKind.ElsterA1700 => operationMap.CreateFieldIfSupported<SerialNumberForElsterAttribute>(Device, DeviceOperationKind.SRN_G, TammDeviceFieldModelParam.LDN, true),

                DeviceModelKind.LandisGyrZmdIec => operationMap.CreateFieldIfSupported<IEC21LandisGyrIecSRNAttribute>(Device, DeviceOperationKind.SRN_G, TammDeviceFieldModelParam.LDN, true),

                DeviceModelKind.MetersitDomusNextNBIoTIec
                or DeviceModelKind.MetersitDomusNext169Iec
                or DeviceModelKind.MetersitDomusNextGprsIec
                or DeviceModelKind.MetersitCINBIoTIec => operationMap.CreateFieldIfSupported<IEC21MetersitGprsNBIoTSRNAttribute>(Device, DeviceOperationKind.SRN_G, TammDeviceFieldModelParam.SERIAL_NUMBER_METERSIT_GPRSNBIOT, true),

                _ =>
                    //in future when general class: DeviceOperationMap operationMap = IEC21OperationMapResolver.DoIt(Model.Kind);
                    throw new NotImplementedException($"{nameof(DeviceModelKind)}: {Model.Kind}")
            };

            if (IsSerialNumberSupported)
                SerialNumber.SetValue(Device.SerialNumber.Value);
        }

        public IEC21StringAttribute SerialNumber { get; private set; }

        public bool IsSerialNumberSupported => SerialNumber is not null;
    }
}
