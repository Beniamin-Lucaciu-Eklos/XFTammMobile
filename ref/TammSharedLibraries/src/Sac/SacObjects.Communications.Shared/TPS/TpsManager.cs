using SACObjects.Abstractions.Configuration.WebApi;
using System;

namespace SACObjects.Communications.Tps
{
    public abstract class TpsManager
    {
        protected WebApiManager webApiManager;
        public bool IsConfigured
        {
            get { return webApiManager?.IsConfigured ?? false; }
        }

        public TpsManagerType TpsManagerType
        {
            get
            {
                if (webApiManager == null)
                    return TpsManagerType.None;

                if (!Enum.TryParse(webApiManager.Type, out TpsManagerType tpsManagerType))
                    return TpsManagerType.None;
                return tpsManagerType;
            }
        }

        public string Ppm
        {
            get
            {
                if (webApiManager == null)
                    return string.Empty;

                return webApiManager.Ppm;
            }
        }

        public abstract void SetWebApiManager(WebApiManager webApiManager);
    }

    public enum PaymentType
    {
        Volume = 0,
        Credit = 1
    }
}
