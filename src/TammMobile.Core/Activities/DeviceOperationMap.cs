using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Devices;

namespace TammMobile.Core.Activities
{
    public abstract class DeviceOperationMap
    {
        private readonly Dictionary<DeviceOperationKind, TMDeviceOperationInfo> _modelsOpeParams = new Dictionary<DeviceOperationKind, TMDeviceOperationInfo>();

        protected void AddModelOpeParams(DeviceOperationKind operation, params DeviceFieldInfo[] fis)
        {
            _modelsOpeParams.Add(operation, new TMDeviceOperationInfo(operation, fis));
        }

        protected void RemoveModelOpeParams(DeviceOperationKind operationType)
        {
            _modelsOpeParams.Remove(operationType);
        }

        public TMDeviceOperationInfo GetOperationInfo(DeviceOperationKind operationType)
        {
            TMDeviceOperationInfo oi = _modelsOpeParams.ContainsKey(operationType) ? _modelsOpeParams[operationType] : null;
            return oi;
        }

        public bool IsOperationSupported(DeviceOperationKind operationType, IDeviceModel model)
        {
            if (_modelsOpeParams.ContainsKey(operationType))
            {
                TMDeviceOperationInfo oi = _modelsOpeParams[operationType];
                return oi.SupportedFieldsInfosBy(model).Count > 0;
            }

            return false;
        }

        public T CreateFieldIfSupported<T>(ITMDevice device, DeviceOperationKind ot, TammDeviceFieldModelParam mp, bool firstOrLast) where T : TMDeviceField
        {
            T field = default(T);

            TMDeviceOperationInfo oi = GetOperationInfo(ot);
            if (oi is not null)
            {
                List<DeviceFieldInfo> fis = oi.SupportedFieldsInfosBy(device.Model, mp);
                if (fis is not null && fis.Count > 0)
                {
                    DeviceFieldInfo fi = firstOrLast ? fis.Last() : fis.First();
                    field = fi.TryCreateField(device) as T;
                }
            }

            return field;
        }
    }
}