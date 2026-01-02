using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices
{
    public static class DeviceV1MappingHelper
    {
        public static DeviceMainInfoV1 MapDeviceMainInfoV1(MSE mse, ITrnContext context)
        {
            var dto = new DeviceMainInfoV1();

            dto.Id = mse.GetId(context.Encryptor);
            dto.SerialNumber = mse.CODMSE;
            dto.RemoteReadingId = mse.IDTLT;

            return dto;
        }

        public static DeviceMainInfoV1 MapDeviceMainInfoV1(M_IEVEEx ieveEx, ITrnContext context)
        {
            var dto = new DeviceMainInfoV1();
            MSEKEY keyMse = new MSEKEY() { IDN = ieveEx.IDN, KSE = ieveEx.KSE };
            
            dto.Id = keyMse.GetId(context.Encryptor);
            dto.SerialNumber = ieveEx.CODMSE;
            dto.RemoteReadingId = ieveEx.IDTLT;
            dto.HesProtocol = new DeviceHesProtocolV1()
            {
                Code = ieveEx.PROTOCOL,
                Description = DeviceHesProtocolCodeExtensions.MapCodeToDescription(ieveEx.PROTOCOL)
            };

            return dto;
        }

        public static WebDeviceReducedV1 MapWebDeviceReducedV1(this IWebDeviceReducedV1 item, ITrnContext context)
        {
            var dto = new WebDeviceReducedV1();

            if (item == null)
                return dto;

            MSEKEY mseKey = new() { IDN = item.IDN, KSE = item.KSE };

            dto.Id = mseKey.GetId(context.Encryptor);
            dto.RemoteReadingId = item.IDTLT;
            dto.SerialNumber = item.MSE_CODMSE;

            dto.FurtherInfo = new DeviceFurtherInfoV1()
            {
                ElectricMeterCategory = item.METERCAT.Wrap(context),
                SizeClass = (item.KS == MdmServiceKind.Electric ? SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(item.MTM_TTM, item.KMTE_CODMTE) : SupplyPointMeterV1MappingHelper.MapMdmExternalSizeClassKind(item.CLM)).Wrap(context)
            };

            dto.HesProtocol = new DeviceHesProtocolV1()
            {
                Code = item.PROTOCOL,
                Description = DeviceHesProtocolCodeExtensions.MapCodeToDescription(item.PROTOCOL)
            };

            return dto;
        }
    }
}