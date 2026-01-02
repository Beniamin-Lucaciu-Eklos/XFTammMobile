using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class DeviceCommunicationPeriodRepositoryTest : MdmNonParallelTester
    {
        public static List<WebDeviceCommunicationPeriodInfoV1> GetDeviceCommunicationPeriodRepositoryData(IMdmUnitOfWork uow)
        {
            var result = new List<WebDeviceCommunicationPeriodInfoV1>();
            result.Add(SampleDto.BuildSampleWebDeviceCommunicationPeriodInfoV1("AAA111", "AAA222", SampleORM.SampleCODUTE, DateTime.Now, uow));
            result.Add(SampleDto.BuildSampleWebDeviceCommunicationPeriodInfoV1("BBB111", "BBB222", SampleORM.SampleCODUTE, DateTime.Now, uow));
            result.Add(SampleDto.BuildSampleWebDeviceCommunicationPeriodInfoV1("CCC111", "CCC222", SampleORM.SampleCODUTE, DateTime.Now, uow));
            return result;
        }


    }
}