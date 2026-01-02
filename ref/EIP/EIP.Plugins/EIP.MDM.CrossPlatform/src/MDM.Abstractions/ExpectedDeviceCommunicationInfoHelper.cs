using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class ExpectedDeviceCommunicationInfoHelper
    {
        public static List<List<ExpectedDeviceCommunicationInfoV1>> ComputeForElectricDevice(DateTime day, bool isDeviceInstalled)
        {
            var strategies = new List<List<ExpectedDeviceCommunicationInfoV1>>();

            //Electric devices have by definition 1 daily call and 1 strategy if the device is installed
            if (isDeviceInstalled)
                strategies.Add(new ExpectedDeviceCommunicationInfoV1[] { new ExpectedDeviceCommunicationInfoV1() { DayCode = day.PackDateyyyyMMdd() } }.ToList());

            return strategies;
        }

        public static uint ComputeTotalCount(this List<List<ExpectedDeviceCommunicationInfoV1>> expectedDeviceCommunicationsForAllStrategies)
        {
            uint count = 0;

            if(expectedDeviceCommunicationsForAllStrategies!=null && expectedDeviceCommunicationsForAllStrategies.Count() > 0)
            {
                expectedDeviceCommunicationsForAllStrategies.ForEach(expectedCommunicationsStrategy =>
                {
                    if (expectedCommunicationsStrategy != null)
                        count += (uint) expectedCommunicationsStrategy.Where(x=>x != null).Count();
                });
            }

            return count;
        }
    }
}
