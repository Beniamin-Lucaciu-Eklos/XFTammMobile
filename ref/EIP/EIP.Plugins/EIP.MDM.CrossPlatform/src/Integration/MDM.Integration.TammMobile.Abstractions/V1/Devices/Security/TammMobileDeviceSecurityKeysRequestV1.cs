using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HandHeld;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices
{
    [ExcludeFromCodeCoverage]
    public class TammMobileDeviceSecurityKeysRequestV1 : ITrnAcquireService<TammMobileDeviceSecurityKeysRequestV1>,
                                                            ITrnClearService<TammMobileDeviceSecurityKeysRequestV1>,
                                                            ITammMobileHandHeldRequestV1,
                                                            ITammMobileActivityInfoV1,
                                                            ITrnAcquireService<ITammMobileHandHeldRequestV1, TammMobileDeviceSecurityKeysRequestV1>,
                                                            ITrnAcquireService<ITammMobileActivityInfoV1, TammMobileDeviceSecurityKeysRequestV1>
    {
        public string DeviceSerialNumber { get; set; }
        public string SupplyPointCode { get; set; }
        public string RemoteReadingId { get; set; }
        public string DeviceModelCode { get; set; }
        public TammMobileDeviceKind? DeviceKind { get; set; }
        public TammMobileHandHeldRequestSource? Source { get; set; }
        public string SourceId { get; set; }
        public string SourceExternalId { get; set; }
        public string SourceCode { get; set; }
        public string SourceActivityCode { get; set; }
        public string HandHeldId { get; set; }
        public HandHeldInfoV1 HandHeldInfo { get; set; }
        public string ApplicationVersion { get; set; }
        public TammMobilePlatform? Platform { get; set; }
        public string DeviceId { get; set; }

        public virtual TammMobileDeviceSecurityKeysRequestV1 Clear()
        {
            DeviceSerialNumber = null;
            SupplyPointCode = null;
            RemoteReadingId = null;
            DeviceModelCode = null;
            DeviceKind = null;
            Source = null;
            SourceId = null;
            SourceExternalId = null;
            SourceCode = null;
            SourceActivityCode = null;
            HandHeldId = null;
            HandHeldInfo = null;
            ApplicationVersion = null;
            Platform = null;
            DeviceId = null;

            return this;
        }

        public virtual TammMobileDeviceSecurityKeysRequestV1 Acquire(ITammMobileHandHeldRequestV1 other)
        {
            if (other is not null && other != this)
            {
                HandHeldId = other.HandHeldId;
                DeviceId = other.DeviceId;

                if (other.HandHeldInfo is not null)
                {
                    if (HandHeldInfo is null)
                    {
                        HandHeldInfo = new HandHeldInfoV1();
                    }

                    HandHeldInfo.Acquire(other.HandHeldInfo);
                }
                else
                {
                    HandHeldInfo = null;
                }

                ApplicationVersion = other.ApplicationVersion;
                Platform = other.Platform;
            }

            return this;
        }

        public virtual TammMobileDeviceSecurityKeysRequestV1 Acquire(ITammMobileActivityInfoV1 other)
        {
            if (other is not null && other != this)
            {
                DeviceSerialNumber = other.DeviceSerialNumber;
                SupplyPointCode = other.SupplyPointCode;
                DeviceModelCode = other.DeviceModelCode;
                DeviceKind = other.DeviceKind;
                Source = other.Source;
                SourceId = other.SourceId;
                SourceExternalId = other.SourceExternalId;
                SourceCode = other.SourceCode;
                SourceActivityCode = other.SourceActivityCode;
            }

            return this;
        }

        public virtual TammMobileDeviceSecurityKeysRequestV1 Acquire(TammMobileDeviceSecurityKeysRequestV1 other)
        {
            if (other is not null && other != this)
            {
                DeviceSerialNumber = other.DeviceSerialNumber;
                SupplyPointCode = other.SupplyPointCode;
                RemoteReadingId = other.RemoteReadingId;
                DeviceModelCode = other.DeviceModelCode;
                DeviceKind = other.DeviceKind;
                Source = other.Source;
                SourceId = other.SourceId;
                SourceExternalId = other.SourceExternalId;
                SourceCode = other.SourceCode;
                SourceActivityCode = other.SourceActivityCode;
                HandHeldId = other.HandHeldId;

                if (other.HandHeldInfo is not null)
                {
                    if (HandHeldInfo is null)
                    {
                        HandHeldInfo = new HandHeldInfoV1();
                    }

                    HandHeldInfo.Acquire(other.HandHeldInfo);
                }
                else
                {
                    HandHeldInfo = null;
                }

                ApplicationVersion = other.ApplicationVersion;
                Platform = other.Platform;
                DeviceId = other.DeviceId;
            }

            return this;
        }
    }

    [ExcludeFromCodeCoverage]
    public class TammMobileDeviceSecurityKeysRequestExtendedV1 : TammMobileDeviceSecurityKeysRequestV1
    {
        public string OperatorId { get; set; }
    }
}