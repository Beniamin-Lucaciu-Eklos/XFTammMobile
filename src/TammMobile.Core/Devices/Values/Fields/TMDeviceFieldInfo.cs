using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Core.Devices
{
    public class DeviceFieldInfo
    {
        public DeviceFieldInfo(Type typeOfField, IEnumerable<TammDeviceFieldModelParam> parameters)
            : this(typeOfField, MicroOperationParam.Unassigned, parameters)
        {
        }

        public DeviceFieldInfo(Type typeOfField, MicroOperationParam microOpeParam, IEnumerable<TammDeviceFieldModelParam> parameters)
        {
            TypeOfField = typeOfField;
            MicroOpeParamParam = microOpeParam;
            Parameters = parameters;
        }

        public Type TypeOfField { get; }

        public MicroOperationParam MicroOpeParamParam { get; }

        public IEnumerable<TammDeviceFieldModelParam> Parameters { get; }

        public bool Supports(IDeviceModel model)
        {
            bool isModelSupported = Parameters.Any(x => model.Supports(x));
            return isModelSupported;
        }

        public ITMDeviceField TryCreateField(ITMDevice device)
        {
            try
            {
                ITMDeviceField fld = (ITMDeviceField)Activator.CreateInstance(TypeOfField, device);
                return fld;
            }
            catch (Exception ex)
            {
                device.Logger.WriteError(ex);
                return default;
            }
        }
    }
}