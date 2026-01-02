using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMassiveOperations;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security
{
    public static class DeviceSecurityKeysV1HesTerranovaHelper
    {
        public static List<KeyValuePair<string, object>> EncryptDeviceSecurityFields(List<KeyValuePair<string, object>> file, ITrnTextEncryptor encryptor)
        {
            return SwMassiveOperationV1Encryptor.Encrypt(file, DeviceSecuritySensitiveFields(), encryptor);
        }

        public static List<KeyValuePair<string, string>> DecryptDeviceSecurityFields(List<KeyValuePair<string, string>> file, ITrnTextEncryptor encryptor)
        {
            return SwMassiveOperationV1Encryptor.Decrypt(file, DeviceSecuritySensitiveFields(), encryptor);
        }

        public static List<KeyValuePair<string, string>> HideDeviceSecurityFields(List<KeyValuePair<string, string>> file)
        {
            return SwMassiveOperationV1Encryptor.Hide(file, DeviceSecuritySensitiveFields());
        }

        public static DeviceSecurityKeysFileColumns MapDeviceSecurityKeysFileColumns(List<KeyValuePair<string, string>> file)
        {
            return new DeviceSecurityKeysFileColumns()
            {
                IDTLT = file.Selector((int)MdmDeviceSecurityKeysImportDataFileProperty.Idtlt),
                PROF = file.Selector((int)MdmDeviceSecurityKeysImportDataFileProperty.Prof),
                KEY_MANAGEMENT = file.Selector((int)MdmDeviceSecurityKeysImportDataFileProperty.KeyManagement),
                KEY_INSTALLER = file.Selector((int)MdmDeviceSecurityKeysImportDataFileProperty.KeyInstaller),
                KEY_NETWORK = file.Selector((int)MdmDeviceSecurityKeysImportDataFileProperty.KeyNetwork),
                KEY_GARANTE = file.Selector((int)MdmDeviceSecurityKeysImportDataFileProperty.KeyGarante),
                KEY_BROADCAST = file.Selector((int)MdmDeviceSecurityKeysImportDataFileProperty.KeyBroadcast),
                USN0 = file.Selector((int)MdmDeviceSecurityKeysImportDataFileProperty.Usn0),
                PSW0 = file.Selector((int)MdmDeviceSecurityKeysImportDataFileProperty.Psw0),
                USN1 = file.Selector((int)MdmDeviceSecurityKeysImportDataFileProperty.Usn1),
                PSW1 = file.Selector((int)MdmDeviceSecurityKeysImportDataFileProperty.Psw1),
            };
        }

        private static List<MdmDeviceSecurityKeysImportDataFileProperty> DeviceSecuritySensitiveFields()
        {
            var fields = new List<MdmDeviceSecurityKeysImportDataFileProperty>
            {
                MdmDeviceSecurityKeysImportDataFileProperty.KeyManagement,
                MdmDeviceSecurityKeysImportDataFileProperty.KeyInstaller,
                MdmDeviceSecurityKeysImportDataFileProperty.KeyNetwork,
                MdmDeviceSecurityKeysImportDataFileProperty.KeyGarante,
                MdmDeviceSecurityKeysImportDataFileProperty.KeyBroadcast,
                MdmDeviceSecurityKeysImportDataFileProperty.Psw0,
                MdmDeviceSecurityKeysImportDataFileProperty.Psw1
            };

            return fields;
        }
    }
}
