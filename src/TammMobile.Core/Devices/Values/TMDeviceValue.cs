using TammMobile.Core.UnitsOfWork;
using TammMobile.Core.Devices;

namespace TammMobile.Core.Devices
{
    public interface IDeviceValue : ITammDeviceValue, IValueInfo
    {
        // new IDevice Parent { get; }
    }

    public interface IDeviceValue<TValue> : IDeviceValue, IValueInfo<TValue>
    {
        new TValue Value { get; set; }
    }

    public class TMDeviceValue<TValue> : ValueInfo<TValue>, IDeviceValue<TValue>
    {
        public TMDeviceValue(string propertyName)
            : this(null, propertyName, true)
        {
        }

        public TMDeviceValue(string propertyName, bool validationEnabled)
            : this(null, propertyName, validationEnabled)
        {
        }

        public TMDeviceValue(IValueInfoValidationContext parent, string propertyName, bool validationEnabled)
            : base(parent, propertyName, validationEnabled)
        {
            ValueException = IValueConstants.DefaultException;
        }

        public new ITMUnitOfWork Parent { get; protected set; }
    }
}
