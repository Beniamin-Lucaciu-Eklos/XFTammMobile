using TammMobile.Contracts.Comm.Layers;
using TammMobile.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public class DeviceFieldInfo
    {
        public DeviceFieldInfo(Type typeOfField, IEnumerable<ModelParam> modelParams)
            : this(typeOfField, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public DeviceFieldInfo(Type typeOfField, MicroOperationParam microOpeParam, IEnumerable<ModelParam> modelParams)
        {
            this.TypeOfField = typeOfField;
            this.MicroOpeParamParam = microOpeParam;
            this.modelParams = modelParams;
        }

        public Type TypeOfField { get; private set; }
        public MicroOperationParam MicroOpeParamParam { get; private set; }
        public IEnumerable<ModelParam> modelParams { get; private set; }

        public bool Supports(IDeviceModel model)
        {
            bool isModelSupported = this.modelParams.Any(x => model.Supports(x));
            return isModelSupported;
        }

        public IDeviceField CreateField(IDevice device)
        {
            IDeviceField fld = (IDeviceField)Activator.CreateInstance(TypeOfField, device);
            return fld;
        }
    }
}