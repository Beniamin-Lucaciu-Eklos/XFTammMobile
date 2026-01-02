using Newtonsoft.Json;
using QueryMeterKey.Model;
using QueryMeterKey.Service;
using System;
using TUFramework.Logging;

namespace QueryMeterKey
{
    public class QueryMeterKeyPortTypeService : IQueryMeterKeyPortTypeService
    {
        public queryMeterKeyResponse1 queryMeterKey(queryMeterKeyRequest1 request)
        {
            queryMeterKeyResponse1 response = null;

            try
            {
                LoggerManager.Info($"Request: queryMeterKey:{JsonConvert.SerializeObject(request)}");
                var service = new SecurityKeysService();
                response = service.SearchForInstallerKey(request.queryMeterKeyRequest);
            }
            catch (Exception ex)
            {
                response = new queryMeterKeyResponse1()
                {
                    queryMeterKeyResponse = new queryMeterKeyResponse()
                    {
                        replyId = request.queryMeterKeyRequest.requestId,
                        errorCode = "2",
                        errorReason = ex.Message,
                        result = queryMeterKeyResponseResult.ERROR
                    }
                };
            }

            LoggerManager.Info($"Response: queryMeterKeyResponse:{JsonConvert.SerializeObject(response)}");
            return response;
        }
    }
}
