using DiskQueue;
using System.Collections.Concurrent;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Queues
{
    public class FileQueueTester : MdmParallelTester
    {
        private const int DefaultDelayOnReadMs = 100;
        private const int DefaultDelayOnWriteMs = 50;
        private const int DelayOnEmptyQueueMs = 10;

        [Fact(Skip = "Used to try DiskQueue")]
        public void TestWritersAndReaders()
        {
            int nFiles = 40;
            int exitAfterMs = 3000;
            ConcurrentQueue<string> log = new ConcurrentQueue<string>();

            var path = @"C:\Temp\proveDiskQueue\msgFilesQueue";

            using (IPersistentQueue queue = new PersistentQueue(path))
            {
                var writer1 = Task.Run(async () =>
                {
                    await WriteAll(nFiles, "Writer 1", queue);
                });

                var writer2 = Task.Run(async () =>
                {
                    await WriteAll(nFiles, "Writer 2", queue);
                });

                var reader1 = Task.Run(async () =>
                {
                    await ReadAll("Reader 1", queue, exitAfterMs, log);
                });

                var reader2 = Task.Run(async () =>
                {
                    await ReadAll("Reader 2", queue, exitAfterMs, log);
                });

                Task.WaitAll(writer1, writer2, reader1, reader2);

                var strLog = string.Join("\n", log);
            }
        }

        [Fact(Skip = "Used to try DiskQueue")]
        public void TestConcurrentSlowReader()
        {
            int nFiles = 50;
            int exitAfterMs = 1000;
            int delayReader1Ms = 300;
            int delayReader2Ms = 50;
            int delayWriterMs = 10;
            ConcurrentQueue<string> log = new ConcurrentQueue<string>();

            var path = @"C:\Temp\proveDiskQueue\msgFilesQueue";

            using (IPersistentQueue queue = new PersistentQueue(path))
            {
                var writer1 = Task.Run(async () =>
                {
                    await WriteAll(nFiles, "Writer 1", queue, delayWriterMs);
                });

                Task.WaitAll(writer1);

                var reader1 = Task.Run(async () =>
                {
                    await ReadAll("Reader 1", queue, exitAfterMs, log, delayReader1Ms);
                });

                var reader2 = Task.Run(async () =>
                {
                    await ReadAll("Reader 2", queue, exitAfterMs, log, delayReader2Ms);
                });

                Task.WaitAll(reader1, reader2);

                var strLog = string.Join("\n", log);
            }
        }

        private async Task WriteAll(int nFiles, string writerId, IPersistentQueue queue, int delayMs = DefaultDelayOnWriteMs)
        {
            for (int idx = 0; idx < nFiles; idx++)
            {
                await Task.Delay(delayMs);

                using (var session = queue.OpenSession())
                {
                    var content = $"msg from {writerId}: {idx}";
                    var bytesArr = Encoding.UTF8.GetBytes(content);
                    session.Enqueue(bytesArr);
                    session.Flush();
                }
            }
        }

        private async Task ReadAll(string readerId, IPersistentQueue queue, int exitAfterMs, ConcurrentQueue<string> log, int delayMs = DefaultDelayOnReadMs)
        {
            int elapsedMs = 0;
            int nMessage = 0;
            while (true)
            {
                if (elapsedMs > exitAfterMs)
                    break;

                var estimatedItems = queue.EstimatedCountOfItemsInQueue;
                log.Enqueue($"{readerId}: Estimated {estimatedItems} items");

                nMessage++;
                using (var session = queue.OpenSession())
                {
                    var data = session.Dequeue();
                    if (data == null)
                    {
                        await Task.Delay(DelayOnEmptyQueueMs);
                        elapsedMs += DelayOnEmptyQueueMs;
                        continue;
                    }

                    try
                    {
                        string content = Encoding.UTF8.GetString(data);
                        if (readerId == "Reader 1" && nMessage % 10 == 0)
                        {
                            log.Enqueue($"{readerId}: NOT DEQUEUED: {content}");
                            await Task.Delay(delayMs);
                        }
                        else
                        {
                            log.Enqueue($"{readerId}: {content}");

                            await Task.Delay(delayMs);

                            session.Flush();
                        }
                    }
                    catch (RetryException)
                    {
                        continue;
                    }
                    catch
                    {
                        session.Flush();
                    }
                }
            }
        }
    }
}