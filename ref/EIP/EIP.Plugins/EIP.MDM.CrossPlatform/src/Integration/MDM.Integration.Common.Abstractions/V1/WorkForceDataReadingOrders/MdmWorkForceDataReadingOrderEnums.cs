using DBEnum;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmMassiveWorkForceDataReadingOrderExecutionMode
    {
        [DBValue("D")]
        WalkByDriveBy,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmMassiveWorkForceDataReadingOrderStatus
    {
        [DBValue("N")]
        New = 0,

        [DBValue("A")]
        Assigned = 1,

        [DBValue("D")]
        DownloadingOnHandheld = 2,

        [DBValue("W")]
        DownloadedOnHandheld = 3, 

        [DBValue("I")]
        ReceivingOutcome = 4,

        [DBValue("R")]
        OutcomeReceived = 5,

        [DBValue("P")]
        Partial = 6,

        [DBValue("O")]
        Completed = 7,

        [DBValue("K")]
        Failed = 8,

        [DBValue("T")]
        CancelingRequested = 9,
        
        [DBValue("C")]
        Canceled = 10,
    }
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmWorkForceDataReadingOrderStatus
    {
        [DBValue("N")]
        New = 0,

        [DBValue("P")]
        Partial = 6,

        [DBValue("O")]
        Completed = 7,

        [DBValue("K")]
        Failed = 8
    }
    public enum MdmMassiveWorkForceDataReadingOrderActionKind
    {
        UpdateStatus,
        UpdateDownloadedOrders,
        Finalize
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmMassiveWorkForceDataReadingOrderRequestedStatus
    {
        Cancel,
        DownloadedOnHandheld,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmWorkForceDataReadingOrderStatusProcessing
    {
        [DBValue("N")]
        New = 0,

        [DBValue("W")]
        DownloadedOnHandheld = 3,

        [DBValue("R")]
        OutcomeReceived = 5,

    }
}