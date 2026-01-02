using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Tap
{
    public partial class TapTester : Tester
    {
        [Fact]
        public async Task CompletedTaskAsync()
        {
            using (var task = new TrnTask(nameof(CompletedTaskAsync),
                                            x => Task.FromResult(new TrnTaskOutcome<bool>(true)),
                                            TimeSpan.FromSeconds(2),
                                            null,
                                            CancellationToken.None,
                                            Application.Logger))
            {
                var sw = Stopwatch.StartNew();

                await task.RunOnThreadPoolAsync();

                Assert.False(task.IsCancellationRequested);
                Assert.False(task.IsTimeout);
                Assert.True(task.IsCompleted);
            }
        }

        [Fact(Skip = "To be completed")]
        public async Task TaskTimeoutAsync()
        {
            await Task.Run(async () =>
            {
                var tsTimeout = TimeSpan.FromSeconds(5);

                using (var task = new TrnTask(nameof(TaskTimeoutAsync), async x =>
                {
                    await Task.Delay(tsTimeout.Add(TimeSpan.FromSeconds(30)));
                    return new TrnTaskOutcome<bool>(true);
                }, tsTimeout, null, CancellationToken.None, Application.Logger))
                {
                    await task.RunOnThreadPoolAsync();
                    Assert.False(task.IsCancellationRequested);
                    Assert.True(task.IsTimeout);
                }
            });
        }

        [Fact]
        public async Task TaskCancellationAsync()
        {
            using (var task = new TrnTask(nameof(TaskCancellationAsync), async x =>
            {
                await Task.Delay(3000);
                return new TrnTaskOutcome<bool>(true);
            }, TimeSpan.FromSeconds(2), null, CancellationToken.None, Application.Logger))
            {
                _ = Task.Run(async () =>
                {
                    await Task.Delay(500);
                    await task.CancelAsync();
                });

                await task.RunOnThreadPoolAsync();

                Assert.False(task.IsCancellationRequested);
                Assert.False(task.IsTimeout);
            }
        }
    }
}