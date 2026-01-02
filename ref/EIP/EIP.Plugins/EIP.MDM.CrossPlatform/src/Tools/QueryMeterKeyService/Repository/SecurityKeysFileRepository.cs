using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using TUFramework.Logging;

namespace QueryMeterKey.Repository
{
    public class SecurityKeysFileRepository : ISecurityKeysRepository
    {
        protected readonly string _repoFilePath;
        protected readonly List<MeterKey> _meterKeys;

        public SecurityKeysFileRepository()
        {
            _repoFilePath = ConfigurationSettings.AppSettings["RepoFilePath"];
            if (!File.Exists(_repoFilePath))
                throw new DirectoryNotFoundException($"SecurityKeysFileRepository: the specified keys file path {_repoFilePath} does not exist!");

            _meterKeys = new List<MeterKey>();

            File.ReadAllLines(_repoFilePath)
                .ToList()
                .Skip(1)
                .ToList()
                .ForEach(x =>
                {
                    var tmpMeterKey = x.Split(new char[] { ';' });
                    if (tmpMeterKey.Length != 3)
                        LoggerManager.Error($"SecurityKeysFileRepository: unable to read file row \"{x}\"");

                    _meterKeys.Add(new MeterKey()
                    {
                        Company = tmpMeterKey[0],
                        MeterSerial = tmpMeterKey[1],
                        EncryptedMeterSecurityKey = tmpMeterKey[2],
                    });
                });
        }

        public MeterKey Search(string meterSerial)
        {
            var key = _meterKeys
                .Where(x => x.MeterSerial.ToLower() == meterSerial.ToLower())
                .FirstOrDefault();

            return key;
        }
    }
}