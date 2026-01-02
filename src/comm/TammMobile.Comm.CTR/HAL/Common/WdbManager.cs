using System;
using System.IO;
using System.Configuration;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.PersistentStore.FileStore;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    public class WdbManager
    {
        private static readonly Lazy<WdbManager> _manager = new Lazy<WdbManager>(() => new WdbManager());

        public static WdbManager Instance { get { return _manager.Value; } }

        private WdbManager()
        {
        }

        private string BuildWorkingPathName()
        {
            return Path.Combine(CtrDeviceAdapter.WorkingFolder, "Wdb");
        }

        private void CreateWorkingPath(string workingPathName)
        {
            Directory.CreateDirectory(workingPathName);
        }

        private string BuildWorkingPathFileName(string workingPathName)
        {
            string workingFileName = string.Format("{0}.wdb", DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
            return Path.Combine(workingPathName, workingFileName);
        }

        private void CleanWorkingPath(string workingPath, string workingPathFileName)
        {
            IEnumerable<string> pathfileNames = Directory.GetFiles(workingPath).Where(x => x != workingPathFileName);
            foreach (string pathFileName in pathfileNames)
                File.Delete(pathFileName);
        }

        private byte ReadWorkingFile(string workingPathFileName)
        {
            using (FileStream fs = new FileStream(workingPathFileName, FileMode.OpenOrCreate, FileAccess.Read, FileShare.ReadWrite))
            {
                byte lastUsedWdb = (byte)fs.ReadByte();
                return lastUsedWdb;
            }
        }

        private void WriteWorkingFile(string workingPathFileName, byte lastUsedWdb)
        {
            File.WriteAllBytes(workingPathFileName, new byte[] { lastUsedWdb });
        }

        public byte GetNext()
        {
            string workingPathName = BuildWorkingPathName();
            string workingPathFileName = BuildWorkingPathFileName(workingPathName);

            CreateWorkingPath(workingPathName);
            CleanWorkingPath(workingPathName, workingPathFileName);

            byte lastUsedWdb = ReadWorkingFile(workingPathFileName);
            byte nextWdb = ++lastUsedWdb;
            WriteWorkingFile(workingPathFileName, nextWdb);
            return nextWdb;
        }
    }
}