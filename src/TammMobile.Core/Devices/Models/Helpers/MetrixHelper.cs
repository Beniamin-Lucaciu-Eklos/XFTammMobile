namespace TammMobile.Core.Devices.Models.Helpers
{
    public class MetrixHelper
    {
        public static IDeviceModel TryApplyVersioning(IDeviceIdentity device)
        {
            IDeviceModel newVersionedModel = null;

            var baseModel = device.Model;
            KnownDeviceModels modelsManager = KnownDeviceModels.Instance;

            if (baseModel.Kind == DeviceModelKind.MetrixMx3000)
            {
                if (IsMetrixFW4XX(device.FirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetrixMx3000, DeviceModelVersionKind.MetrixMX3000);
                }
                else if (IsMetrixFW2XX(device.FirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetrixMx3000, DeviceModelVersionKind.MetrixMX3000S);
                }
                else
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetrixMx3000, DeviceModelVersionKind.MetrixMX3000);
                }
            }

            return newVersionedModel;
        }

        public static bool IsMetrixFW2XX(string fw)
        {
            return SafeFwConversion(fw) <= 299;
        }

        public static bool IsMetrixFW4XX(string fw)
        {
            return SafeFwConversion(fw) >= 400;
        }

        private static int SafeFwConversion(string fw)
        {
            if (!int.TryParse(fw.Replace(".", ""), out int intFw))
                intFw = 0;

            return intFw;
        }
    }
}
