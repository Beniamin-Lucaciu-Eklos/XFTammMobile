using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.iOS.Data;
using Terranova.CrossPlatform.Core.Abstractions.Collections;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.iOS.Devices.Enel.SMPR;

public class SMPRiOSLauncherService : SMPRLauncherService
{
    public SMPRiOSLauncherService(ITrnBundleFactory bundleFactory)
        : base(bundleFactory)
    {
    }

    protected override Task<ISMPRResponse> OnInvokeSmartModuleAsync(ISMPRRequest request, ITrnLogger logger)
    {
        ISMPRResponse response = new SMPRResponse(new TrniOSBundle(), new TrniOSBundle());
        return Task.FromResult(response);
    }
}

