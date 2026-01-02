using QueryMeterKey.Model;
using QueryMeterKey.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QueryMeterKey.Service
{
    public class SecurityKeysService
    {
        private readonly ISecurityKeysRepository _repository;

        public SecurityKeysService()
        {
            _repository = new SecurityKeysFileRepository();
        }

        public queryMeterKeyResponse1 SearchForInstallerKey(queryMeterKeyRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.requestId))
                    throw new Exception("Request is null");

                if (string.IsNullOrWhiteSpace(request.meterSerialNumber))
                    throw new Exception("$Meter Serial Number is null");

                var meterKey = _repository.Search(request.meterSerialNumber);

                if (meterKey == null || string.IsNullOrWhiteSpace(meterKey.EncryptedMeterSecurityKey))
                    throw new Exception("Key not found");

                return new queryMeterKeyResponse1()
                {
                    queryMeterKeyResponse = new queryMeterKeyResponse()
                    {
                        replyId = request.requestId,
                        company = request.company,
                        encryptedMeterSecurityKey2 = meterKey.EncryptedMeterSecurityKey,
                        result = queryMeterKeyResponseResult.OK,
                    }
                };
            }
            catch(Exception ex)
            {
                return new queryMeterKeyResponse1()
                {
                    queryMeterKeyResponse = new queryMeterKeyResponse()
                    {
                        replyId = request?.requestId ?? Guid.NewGuid().ToString(),
                        company = request?.company,
                        result = queryMeterKeyResponseResult.FAILED,
                        errorCode = "1",
                        errorReason = ex.Message
                    }
                };
            }
        }
    }
}