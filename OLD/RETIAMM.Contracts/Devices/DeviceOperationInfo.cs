using TammMobile.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public class DeviceOperationInfo
    {
        public DeviceOperationInfo(DeviceOperationType operation, params DeviceFieldInfo[] fis)
        {
            this.Operation = operation;
            this.FieldsInfos = new List<DeviceFieldInfo>();
            if (fis != null)
                this.FieldsInfos.AddRange(fis);
        }

        public DeviceOperationType Operation { get; private set; }

        protected List<DeviceFieldInfo> FieldsInfos { get; private set; }

        public List<DeviceFieldInfo> SupportedFieldsInfosBy(IDeviceModel model)
        {
            return SupportedFieldsInfosBy(model, null);
        }

        public List<DeviceFieldInfo> SupportedFieldsInfosBy(IDeviceModel model, ModelParam? mpFilter)
        {
            List<DeviceFieldInfo> supportedItems = new List<DeviceFieldInfo>();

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
