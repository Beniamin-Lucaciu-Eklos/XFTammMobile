using HesTerranova;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.Terranova;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Firmware.Hes
{
    public class FirmwareV1TerranovaHesProxy : HesTerranovaClientProxyLogger, IFirmwareV1HesProxy
    {
        public FirmwareV1TerranovaHesProxy(InternalHesPluginMainInfoV1 plugin, IMdmUnitOfWork uow) : base(plugin, uow) {}
               
        public bool AlignFirmware(InternalDeviceFirmwareV1 firmware)
        {
            try
            {
                var request = new ChangeFirmwareRequest()
                {
                    fileData = firmware.Content,
                    ID = firmware.ContentId,
                    cost = firmware.HesProtocolCode,
                    json = firmware.AdditionalInformation,
                    deleteExisting = firmware.Status == MdmDeviceFirmwareStatus.Disabled
                };

                // var response = Client.ChangeFirmware(request);
                var response = InvokeChangeFirmwareAndLogTrace(request, firmware.CompanyId);
                return response.ChangeFirmwareResult;
            }
            catch
            {
                throw;
            }
        }
    }
}