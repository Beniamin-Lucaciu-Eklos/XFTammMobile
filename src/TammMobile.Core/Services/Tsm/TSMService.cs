using Microsoft.Extensions.DependencyInjection;
using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Services.Tsm
{
    public interface ITsmService : ITMService
    {
        string GetDeviceId();
        string GetActivationId();
        bool IsLicenseActivated { get; }
        bool HasLicenseActivationFile { get; }
        void ActivateLicense(byte[] activationKey);
        Task DeleteLicenseActivationDataAsync(CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(ITsmService), Lifetime = ServiceLifetime.Transient)]
    public class TsmService : TMService, ITsmService
    {

        private static readonly byte[] Key = new byte[]
        {
            0x10, 0xd3, 0x73, 0xc2, 0xf6, 0xca, 0xe0, 0xdf, 0x37, 0x6d, 0x6b, 0xb9, 0x75, 0xab, 0x11, 0x98,
            0xaf, 0x2e, 0x7b, 0xb1, 0xce, 0x5a, 0xe0, 0x65, 0x55, 0x19, 0xb0, 0x74, 0x19, 0x6a, 0xf7, 0xd3,
            0x3e, 0x01, 0x6b, 0xaf, 0xb4, 0xa8, 0x72, 0x0b, 0xe8, 0xa3, 0xd0, 0x75, 0x22, 0x99, 0x1e, 0xfd,
            0x1b, 0xf2, 0xc4, 0xa6, 0x29, 0x47, 0xb6, 0x82, 0xfb, 0x29, 0x79, 0xf5, 0xaa, 0x19, 0x0c, 0x62,
            0x8a, 0x1e, 0x9b, 0xf5, 0x82, 0xe6, 0x91, 0x42, 0x25, 0x19, 0xcc, 0xdf, 0xbf, 0x16, 0x8f, 0xb2,
            0x11, 0x48, 0x74, 0x8c, 0x1a, 0x3f, 0x5b, 0x43, 0x12, 0xe3, 0x12, 0x5f, 0xd6, 0x2b, 0x27, 0xdb,
            0xad, 0xc0, 0x84, 0x56, 0xd4, 0x34, 0x99, 0xa6, 0x5a, 0x84, 0x48, 0xa2, 0x9c, 0x95, 0x85, 0x02,
            0x83, 0x0c, 0x94, 0xc5, 0x1e, 0x56, 0xc7, 0xa3, 0x4c, 0x74, 0x50, 0xd8, 0xa5, 0xc0, 0x5b, 0x82
        };

        public string GetDeviceId()
        {
            try
            {
                using (MD5 md5Hash = MD5.Create())
                {
                    byte[] systemID = global::Tsm.Tsm.DeviceId;
                    var s = systemID.ToHexString();
                    Console.WriteLine(s);
                    int lenSystemID = Buffer.ByteLength(systemID);
                    int lenKey = Buffer.ByteLength(Key);

                    byte[] dataForHash = new byte[lenSystemID + lenKey];
                    Buffer.BlockCopy(systemID, 0, dataForHash, 0, lenSystemID);
                    Buffer.BlockCopy(Key, 0, dataForHash, lenSystemID, lenKey);
                    byte[] hash = md5Hash.ComputeHash(dataForHash);

                    byte[] nodeID = new byte[lenSystemID + Buffer.ByteLength(hash)];
                    Buffer.BlockCopy(systemID, 0, nodeID, 0, lenSystemID);
                    Buffer.BlockCopy(hash, 0, nodeID, lenSystemID, Buffer.ByteLength(hash));

                    return nodeID.ToHexString();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw new LicenseException();
            }
        }

        public string GetActivationId()
        {
            try
            {
                return global::Tsm.Tsm.ActivationId.ToHexString();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return null;
            }
        }

        public bool IsLicenseActivated
        {
            get
            {
                try
                {
                    return global::Tsm.Tsm.IsActivated;
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    return false;
                }
            }
        }

        public bool HasLicenseActivationFile
        {
            get
            {
                try
                {
                    return global::Tsm.Tsm.HasActivationFile;
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    return false;
                }
            }
        }

        public void ActivateLicense(byte[] activationKey)
        {
            try
            {
                if (HasLicenseActivationFile)
                    return;

                global::Tsm.Tsm.SaveActivationData(global::Tsm.Tsm.ActivationMode.HandheldTerminalClient, activationKey);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw new LicenseException();
            }
        }

        public async Task DeleteLicenseActivationDataAsync(CancellationToken cancellationToken)
        {
            try
            {
                await Task.Run(() =>
                {
                    try
                    {
                        global::Tsm.Tsm.DeleteActivationData();
                    }
                    catch (Exception ex)
                    {
                        _ = ex;
                    }
                }, cancellationToken)
                .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw new LicenseException();
            }
        }
    }
}