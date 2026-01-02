using System;
using System.IO;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Queueing
{
    public class QueuesFileStorageV1Repository : MdmV1Repository<IMdmUnitOfWork>, IQueuesFileStorageV1Repository
    {
        public const string MessageFileExtension = ".qmsg";
        public const string InErrorMessageFileExtension = ".qerr";
        public const string RejectedFolderName = "Rejected";

        public string GetNormalizedQueuePath(string workingPath, string queueName)
        {
            string normalized = Path.Combine(workingPath, queueName.NormalizeFileName());
            return normalized;
        }

        public string CreateMessageFile(string queuePath, string content)
        {
            try
            {
                EnsureQueuePath(queuePath);

                string fileName = BuildUniqueMessageFileName();
                string pathFileName = Path.Combine(queuePath, fileName);

                File.WriteAllText(pathFileName, content);

                return fileName;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ConsumeMessageFiles(string queuePath, string queueName, ConsumeTextMessageV1 consumeMessage, CancellationToken cancellationToken)
        {
            try
            {
                EnsureQueuePath(queuePath);
                EnsureQueuePath(Path.Combine(queuePath, RejectedFolderName));

                var fileNames = Directory.GetFiles(queuePath, $"*{MessageFileExtension}");

                foreach (var fileName in fileNames)
                {
                    if (cancellationToken.IsCancellationRequested)
                        return;

                    ProcessFile(fileName, queueName, consumeMessage);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //nothing to do here
            }
        }

        private void MoveToRejectedFolder(string pathFileName)
        {
            if (pathFileName == null)
                return;

            var filePath = Path.GetDirectoryName(pathFileName);
            var fileName = $"{Path.GetFileNameWithoutExtension(pathFileName)}{InErrorMessageFileExtension}";
            var errorPathFileName = Path.Combine(filePath, RejectedFolderName, fileName);
            try
            {
                File.Move(pathFileName, errorPathFileName);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot move rejected {pathFileName} to: {errorPathFileName}");
                //nothing to do here
            }
        }

        public void DeleteQueueFileStorage(string queuePath)
        {
            if (Directory.Exists(queuePath))
                Directory.Delete(queuePath, recursive: true);
        }

        private void ProcessFile(string pathFileName, string queueName, ConsumeTextMessageV1 consumeMessage)
        {
            QueueMessageConsumeResult result;

            try
            {
                string content = null;

                using (var stream = File.Open(pathFileName, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    using (var reader = new StreamReader(stream))
                    {
                        content = reader.ReadToEnd();
                    }
                }

                result = consumeMessage
                (
                    new QueueTextMessageV1()
                    {
                        QueueName = queueName,
                        Value = content
                    }
                );
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteTrace(ex);
                result = QueueMessageConsumeResult.Rejected;
            }

            try
            {
                switch (result)
                {
                    case QueueMessageConsumeResult.Rejected:
                        MoveToRejectedFolder(pathFileName);
                        break;

                    case QueueMessageConsumeResult.Consumed:
                        File.Delete(pathFileName);
                        break;

                    case QueueMessageConsumeResult.Rescheduled:
                        break;
                };
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteTrace(ex);
                //nothing to do here
            }
        }

        private void EnsureQueuePath(string queuePath)
        {
            Directory.CreateDirectory(queuePath);
        }

        private string BuildUniqueMessageFileName()
        {
            return MessageFileExtension.BuildUniqueFileName();
        }
    }
}