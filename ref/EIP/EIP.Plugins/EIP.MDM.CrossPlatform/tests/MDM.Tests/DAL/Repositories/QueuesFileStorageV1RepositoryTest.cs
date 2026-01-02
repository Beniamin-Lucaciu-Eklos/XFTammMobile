using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Queueing;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class QueuesFileStorageV1RepositoryTest : MdmParallelTester
    {
        [Fact]
        public async Task TestRejectOnGenericErrorAsync()
        {
            using var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext);

            IQueuesFileStorageV1Repository repoFileQueues = new QueuesFileStorageV1Repository() { UnitOfWork = uow };

            string queueName = "jms/foreign/EnterRROOutputQueue";
            string queuePath = repoFileQueues.GetNormalizedQueuePath(uow.Context.Application.StorageInfo.TemporaryPath.FullPath, queueName);
            string queueRejectedPath = Path.Combine(queuePath, QueuesFileStorageV1Repository.RejectedFolderName);

            CreateMessageFiles(queuePath, repoFileQueues, 2);

            if (Directory.Exists(queueRejectedPath))
                Directory.Delete(queueRejectedPath, recursive: true);

            using CancellationTokenSource ctsLock = new CancellationTokenSource();

            ManualResetEventSlim mreLocked = new ManualResetEventSlim(false);

            Task tskLock = LockFileInDirectoryAsync(queuePath, ctsLock.Token, mreLocked, false);

            int processedFiles = 0;
            ConsumeTextMessageV1 consumeDelegate = message =>
            {
                processedFiles++;
                return QueueMessageConsumeResult.Consumed;
            };

            await mreLocked.WaitOneAsync(CancellationToken.None);

            repoFileQueues.ConsumeMessageFiles(queuePath, queueName, consumeDelegate, CancellationToken.None);

            // the first message was not processed because of the locked file
            Assert.Equal(1, processedFiles);

            // rejected file should be moved in the corresponding folder but the file was locked
            // so the move was not possible
            Assert.True(Directory.GetFiles(queuePath).Length == 1);

            // unlock the file and retry consuming the messages
            ctsLock.Cancel();
            await tskLock;

            processedFiles = 0;

            repoFileQueues.ConsumeMessageFiles(queuePath, queueName, consumeDelegate, CancellationToken.None);

            Assert.Equal(1, processedFiles);
            Assert.True(Directory.GetFiles(queuePath).Length == 0);
            Assert.True(Directory.GetFiles(queueRejectedPath).Length == 0);

            CleanupMessageFolder(queuePath);
        }

        [Fact]
        public void TestRejectOnConsumeError()
        {
            var testData = Enumerable.Repeat(QueueMessageConsumeResult.Rescheduled, 30)
                            .Concat(Enumerable.Repeat(QueueMessageConsumeResult.Rejected, 40))
                            .Concat(Enumerable.Repeat(QueueMessageConsumeResult.Consumed, 50))
                            .Cast<int>()
                            .OrderBy(x => TrnRandom.Next())
                            .Cast<QueueMessageConsumeResult>()
                            .ToList();

            using var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext);

            IQueuesFileStorageV1Repository repoFileQueues = new QueuesFileStorageV1Repository() { UnitOfWork = uow };

            string queueName = "jms/foreign/EnterRROOutputQueue";
            string queuePath = repoFileQueues.GetNormalizedQueuePath(uow.Context.Application.StorageInfo.TemporaryPath.FullPath, queueName);
            string queueRejectedPath = Path.Combine(queuePath, QueuesFileStorageV1Repository.RejectedFolderName);

            int processedCount = 0;
            ConsumeTextMessageV1 consumeDelegate = message => testData[processedCount++];

            CreateMessageFiles(queuePath, repoFileQueues, testData.Count);

            repoFileQueues.ConsumeMessageFiles(queuePath, queueName, consumeDelegate, CancellationToken.None);

            int expectedProcessedCount = testData.Count;
            int expectedRescheduledCount = testData.Count(x => x == QueueMessageConsumeResult.Rescheduled);
            int expectedRejectedCount = testData.Count(x => x == QueueMessageConsumeResult.Rejected);
            int expectedConsumedCount = testData.Count(x => x == QueueMessageConsumeResult.Consumed);

            Assert.Equal(expectedProcessedCount, processedCount);
            Assert.Equal(expectedRescheduledCount, Directory.GetFiles(queuePath).Length);
            Assert.Equal(expectedRejectedCount, Directory.GetFiles(queueRejectedPath).Length);
            Assert.Equal(expectedConsumedCount, expectedProcessedCount - expectedRescheduledCount - expectedRejectedCount);

            CleanupMessageFolder(queuePath);
        }

        [Fact]
        public void TestRemoveOnSuccess()
        {
            using var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext);

            IQueuesFileStorageV1Repository repoFileQueues = new QueuesFileStorageV1Repository() { UnitOfWork = uow };

            string queueName = "jms/foreign/EnterRROOutputQueue";
            string queuePath = repoFileQueues.GetNormalizedQueuePath(uow.Context.Application.StorageInfo.TemporaryPath.FullPath, queueName);

            int processedFiles = 0;

            ConsumeTextMessageV1 consumeDelegate = message =>
            {
                processedFiles++;
                return QueueMessageConsumeResult.Consumed;
            };

            CreateMessageFiles(queuePath, repoFileQueues, 2);

            repoFileQueues.ConsumeMessageFiles(queuePath, queueName, consumeDelegate, CancellationToken.None);

            Assert.True(Directory.GetFiles(queuePath).Length == 0);
            Assert.Equal(2, processedFiles);

            CleanupMessageFolder(queuePath);
        }

        [Fact]
        public void TestFilterFileTypes()
        {
            using var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext);

            IQueuesFileStorageV1Repository repoFileQueues = new QueuesFileStorageV1Repository() { UnitOfWork = uow };

            string queueName = "jms/foreign/EnterRROOutputQueue";
            string queuePath = repoFileQueues.GetNormalizedQueuePath(uow.Context.Application.StorageInfo.TemporaryPath.FullPath, queueName);

            int processedFiles = 0;

            ConsumeTextMessageV1 consumeDelegate = message =>
            {
                processedFiles++;
                return QueueMessageConsumeResult.Consumed;
            };

            // Create 1 .qmsg file and 1 not recognized file
            var unrecognizedExtension = ".qxyz";
            CreateMessageFiles(queuePath, repoFileQueues, 2);
            var files = Directory.GetFiles(queuePath);
            Assert.Equal(2, files.Length);

            // rename to unrecognizedExtension
            var unrecognizedFile = files[1];
            var filePath = Path.GetDirectoryName(unrecognizedFile);
            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(unrecognizedFile);
            File.Move(unrecognizedFile, Path.Combine(filePath, $"{fileNameWithoutExtension}{unrecognizedExtension}"));

            repoFileQueues.ConsumeMessageFiles(queuePath, queueName, consumeDelegate, CancellationToken.None);

            Assert.True(Directory.GetFiles(queuePath).Length == 1);
            Assert.Equal(1, processedFiles);

            CleanupMessageFolder(queuePath);
        }

        private void CreateMessageFiles(string queuePath, IQueuesFileStorageV1Repository repoQueues, int nFiles = 10)
        {
            repoQueues.DeleteQueueFileStorage(queuePath);

            var content = @"<?xml version =""1.0"" encoding=""utf-8""?><enterRroResponseListEnterRroResponse xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" d1p1:replyId=""a092b36f-8f9e-48bb-8359-431c31e172ea"" d1p1:itemId=""02"" d1p1:result=""OK"" xmlns:d1p1=""http://twobeat.enel.com/enterrro/types/1.0"" />";

            for (int i = 0; i < nFiles; i++)
            {
                repoQueues.CreateMessageFile(queuePath, content);
            }
        }

        private void CleanupMessageFolder(string queuePath)
        {
            Directory.Delete(queuePath, recursive: true);
        }

        private Task LockFileInDirectoryAsync(string path, CancellationToken ctLock, ManualResetEventSlim mreLocked, bool lastFile = true)
        {
            string filename = lastFile ? Directory.GetFiles(path).LastOrDefault() : Directory.GetFiles(path).FirstOrDefault();

            return Task.Run(async () =>
            {
                try
                {
                    using (var stream = File.Open(filename, FileMode.Open, FileAccess.Write, FileShare.None))
                    {
                        mreLocked.Set();
                        await Task.Delay(Timeout.Infinite, ctLock);
                    };
                }
                catch
                {
                }
                finally
                {
                    mreLocked.Reset();
                }
            });
        }
    }
}
