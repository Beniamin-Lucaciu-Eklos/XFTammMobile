using SACObjects.Abstractions.Configuration.WebApi;
using SACObjects.Abstractions.Configuration.WebApi.WebApiClients;
using System;
using System.Net;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Tps
{
    public class TerranovaTpsManager : TpsManager
    {
        public override void SetWebApiManager(WebApiManager wam)
        {
            webApiManager = wam;
            webApiManager.setLoginRoute("api/mdm/v1/auth/applicationlogin");
        }

        private string newBalanceRoute = "api/pms/v1/balance";


        public TrnJsonHttpClientSAC trnWebApiClient
        {
            get
            {
                if (webApiManager == null)
                    return null;
                return webApiManager.TrnWebApiClient;
            }
        }


        private TpsPrepaymentWebApiResult GetPrepaymentDataFromTPSWebApi(TpsPrepaymentWebApiParameters parameters, TpsPrepaymentWebApiResult getResult, bool retry)
        {
            LoggerManager.Debug("Asking TPS for balance");
            var result = trnWebApiClient.PerformPostAsync<TpsPrepaymentWebApiParameters, TpsPrepaymentWebApiResult>(newBalanceRoute, parameters, CancellationToken.None).Result;
            if (!result.IsSuccess)
            {
                if (result.ErrorOutcome != null)
                {
                    LoggerManager.Debug($"Error: Code:{result.ErrorOutcome.Data.ErrorCode}  Message:{result.ErrorOutcome.Data.ErrorMessage}");
                    return null;
                    //return new TpsPrepaymentWebApiResult()
                    //{
                    //    Idtlt = parameters.Idtlt,
                    //    LastTotalizer = 0,
                    //    LastTotalizerTimestamp = DateTime.MinValue,
                    //    Payment = PaymentType.Volume
                    //};
                }
                if (result.Response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    LoggerManager.Debug("Error: not authorized, request new Token");
                    if (retry && webApiManager.tokenManagement(true))
                    {
                        LoggerManager.Debug("Token is valide, retry to send LET");
                        return GetPrepaymentDataFromTPSWebApi(parameters, getResult, false);
                    }
                }
            }
            if ((result.Outcome != null) && (result.Outcome.Info.Status == TrnDataOutcomeStatus.Success))
            {
                return (TpsPrepaymentWebApiResult)result.Outcome.Data;
            }
            return null;
        }


        //Attenzione!! Questo metodo è chiamato nella libreria esterna di Shanghai Fiorentini.
        //Ma nel frattempo è un po' cambiato. Ha cambiato nome e non è più statico.
        //Il vecchio nome era "getNewBalance"
        public double? GetNewBalance(string idtlt, double lastTotalizer, DateTime lastTotTimestamp)
        {
            if (!IsConfigured)
            {
                LoggerManager.Warn($"TPS not configured");
                return null;
            }

            TpsPrepaymentWebApiParameters parameters = new TpsPrepaymentWebApiParameters(idtlt, lastTotalizer, lastTotTimestamp, PaymentType.Credit);
            TpsPrepaymentWebApiResult tpsResult = null;

            if (webApiManager.IsMissingToken)
                webApiManager.tokenManagement(true);

            tpsResult = GetPrepaymentDataFromTPSWebApi(parameters, tpsResult, true);
            double? newBalance = null;
            if (tpsResult == null)
            {
                LoggerManager.Debug($"Missing balance from TPS");
                return newBalance;
            }

            if (tpsResult.NewBalance.HasValue)
                LoggerManager.Debug($"tpsResult.Outcome: {tpsResult.Outcome} tpsResult.NewBalance: {tpsResult.NewBalance}");
            else
                LoggerManager.Debug($"tpsResult.Outcome: {tpsResult.Outcome} tpsResult.NewBalance.HasValue: {tpsResult.NewBalance.HasValue}");

            if ((tpsResult.Outcome != OutcomeHes.OK) || (!tpsResult.NewBalance.HasValue))
            {
                LoggerManager.Debug($"Received invalid balance from TPS");
                return newBalance;
            }

            newBalance = (double?)tpsResult.NewBalance;
            LoggerManager.Debug($"Received new balance {newBalance.Value} from TPS");
            return newBalance;
        }

        public (double? balance, double? totalizer) GetNewThresholds(string idtlt, double lastTotalizer, DateTime lastTotTimestamp)
        {
            if (!IsConfigured)
            {
                LoggerManager.Warn($"TPS not configured");
                return (null, null);
            }

            TpsPrepaymentWebApiParameters parameters = new TpsPrepaymentWebApiParameters(idtlt, lastTotalizer, lastTotTimestamp, PaymentType.Credit);
            TpsPrepaymentWebApiResult tpsResult = null;

            if (webApiManager.IsMissingToken)
                webApiManager.tokenManagement(true);

            tpsResult = GetPrepaymentDataFromTPSWebApi(parameters, tpsResult, true);
            if (tpsResult == null)
            {
                LoggerManager.Debug($"Missing balance from TPS");
                return (null, null);
            }

            LoggerManager.Debug($"tpsResult.Outcome: {tpsResult.Outcome} tpsResult.NewBalance: {tpsResult.NewBalance} tpsResult.NewClosingTotalizer: {tpsResult.NewClosingTotalizer}");

            if ((tpsResult.Outcome != OutcomeHes.OK) || (!tpsResult.NewBalance.HasValue))
            {
                LoggerManager.Debug($"Received invalid balance from TPS");
                return (null, null);
            }

            LoggerManager.Debug($"Received new balance: {tpsResult.NewBalance.Value} and new threshold {tpsResult.NewClosingTotalizer} from TPS");
            return ((double?)tpsResult.NewBalance, (double?)tpsResult.NewClosingTotalizer);
        }
    }


    //Questa classe e la classe TpsPrepaymentWebApiResult sono uguali a quelle usate nel TPS.
    //Anche il fatto che una derivi dall'altra qui non serve, anzi può essere fuorviante, ma
    //è stato fatto per mantenere l'analogia con le classi usate nel TPS.
    public class TpsPrepaymentWebApiParameters
    {
        public Decimal LastTotalizer { get; set; }

        public DateTime LastTotalizerTimestamp { get; set; }

        public string Idtlt { get; set; }

        public PaymentType Payment { get; set; }

        public TpsPrepaymentWebApiParameters(string idtlt, double lastTotalizer, DateTime lastTotTimestamp, PaymentType prepaymentType)
        {
            Idtlt = idtlt;
            LastTotalizer = (Decimal)lastTotalizer;
            LastTotalizerTimestamp = lastTotTimestamp;
            Payment = prepaymentType;
        }

    }

    //Questa classe e la classe TpsPrepaymentWebApiParameters sono uguali a quelle usate nel TPS.
    //Anche il fatto che una derivi dall'altra qui non serve, anzi pul essere fuorviante, ma
    //è stato fatto per mantenere l'analogia con le classi usate nel TPS.
    public class TpsPrepaymentWebApiResult : TpsPrepaymentWebApiParameters
    {
        public Decimal? NewBalance;
        public Decimal? NewClosingTotalizer;
        public OutcomeHes Outcome { get; set; }


        public TpsPrepaymentWebApiResult() : base(string.Empty, 0, DateTime.MinValue, PaymentType.Volume)
        {
        }
    }

    public enum OutcomeHes
    {
        OK,
        ErrorAndCloseMeter,
        ErrorWithoutCloseMeter
    }
}
