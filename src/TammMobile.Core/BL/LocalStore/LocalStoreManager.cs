using System;
using System.IO;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.BL.LocalStore
{
    public abstract class LocalStoreManager
    {
        protected static readonly string InfoFileName = "RETIAMMInfo.txt";
        protected string _storeRootPath;
        protected readonly ITrnLogger _logger;

        public LocalStoreManager(string storeRootPath, ITrnLogger logger)
        {
            _storeRootPath = storeRootPath;
            _logger = logger;
        }

        public virtual bool ExistsFile(string idn, DeviceModelKind modelKind, string fileName)
        {
            string pathFileName = BuildStorePathFileName(idn, modelKind, fileName);
            return File.Exists(pathFileName);
        }

        public virtual string AcquireFile(string idn, DeviceModelKind modelKind, string fileName, byte[] fileContent)
        {
            try
            {
                string destinationPath = EnsureStorePath(idn, modelKind);
                string pathFileName = Path.Combine(destinationPath, fileName);
                File.WriteAllBytes(pathFileName, fileContent);

                UpdateInfoFile(destinationPath, pathFileName);
                return pathFileName;
            }
            catch (Exception ex)
            {
                _logger.WriteError(ex);
                throw;
            }
        }

        public virtual string AcquireFile(string idn, DeviceModelKind modelKind, string sourcePathFileName)
        {
            try
            {
                string destinationPath = EnsureStorePath(idn, modelKind);
                string pathFileName = CopyFile(sourcePathFileName, destinationPath);
                UpdateInfoFile(destinationPath, pathFileName);
                return pathFileName;
            }
            catch (Exception ex)
            {
                _logger.WriteError(ex);
                throw;
            }
        }

        protected virtual string EnsureStorePath(string idn, DeviceModelKind modelKind)
        {
            string path = BuildStorePath(idn, modelKind);
            Directory.CreateDirectory(path);
            return path;
        }

        public virtual string BuildStorePathFileName(string idn, DeviceModelKind modelKind, string fileName)
        {
            string path = BuildStorePath(idn, modelKind);
            string pathFileName = Path.Combine(path, fileName);
            return pathFileName;
        }

        public virtual string BuildStorePath(string idn, DeviceModelKind modelKind)
        {
            string cleanIdn = !idn.IsNullOrWhiteSpace() ? idn.Trim() : null;
            string path = !cleanIdn.IsNullOrWhiteSpace() ? Path.Combine(_storeRootPath, cleanIdn, modelKind.ToString()) : Path.Combine(_storeRootPath, modelKind.ToString());
            return path;
        }

        protected virtual string CopyFile(string sourcePathFileName, string destinationFolder)
        {
            string destinationPathFileName = Path.Combine(destinationFolder, Path.GetFileName(sourcePathFileName));
            File.Copy(sourcePathFileName, destinationPathFileName, true);
            return destinationPathFileName;
        }

        public virtual string GetPredefinedFileName(string idn, DeviceModelKind modelKind)
        {
            try
            {
                string folder = BuildStorePath(idn, modelKind);
                string infoFilePath = Path.Combine(folder, InfoFileName);
                string content = null;

                if (File.Exists(infoFilePath))
                    content = File.ReadAllText(infoFilePath);

                return content;
            }
            catch (Exception ex)
            {
                _logger.WriteError(ex);
                throw;
            }
        }

        protected virtual void UpdateInfoFile(string path, string content)
        {
            string infoPathFileName = Path.Combine(path, InfoFileName);
            string folder = Path.GetDirectoryName(infoPathFileName);

            Directory.CreateDirectory(folder);
            if (File.Exists(infoPathFileName))
                File.SetAttributes(infoPathFileName, File.GetAttributes(infoPathFileName) & ~FileAttributes.Hidden);

            File.WriteAllText(infoPathFileName, content);
            File.SetAttributes(infoPathFileName, File.GetAttributes(infoPathFileName) | FileAttributes.Hidden);
        }
    }
}
