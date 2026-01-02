using TammMobile.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;
using TammMobile.Core.UnitsOfWork;

namespace TammMobile.Contracts.Devices
{
    public class TMDeviceFieldInfo
    {
        public TMDeviceFieldInfo(Type typeOfField, IEnumerable<ModelParam> modelParams)
            : this(typeOfField, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public TMDeviceFieldInfo(Type typeOfField, MicroOperationParam microOpeParam, IEnumerable<ModelParam> modelParams)
        {
            this.TypeOfField = typeOfField;
            this.MicroOpeParamParam = microOpeParam;
            this.modelParams = modelParams;
        }

        public Type TypeOfField { get; private set; }
        public MicroOperationParam MicroOpeParamParam { get; private set; }
        public IEnumerable<ModelParam> modelParams { get; private set; }

        public bool Supports(ITMDeviceModel model)
        {
            bool isModelSupported = this.modelParams.Any(x => model.Supports(x));
            return isModelSupported;
        }

        public ITMDeviceField CreateField(ITMUnitOfWork unitOfWork)
        {
            ITMDeviceField fld = (ITMDeviceField)Activator.CreateInstance(TypeOfField, unitOfWork);
            return fld;
        }
    }
}