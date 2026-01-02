using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    public partial class ProcessingMarkerTester : MdmParallelTester
    {
        [Fact]
        public void RandomNumbersMustBeUnique()
        {
            var context = TestContext;

            IMdmMassiveProcessingMarker marker = context.Application.Container.Resolve<IMdmMassiveProcessingMarker>();

            using (BlockingCollection<(int, string, DateTime)> knownPtags = new BlockingCollection<(int, string, DateTime)>())
            {
                int numbersToBeTestCount = marker.MaxValue - marker.MinValue;
                int tasksCount = numbersToBeTestCount > 10 ? 10 : numbersToBeTestCount;
                int taskCyclesCount = numbersToBeTestCount / tasksCount;
                int remainder = numbersToBeTestCount % tasksCount;

                Action<int> addTags = cycles =>
                {
                    if (cycles == 0)
                        return;

                    using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
                    {
                        var service = BuildCommandService(uow, null, null);

                        int threadId = System.Threading.Thread.CurrentThread.ManagedThreadId;

                        for (int i = 0; i < cycles; i++)
                        {
                            knownPtags.Add((threadId, service.GetNewProcessingMarker(), DateTime.Now));
                            Debug.WriteLine($"{knownPtags.Last()}");
                        }
                    }
                };

                Parallel.For(0, tasksCount, x => addTags(taskCyclesCount));
                addTags(remainder);

                int expected = knownPtags.Count();
                int found = knownPtags.Select(x => x.Item2).Distinct().Count();
                AssertTrue(expected == found, $"Expected {expected} Found {found}");
            }
        }
    }
}
