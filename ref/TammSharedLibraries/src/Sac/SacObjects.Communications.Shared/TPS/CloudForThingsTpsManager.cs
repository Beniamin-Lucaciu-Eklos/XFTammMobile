using SACObjects.Abstractions.Configuration.WebApi;
using SACObjects.Abstractions.Configuration.WebApi.WebApiClients;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Tps
{
    public class CloudForThingsTpsManager : TpsManager
    {
        public string NewBalanceBaseRoute;

        public TrnJsonWebApiHttpClientC4T trnWebApiClient
        {
            get
            {
                if (webApiManager == null)
                    return null;
                return (TrnJsonWebApiHttpClientC4T)webApiManager.TrnWebApiClient;
            }
        }


        public (double? balance, bool? VacationMode) GetNewBalance(string idtlt, double lastTotalizer, DateTime utcLastTotTimestamp, ValveStatus vs)
        {
            LoggerManager.Debug($"Asking C4T balance for meter {idtlt}");
            string meterRoute = $"{trnWebApiClient.BaseAddress}{NewBalanceBaseRoute}{idtlt}";

            int valveStatus = vs == ValveStatus.CONNECTED ? 1 : 0;
            uint timeStamp = EpochLibrary.Unix.FromDateTime(utcLastTotTimestamp);
            C4tPrepaymentWebApiParameters parameters = new C4tPrepaymentWebApiParameters(idtlt, lastTotalizer, timeStamp, valveStatus);

            ApiReplyOutcome<C4tPrepaymentWebApiResult> outcome = trnWebApiClient.PerformPostAsync<C4tPrepaymentWebApiParameters, C4tPrepaymentWebApiResult>(meterRoute, parameters).Result;

            C4tPrepaymentWebApiResult result = outcome.reply;

            if (result == null)
            {
                //Se servirà potrò deserializzare il Json contenente la struttura di errore 
                LoggerManager.Debug($"ID: {idtlt} received Error: {outcome.error}");
                LoggerManager.Warn($"Can't received C4T NewBalance and VacationMode for meter {idtlt}");
                return (null, null);
            }

            if (result.status == 0)
            {
                LoggerManager.Debug($"Received C4T NewBalance: {result.balance} and VacationMode: {result.vacation_mode} for meter {idtlt}");
                return (result.balance, result.vacation_mode);
            }

            LoggerManager.Warn($"Can't received C4T NewBalance and VacationMode for meter {idtlt} because of HttpResponseStatus:\"{outcome.error}\" C4T status:\"{GetErrorMessageFromCode(result.status)}\" C4T Message:\"{result.message}\"");
            return (null, null);
        }

        public (double? Balance, bool? VacationMode) GetNewBalanceFake(string idtlt, double lastTotalizer, DateTime utcLastTotTimestamp, ValveStatus vs)
        {
            int balance = 100;
            bool VacationMode = false;
            LoggerManager.Warn($"Dummy method returns ({balance} {VacationMode})");
            return (balance, VacationMode);
        }

        private string GetErrorMessageFromCode(int status)
        {
            switch (status)
            {
                case 0:
                    return "Success";

                case 404_001:
                    return "The meter id doesn’t exist";

                case 401_001:
                    return "Unauthorized Access";

                case 400_001:
                    return "Invalid reading";

                case 400_002:
                    return "Invalid valve status";

                default:
                    return $"status {status} unknown error";
            }
        }

        public override void SetWebApiManager(WebApiManager wam)
        {
            webApiManager = wam;
            webApiManager.setLoginRoute("");
            NewBalanceBaseRoute = wam.Routes;
        }

    }

    //public class C4tPrepaymentWebApiParameters
    //{
    //    public C4tPrepaymentWebApiParameters(string meterId, double reading, long reading_time, int valueStatus)
    //    {
    //        this.meterId = meterId;
    //        this.reading = reading;
    //        this.reading_time = reading_time;
    //        this.valueStatus = valueStatus;
    //    }

    //    public string meterId { get; set; }
    //    public double reading { get; set; }
    //    public long reading_time { get; set; }
    //    public int valueStatus { get; set; }
    //}

    public class C4tPrepaymentWebApiParameters
    {
        public double LastTotalizer { get; set; }

        //public DateTime LastTotalizerTimestamp { get; set; }
        public uint LastTotalizerTimestamp { get; set; }

        public string MeterId { get; set; }

        /// <summary>
        /// 0 - Close
        /// 1 - Open
        /// </summary>
        public int ValveStatus { get; set; }

        //public C4tPrepaymentWebApiParameters(string idtlt, double lastTotalizer, DateTime lastTotTimestamp, int valveStatus)
        public C4tPrepaymentWebApiParameters(string idtlt, double lastTotalizer, uint lastTotTimestamp, int valveStatus)
        {
            MeterId = idtlt;
            LastTotalizer = lastTotalizer;
            LastTotalizerTimestamp = lastTotTimestamp;
            ValveStatus = valveStatus;
        }
    }

    public class C4tPrepaymentWebApiResult
    {
        public int status;
        public string message;
        public double? balance;
        public bool? vacation_mode;

        public C4tPrepaymentWebApiResult(int status, string message, double? newBalance, bool vacationMode)
        {
            this.status = status;
            this.message = message;
            balance = newBalance;
            vacation_mode = vacationMode;
        }
    }
}
