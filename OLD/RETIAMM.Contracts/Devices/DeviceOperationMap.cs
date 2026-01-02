
using TammMobile.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public abstract class DeviceOperationMap
    {
        private readonly Dictionary<DeviceOperationType, DeviceOperationInfo> _modelsOpeParams = new Dictionary<DeviceOperationType, DeviceOperationInfo>();

        protected void AddModelOpeParams(DeviceOperationType operation, params DeviceFieldInfo[] fis)
        {
            _modelsOpeParams.Add(operation, new DeviceOperationInfo(operation, fis));
        }

        protected void RemoveModelOpeParams(DeviceOperationType operationType)
        {
            _modelsOpeParams.Remove(operationType);
        }

        public DeviceOperationInfo GetOperationInfo(DeviceOperationType operationType)
        {
            DeviceOperationInfo oi = _modelsOpeParams.ContainsKey(operationType) ? _modelsOpeParams[operationType] : null;
            return oi;
        }

        public bool IsOperationSupported(DeviceOperationType operationType, IDeviceModel model)
        {
            if (_modelsOpeParams.ContainsKey(operationType))
            {
                DeviceOperationInfo oi = _modelsOpeParams[operationType];
                return oi.SupportedFieldsInfosBy(model).Count > 0;
            }

            return false;
        }

        public T CreateFieldIfSupported<T>(IDeviceIdentity identity, DeviceOperationType ot, ModelParam mp, bool firstOrLast) where T : DeviceField
        {
            T field = default(T);

            DeviceOperationInfo oi = GetOperationInfo(ot);
            if (oi != null)
            {
                List<DeviceFieldInfo> fis = oi.SupportedFieldsInfosBy(identity.Model, mp);
                if (fis != null && fis.Count > 0)
                {
                    DeviceFieldInfo fi = firstOrLast? fis.Last() : fis.First();
                    field = fi.CreateField(null) as T;
                }
            }

            return field;
        }
    }
}