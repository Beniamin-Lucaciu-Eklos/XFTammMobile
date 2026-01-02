using TammMobile.Core.Data;
using TammMobile.Core.Mdm.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HandHeld;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;

namespace TammMobile.Core.App;

public class WorkOrderIncomingData
{
    public WorkOrderIncomingData()
    {
        RemovedDeviceInfo = new TammMobileRemovedDeviceInfo();
    }

    public string CompanyId { get; set; }

    public string ExternalId { get; set; }

    public TammMobileWorkOrderV1 WorkOrder { get; set; }

    public string ActivityCode { get; set; }

    public string SerialNumber { get; set; }

    public string HesProtocolCode { get; set; }

    public uint? EngagedPowerT1 { get; set; }

    public uint? EngagedPowerT2 { get; set; }

    public uint? EngagedPowerT3 { get; set; }

    public uint? EngagedPowerT4 { get; set; }

    public uint? EngagedPowerT5 { get; set; }

    public uint? EngagedPowerT6 { get; set; }

    public uint? AvailablePowerT1 { get; set; }

    public uint? AvailablePowerT2 { get; set; }

    public uint? AvailablePowerT3 { get; set; }

    public uint? AvailablePowerT4 { get; set; }

    public uint? AvailablePowerT5 { get; set; }

    public uint? AvailablePowerT6 { get; set; }

    public uint? AllowancePower { get; set; }

    public string SupplyPointCode { get; set; }

    public bool MustAcquireReadingsWhenRemoving { get; set; }

    public TammMobileRemovedDeviceInfo RemovedDeviceInfo { get; set; }

    public uint? PrimaryElementRatioTransformer { get; set; }

    public uint? SecondaryElementRatioTransformer { get; set; }
}

public class AppToAppIncomingData : WorkOrderIncomingData
{
    public AppToAppIncomingData(WorkForceActivityOrigin origin)
    {
        Origin = origin;
    }

    public WorkForceActivityOrigin Origin { get; protected set; }

    public string WFMCode { get; set; }

    public string UserName { get; set; }

    public string Password { get; set; }

    public string ExternalCompanyId { get; set; }

    public bool SkipActivityOutcomeConfirmationFromUser { get; set; }
    
    public bool EnableDeviceSecurityKeysDownload { get; set; }

    public byte[] RawContent { get; set; }
}