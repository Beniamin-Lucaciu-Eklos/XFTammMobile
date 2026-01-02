using TammMobile.Comm.Fiorentini.Nfc.Attributes.General;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Layers
{
    public interface IFiorentiniNfcIdentityData : IDeviceIdentityData
    {
        FiorentiniAquoLdnUIBoardAttribute Ldn { get; }

        bool IsLdnSupported { get; }
    }

    public class FiorentiniNfcIdentityData : DeviceIdentityData, IFiorentiniNfcIdentityData
    {
        public FiorentiniNfcIdentityData(ITMDevice device)
            : base(device)
        {
            Initialize();
        }

        private void Initialize()
        {
            DeviceOperationMap operationMap = FiorentiniNfcOperationMapResolver.DoIt(Model.Kind);

            Ldn = operationMap.CreateFieldIfSupported<FiorentiniAquoLdnUIBoardAttribute>(Device, DeviceOperationKind.SRN_G, TammDeviceFieldModelParam.LDN, true);

            if (IsLdnSupported)
            {
                Ldn.SetValue(Device.SerialNumber.Value);
            }
        }

        public FiorentiniAquoLdnUIBoardAttribute Ldn { get; private set; }

        public bool IsLdnSupported => Ldn is not null;
    }
}
