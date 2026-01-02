namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public static class UnplannedWorkOrderRequestV1Extensions
    {
        public static UnplannedWorkOrderRequestV1 RemoveCommandContents(this UnplannedWorkOrderRequestV1 originalRequest)
        {
            UnplannedWorkOrderRequestV1 item = null;

            if (originalRequest != null)
            {
                item = new UnplannedWorkOrderRequestV1()
                {
                    Attachments = originalRequest.Attachments,
                    Code = originalRequest.Code,
                    DeviceInstallationDate = originalRequest.DeviceInstallationDate,
                    DeviceRemovalDate = originalRequest.DeviceRemovalDate,
                    RemovalCause = originalRequest.RemovalCause,
                    DeviceSerialNumber = originalRequest.DeviceSerialNumber,
                    ExecutionMode = originalRequest.ExecutionMode,
                    ExecutionParameters = originalRequest.ExecutionParameters,
                    ExecutionDate = originalRequest.ExecutionDate,
                    ExternalCompanyCode = originalRequest.ExternalCompanyCode,
                    ExternalId = originalRequest.ExternalId,
                    FailureInfo = originalRequest.FailureInfo,
                    HesPlugin = originalRequest.HesPlugin,
                    InstalledMeterCode = originalRequest.InstalledMeterCode,
                    Readings = originalRequest.Readings,
                    ReceivedTimestamp = originalRequest.ReceivedTimestamp,
                    RemovedDeviceSerialNumber = originalRequest.RemovedDeviceSerialNumber,
                    RemovedDeviceStatus = originalRequest.RemovedDeviceStatus,
                    RequestAction = originalRequest.RequestAction,
                    RequestId = originalRequest.RequestId,
                    RequestTimestamp = originalRequest.RequestTimestamp,
                    Result = originalRequest.Result,
                    Service = originalRequest.Service,
                    SupplyPointCode = originalRequest.SupplyPointCode,
                    SupplyPointGroup = originalRequest.SupplyPointGroup,
                    WorkForceExecutionInfo = originalRequest.WorkForceExecutionInfo,                    
                };
            }

            return item;
        }
    }
}
