using System.Collections.Generic;
using TammMobile.Comm.IEC21.Attributes.Historical;
using TammMobile.Comm.IEC21.Types.Readings.LoadProfile;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Readings
{
    //TMBL [DailyLoadProfile] done 2
    public class IEC21MetersitDailyLoadProfileAttribute : DailyLoadProfileForIecAttribute<IEC21LoadProfileMetersitCaptureObject>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS };

        public IEC21MetersitDailyLoadProfileAttribute(string registerArgument, ITMDevice device)
            : this(registerArgument, DefaultRegistersCount, device)
        {
        }

        public IEC21MetersitDailyLoadProfileAttribute(string registerArgument, int registersCount, ITMDevice device)
            : base("2100", registerArgument, registersCount, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitDailyLoadProfileAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            var captureObjects = new List<IEC21LoadProfileMetersitCaptureObject>();

            var rawValues = value[0].SafeSplit(",");

            rawValues.Each(x =>
            {
                if (!x.IsNullOrWhiteSpace())
                {
                    try
                    {
                        var captureObject = new IEC21LoadProfileMetersitCaptureObject();
                        captureObject.IsDaily = true;
                        captureObject.SetData(new string[] { x }, 1, Device.Logger);

                        if (captureObject.IsValid)
                        {
                            captureObjects.Add(captureObject);
                        }
                    }
                    catch
                    {
                        //nothing to do
                    }
                }
            });

            SetValue(captureObjects);
        }
    }
}
