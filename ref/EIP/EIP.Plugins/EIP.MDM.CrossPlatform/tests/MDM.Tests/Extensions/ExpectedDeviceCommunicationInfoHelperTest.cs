using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Extensions
{
    public class ExpectedDeviceCommunicationInfoHelperTest : MdmParallelTester
    {
        [Fact]
        public void ComputeTotalCount()
        {
            List<List<ExpectedDeviceCommunicationInfoV1>> expectedDeviceCommunicationsForAllStrategies = null;
            AssertTrue(expectedDeviceCommunicationsForAllStrategies.ComputeTotalCount() == 0);

            expectedDeviceCommunicationsForAllStrategies = new List<List<ExpectedDeviceCommunicationInfoV1>>();
            AssertTrue(expectedDeviceCommunicationsForAllStrategies.ComputeTotalCount() == 0);

            expectedDeviceCommunicationsForAllStrategies = new List<List<ExpectedDeviceCommunicationInfoV1>>();
            expectedDeviceCommunicationsForAllStrategies.Add(new List<ExpectedDeviceCommunicationInfoV1>());
            AssertTrue(expectedDeviceCommunicationsForAllStrategies.ComputeTotalCount() == 0);

            expectedDeviceCommunicationsForAllStrategies = new List<List<ExpectedDeviceCommunicationInfoV1>>();
            expectedDeviceCommunicationsForAllStrategies.Add(null);
            AssertTrue(expectedDeviceCommunicationsForAllStrategies.ComputeTotalCount() == 0);

            expectedDeviceCommunicationsForAllStrategies = new List<List<ExpectedDeviceCommunicationInfoV1>>();
            expectedDeviceCommunicationsForAllStrategies.Add(new ExpectedDeviceCommunicationInfoV1[] { null }.ToList());
            AssertTrue(expectedDeviceCommunicationsForAllStrategies.ComputeTotalCount() == 0);

            expectedDeviceCommunicationsForAllStrategies = new List<List<ExpectedDeviceCommunicationInfoV1>>();
            expectedDeviceCommunicationsForAllStrategies.Add(new ExpectedDeviceCommunicationInfoV1[] { null, new ExpectedDeviceCommunicationInfoV1() }.ToList());
            AssertTrue(expectedDeviceCommunicationsForAllStrategies.ComputeTotalCount() == 1);

            expectedDeviceCommunicationsForAllStrategies = new List<List<ExpectedDeviceCommunicationInfoV1>>();
            expectedDeviceCommunicationsForAllStrategies.Add(new ExpectedDeviceCommunicationInfoV1[] { null, new ExpectedDeviceCommunicationInfoV1(), new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan() } }.ToList());
            AssertTrue(expectedDeviceCommunicationsForAllStrategies.ComputeTotalCount() == 2);

            expectedDeviceCommunicationsForAllStrategies = new List<List<ExpectedDeviceCommunicationInfoV1>>();
            expectedDeviceCommunicationsForAllStrategies.Add(new ExpectedDeviceCommunicationInfoV1[] { new ExpectedDeviceCommunicationInfoV1(), new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd() } }.ToList());
            AssertTrue(expectedDeviceCommunicationsForAllStrategies.ComputeTotalCount() == 3);

            expectedDeviceCommunicationsForAllStrategies = new List<List<ExpectedDeviceCommunicationInfoV1>>();
            expectedDeviceCommunicationsForAllStrategies.Add(new ExpectedDeviceCommunicationInfoV1[] { new ExpectedDeviceCommunicationInfoV1(), new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd(), RandomisationInterval = 100 } }.ToList());
            AssertTrue(expectedDeviceCommunicationsForAllStrategies.ComputeTotalCount() == 4);

            expectedDeviceCommunicationsForAllStrategies = new List<List<ExpectedDeviceCommunicationInfoV1>>();
            expectedDeviceCommunicationsForAllStrategies.Add(new ExpectedDeviceCommunicationInfoV1[] { new ExpectedDeviceCommunicationInfoV1(), new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd(), RandomisationInterval = 100 } }.ToList());
            expectedDeviceCommunicationsForAllStrategies.Add(new ExpectedDeviceCommunicationInfoV1[] { new ExpectedDeviceCommunicationInfoV1(), new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd(), RandomisationInterval = 100 } }.ToList());
            AssertTrue(expectedDeviceCommunicationsForAllStrategies.ComputeTotalCount() == 8);

            expectedDeviceCommunicationsForAllStrategies = new List<List<ExpectedDeviceCommunicationInfoV1>>();
            expectedDeviceCommunicationsForAllStrategies.Add(new ExpectedDeviceCommunicationInfoV1[] { new ExpectedDeviceCommunicationInfoV1(), new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd(), RandomisationInterval = 100 } }.ToList());
            expectedDeviceCommunicationsForAllStrategies.Add(new ExpectedDeviceCommunicationInfoV1[] { new ExpectedDeviceCommunicationInfoV1(), new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd(), RandomisationInterval = 100 } }.ToList());
            expectedDeviceCommunicationsForAllStrategies.Add(new List<ExpectedDeviceCommunicationInfoV1>());
            AssertTrue(expectedDeviceCommunicationsForAllStrategies.ComputeTotalCount() == 8);

            expectedDeviceCommunicationsForAllStrategies = new List<List<ExpectedDeviceCommunicationInfoV1>>();
            expectedDeviceCommunicationsForAllStrategies.Add(new ExpectedDeviceCommunicationInfoV1[] { new ExpectedDeviceCommunicationInfoV1(), new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd(), RandomisationInterval = 100 } }.ToList());
            expectedDeviceCommunicationsForAllStrategies.Add(new ExpectedDeviceCommunicationInfoV1[] { new ExpectedDeviceCommunicationInfoV1(), new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd() }, new ExpectedDeviceCommunicationInfoV1() { WakeUpTime = new TimeSpan(), DayCode = DateTime.Today.PackDateyyyyMMdd(), RandomisationInterval = 100 } }.ToList());
            expectedDeviceCommunicationsForAllStrategies.Add(null);
            AssertTrue(expectedDeviceCommunicationsForAllStrategies.ComputeTotalCount() == 8);
        }

        [Fact]
        public void ComputeForElectricDevice()
        {
            var day = DateTime.Today;
           
            var items = ExpectedDeviceCommunicationInfoHelper.ComputeForElectricDevice(day, true);
            var expected = new List<List<ExpectedDeviceCommunicationInfoV1>>();
            expected.Add(new ExpectedDeviceCommunicationInfoV1[] { new ExpectedDeviceCommunicationInfoV1() { DayCode = day.PackDateyyyyMMdd() } }.ToList());

            AssertObjectsEqual(items, expected);

            items = ExpectedDeviceCommunicationInfoHelper.ComputeForElectricDevice(day, false);
            expected = new List<List<ExpectedDeviceCommunicationInfoV1>>();

            AssertObjectsEqual(items, expected);
        }
    }
}
