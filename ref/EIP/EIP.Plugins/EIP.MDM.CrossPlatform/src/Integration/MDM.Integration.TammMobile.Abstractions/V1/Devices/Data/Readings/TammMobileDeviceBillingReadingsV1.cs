using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices
{
    public class TammMobileDeviceBillingReadingsV1 : TammMobileDeviceReadingsV1,
                                                        ITrnAcquireService<ITammMobileDeviceReadingsV1, TammMobileDeviceBillingReadingsV1>,
                                                        ITrnCloneService<TammMobileDeviceBillingReadingsV1>
    {
        public new virtual TammMobileDeviceBillingReadingsV1 Acquire(ITammMobileDeviceReadingsV1 other)
        {
            if (other is not null && other != this)
            {
                base.Acquire(other);
            }

            return this;
        }

        public virtual TammMobileDeviceBillingReadingsV1 Clone()
        {
            return new TammMobileDeviceBillingReadingsV1().Acquire(this);
        }
    }
}