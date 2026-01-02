using System.Collections.Generic;
using TammMobile.Core.Devices;

namespace TammMobile.Core.Activities
{
    public class TMDeviceOperationInfo
    {
        public TMDeviceOperationInfo(DeviceOperationKind operation, params DeviceFieldInfo[] fis)
        {
            this.Operation = operation;
            this.FieldsInfos = new List<DeviceFieldInfo>();
            if (fis is not null)
                this.FieldsInfos.AddRange(fis);
        }

        public DeviceOperationKind Operation { get; private set; }

        protected List<DeviceFieldInfo> FieldsInfos { get; private set; }

        public List<DeviceFieldInfo> SupportedFieldsInfosBy(IDeviceModel model)
        {
            return SupportedFieldsInfosBy(model, null);
        }

        public List<DeviceFieldInfo> SupportedFieldsInfosBy(IDeviceModel model, TammDeviceFieldModelParam? mpFilter)
        {
            List<DeviceFieldInfo> supportedItems = new List<DeviceFieldInfo>();

            if (mpFilter is null || model.Supports(mpFilter.Value))
            {
                foreach (var fi in FieldsInfos)
                {
                    foreach (var mp in fi.Parameters)
                    {
                        if (mpFilter is not null)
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
