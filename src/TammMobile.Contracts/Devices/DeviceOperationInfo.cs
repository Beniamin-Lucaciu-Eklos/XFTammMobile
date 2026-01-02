using TammMobile.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices
{
    public class DeviceOperationInfo
    {
        public DeviceOperationInfo(DeviceOperationKind operation, params TMDeviceFieldInfo[] fis)
        {
            this.Operation = operation;
            this.FieldsInfos = new List<TMDeviceFieldInfo>();
            if (fis != null)
                this.FieldsInfos.AddRange(fis);
        }

        public DeviceOperationKind Operation { get; private set; }

        protected List<TMDeviceFieldInfo> FieldsInfos { get; private set; }

        public List<TMDeviceFieldInfo> SupportedFieldsInfosBy(ITMDeviceModel model)
        {
            return SupportedFieldsInfosBy(model, null);
        }

        public List<TMDeviceFieldInfo> SupportedFieldsInfosBy(ITMDeviceModel model, ModelParam? mpFilter)
        {
            List<TMDeviceFieldInfo> supportedItems = new List<TMDeviceFieldInfo>();

            if (mpFilter == null || model.Supports(mpFilter.Value))
            {
                foreach (var fi in FieldsInfos)
                {
                    foreach (var mp in fi.modelParams)
                    {
                        if (mpFilter != null)
                        {
                            if (mpFilter.Value == mp)
                            {
                                supportedItems.Add(fi);
                                break;
                            }
                        }
                        else if (model.Supports(mp))
                        {
                            supportedItems.Add(fi);
                            break;
                        }
                    }
                }
            }

            return supportedItems;
        }
    }
}
