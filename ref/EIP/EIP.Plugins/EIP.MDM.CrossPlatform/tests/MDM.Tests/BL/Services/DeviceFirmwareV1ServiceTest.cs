using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeterCommissioning;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_FRMW;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGFRMW;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesProtocols;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class DeviceFirmwareV1ServiceTest : MdmNonParallelTester
    {
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task FirmwareService_AlignOnHesAsync(CancellationToken cancellationToken)
        {
            using (var uow = new SupplyPointMeterNotificationsV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = uow };
                    var repoHesProtocol = new HesProtocolV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var repoAttachments = new AttachmentV1DbRepository() { UnitOfWork = uow };
                    var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = uow };
                    IDeviceFirmwareV1Service firmwareService = new DeviceFirmwareV1Service(repoFirmware, repoHesProtocol, repoPlugin, repoAttachments, repoFileStorage)
                    { UnitOfWork = uow };

                    CreateSampleEnvironmentForFirmwareOnTerranovaHes(uow);

                    await firmwareService.AlignOnHesAsync(1, 1, cancellationToken).ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        private static void CreateSampleEnvironmentForFirmwareOnTerranovaHes(IMdmUnitOfWork uow)
        {
            var m_plgTerranova = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "http://172.31.60.68:8731/SACService/", "http://172.31.60.68:8731/SACService/", uow.Context, SampleORM.SampleIDN, true);
            M_PLGDB.Create(m_plgTerranova, uow);

            M_FRMW item = SampleORM.BuildSampleM_FRMW(uow.Context);
            item.FST = MdmDeviceFirmwareStatus.Enabled;
            item.PRT = "FIORENTINI_HM";

            M_FRMWDB.Create(item, uow);

            M_PLGFRMW plgFrmw = SampleORM.BuildSampleM_PLGFRMW(uow.Context, SampleORM.SampleIDN, m_plgTerranova.KPL, item.FLN);
            M_PLGFRMWDB.Create(plgFrmw, uow);
        }
    }
}
