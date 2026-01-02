using SACObjects.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    /// <summary>
    /// 
    /// </summary>
    public static class PrePaidGlobalInfo
    {
        private readonly static bool isPrepaidEnabled = false;

        public static bool IsPrepaidGloballyEnabled
        {
            get { return isPrepaidEnabled; }
        }

        //Verifica abilitazione da file di configurazione
        static PrePaidGlobalInfo()
        {
            //TMBL [SHARING ConfigurationManager]
            isPrepaidEnabled = SacApplication.Current.Options.Prepaid;

            if (isPrepaidEnabled)
                LoggerManager.Info("Global prepayment ENABLED");
            else
                LoggerManager.Info("Global prepayment DISABLED");
        }
    }
}
