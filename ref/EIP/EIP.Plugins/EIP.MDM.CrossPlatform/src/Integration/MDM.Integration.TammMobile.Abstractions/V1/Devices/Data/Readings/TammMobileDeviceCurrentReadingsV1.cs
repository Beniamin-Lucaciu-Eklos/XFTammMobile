using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices
{
    public class TammMobileDeviceCurrentReadingsV1 : TammMobileDeviceReadingsV1,
                                                        ITrnAcquireService<ITammMobileDeviceReadingsV1, TammMobileDeviceCurrentReadingsV1>,
                                                        ITrnCloneService<TammMobileDeviceCurrentReadingsV1>
    {
        public new virtual TammMobileDeviceCurrentReadingsV1 Acquire(ITammMobileDeviceReadingsV1 other)
        {
            if (other is not null && other != this)
            {
                base.Acquire(other);
            }

            return this;
        }

        public virtual TammMobileDeviceCurrentReadingsV1 Clone()
        {
            return new TammMobileDeviceCurrentReadingsV1().Acquire(this);
        }
    }
}