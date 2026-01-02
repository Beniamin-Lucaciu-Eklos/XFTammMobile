using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMassiveOperations;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    public class MassiveWorkForceDataReadingOrderHelperV1
    {
        public static List<KeyValuePair<string, object>> EncryptWorkForceDataReadingOrderFields(List<KeyValuePair<string, object>> file, ITrnTextEncryptor encryptor)
        {
            return SwMassiveOperationV1Encryptor.Encrypt(file, WorkForceDataReadingOrderSensitiveFields(), encryptor);
        }

        public static List<KeyValuePair<string, string>> DecryptWorkForceDataReadingOrderFields(List<KeyValuePair<string, string>> file, ITrnTextEncryptor encryptor)
        {
            return SwMassiveOperationV1Encryptor.Decrypt(file, WorkForceDataReadingOrderSensitiveFields(), encryptor);
        }

        public static List<KeyValuePair<string, string>> HideWorkForceDataReadingOrderFields(List<KeyValuePair<string, string>> file)
        {
            return SwMassiveOperationV1Encryptor.Hide(file, WorkForceDataReadingOrderSensitiveFields());
        }

        private static List<MdmWorkForceDataReadingOrderImportDataFileProperty> WorkForceDataReadingOrderSensitiveFields()
        {
            var fields = new List<MdmWorkForceDataReadingOrderImportDataFileProperty>
            {
                MdmWorkForceDataReadingOrderImportDataFileProperty.DeviceSecurityKey,
            };

            return fields;
        }
    }
}