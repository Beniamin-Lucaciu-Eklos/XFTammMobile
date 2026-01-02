using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Helpers
{
    public class MeterItaliaHelper
    {
        public static IDeviceModel TryApplyVersioning(IDeviceIdentity device)
        {
            IDeviceModel newVersionedModel = null;

            var baseModel = device.Model;
            KnownDeviceModels modelsManager = KnownDeviceModels.Instance;

            if (baseModel.Kind == DeviceModelKind.MeterItaliaEg4Ef4Gsm)
            {
                if (IsMeterItaliaFW250601OrPrevious(device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MeterItaliaEg4Ef4Gsm, DeviceModelVersionKind.MeterItaliaFW250601OrPrevious);
                }
                else if (IsMeterItaliaFW250801_350400(device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MeterItaliaEg4Ef4Gsm, DeviceModelVersionKind.MeterItaliaFW250801_350400);
                }
                else if (IsMeterItaliaFW350401OrLatest(device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MeterItaliaEg4Ef4Gsm, DeviceModelVersionKind.MeterItaliaFW350401OrLatest);
                }
                else
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MeterItaliaEg4Ef4Gsm, DeviceModelVersionKind.MeterItaliaFW250601OrPrevious);
                }
            }

            return newVersionedModel;
        }

        public static bool IsMeterItaliaFW250601OrPrevious(string fwNM)
        {
            return SafeFwConversion(fwNM) <= 250601;
        }

        public static bool IsMeterItaliaFW250801_350400(string fwNM)
        {
            return SafeFwConversion(fwNM) > 250801 && SafeFwConversion(fwNM) < 350401;
        }

        public static bool IsMeterItaliaFW350401OrLatest(string fwNM)
        {
            return SafeFwConversion(fwNM) >= 350401;
        }

        private static int SafeFwConversion(string fw)
        {
            if (!int.TryParse(fw.Replace(".", ""), out int intFw))
                intFw = 0;

            return intFw;
        }
    }
}
