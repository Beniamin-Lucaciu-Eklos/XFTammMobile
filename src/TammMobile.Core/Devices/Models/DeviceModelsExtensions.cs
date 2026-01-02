using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using TammMobile.Core.Devices.Models;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Devices
{
    public static class DeviceModelsExtensions
    {
        private static readonly ImmutableDictionary<string, DeviceModelKind?> KnownMeterCodes = new Dictionary<string, DeviceModelKind?>
        {
            {MdmElectricMeterCode.GISM,DeviceModelKind.EnelGism},
            {MdmElectricMeterCode.GIST,DeviceModelKind.EnelGist},
            {MdmElectricMeterCode.GISS,DeviceModelKind.EnelGiss},
            {MdmElectricMeterCode.GEMIS,DeviceModelKind.EnelGemis},
            {MdmElectricMeterCode.GETIS,DeviceModelKind.EnelGetis},
            {MdmElectricMeterCode.GESIS,DeviceModelKind.EnelGesis},
            {MdmElectricMeterCode.EnelDirect,DeviceModelKind.EnelDirect},
            {MdmElectricMeterCode.EnelSemiDirect,DeviceModelKind.EnelSemiDirect}
        }.ToImmutableDictionary();

        public static string GetMeterCode(this DeviceModelKind modelKind)
        {
            string meterCode = KnownMeterCodes.FirstOrDefault(x => x.Value == modelKind).Key;
            return meterCode;
        }

        public static string GetMeterCode(this DeviceModelKind? modelKind)
        {
            string meterCode = KnownMeterCodes.FirstOrDefault(x => x.Value == modelKind).Key;
            return meterCode;
        }

        public static DeviceModelKind? GetModelKindFromMeterCode(this string meterCode)
        {
            DeviceModelKind? modelKind = KnownMeterCodes.FirstOrDefault(x => x.Key == meterCode).Value;
            return modelKind;
        }

        public static DeviceModel GetModelFromName(this DeviceModelKind? name)
        {
            switch (name)
            {
                case DeviceModelKind.EnelGism:
                    return new TMEnelGismDeviceModel();

                case DeviceModelKind.EnelGiss:
                    return new TMEnelGissDeviceModel();

                case DeviceModelKind.EnelGist:
                    return new TMEnelGistDeviceModel();

                case DeviceModelKind.EnelGemis:
                    return new TMEnelGemisDeviceModel();

                case DeviceModelKind.EnelGesis:
                    return new TMEnelGesisDeviceModel();

                case DeviceModelKind.EnelGetis:
                    return new TMEnelGetisDeviceModel();

                case DeviceModelKind.EnelDirect:
                    return new TMEnelDirectDeviceModel();

                case DeviceModelKind.EnelSemiDirect:
                    return new TMEnelSemiDirectDeviceModel();

                default:
                    return new DeviceModel();
            }
        }

        public static TammMobileDeviceManufacturerKind GetManufacturer(this DeviceModelKind modelKind)
        {
            switch (modelKind)
            {
                case DeviceModelKind.EnelGism:
                case DeviceModelKind.EnelGiss:
                case DeviceModelKind.EnelGist:
                case DeviceModelKind.EnelGemis:
                case DeviceModelKind.EnelGesis:
                case DeviceModelKind.EnelGetis:
                case DeviceModelKind.EnelDirect:
                case DeviceModelKind.EnelSemiDirect:
                    return TammMobileDeviceManufacturerKind.Enel;

                default:
                    return TammMobileDeviceManufacturerKind.Undefined;
            }
        }

        public static TammMobileStatusWordStringRawContentFormat GetStatusWordFormat(this DeviceModelKind modelKind)
        {
            if (modelKind.GetManufacturer() == TammMobileDeviceManufacturerKind.Enel)
            {
                return TammMobileStatusWordStringRawContentFormat.Enel;
            }
            else return TammMobileStatusWordStringRawContentFormat.Tamm;
        }

        public static List<IDeviceModel> Clone(this IEnumerable<IDeviceModel> models)
        {
            var clonedModels = new List<IDeviceModel>();

            foreach (var model in models)
            {
                clonedModels.Add(model.Clone());
            }

            return clonedModels;
        }
    }
}
