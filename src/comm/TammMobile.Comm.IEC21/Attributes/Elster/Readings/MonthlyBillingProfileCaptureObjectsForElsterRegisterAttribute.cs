using System;
using System.Collections.Generic;
using TammMobile.Comm.IEC21.Attributes.IEC21Base.Readings;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Elster.Readings
{
    public class MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute : IECHistoricalDataAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS };

        protected List<EnergyLoadProfileGmeCaptureObject> CaptureObjectsList;

        public MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute(int register, string registerArgument, bool isLast, ITMDevice device)
            : base("543" + register.ToString("X3"), registerArgument, '1', new DeviceSearchCriteria<DateTime>(), device, SupportedModelParams)
        {
            CumulativeTotalRegister = register;
            CaptureObjectsList = new List<EnergyLoadProfileGmeCaptureObject>();
            IsLast = isLast;
        }

        public bool IsLast { get; set; }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override DeviceMeasuresSearchResult GetSearchResult()
        {
            var searchResult = new DeviceMeasuresSearchResult();

            if (CaptureObjectsList is not null && CaptureObjectsList.Count > 0)
            {
                foreach (EnergyLoadProfileGmeCaptureObject objects in CaptureObjectsList)
                {
                    searchResult.Data.Add(objects.ToDeviceMeasure());
                }
            }

            return searchResult;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
        }

        private int CumulativeTotalRegister { get; set; }
    }
}