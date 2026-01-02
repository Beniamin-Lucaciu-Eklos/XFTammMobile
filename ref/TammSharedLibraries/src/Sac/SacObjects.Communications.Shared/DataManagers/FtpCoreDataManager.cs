using SACObjects.Abstractions;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class FtpCoreDataManager : BaseDataManager
    {
        protected readonly System.Globalization.CultureInfo GwCulture;
        public FtpCoreDataManager(byte tzi)
        {
            switch (tzi)
            {
                case 4:     //"W. Europe Standard Time",  (UTC+01:00) Amsterdam, Berlin, Bern, Rome, Stockholm, Vienna
                    GwCulture = new System.Globalization.CultureInfo("it-IT");
                    break;
                case 92:    //"Eastern Standard Time",    (UTC-05:00) Eastern Time (US & Canada)
                case 93:    //"US Eastern Standard Time", (UTC-05:00) Indiana (East)
                case 95:    //"Central Standard Time",    (UTC-06:00) Central Time (US & Canada)
                case 98:    //"US Mountain Standard Time",(UTC-07:00) Arizona
                case 100:   //"Mountain Standard Time",   (UTC-07:00) Mountain Time (US & Canada)
                case 102:   //"Pacific Standard Time",    (UTC-08:00) Pacific Time (US & Canada)
                case 103:   //"Alaskan Standard Time",    (UTC-09:00) Alaska
                case 104:   //"Hawaiian Standard Time",   (UTC-10:00) Hawaii
                    GwCulture = new System.Globalization.CultureInfo("en-US");
                    break;
                default:    //Scelgo la Zona 4 come valore di default
                    GwCulture = new System.Globalization.CultureInfo("it-IT");
                    break;
            }
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            return true;
        }

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            //Nothing to do
        }

        public void EstraiDatiCifrati(IEnumerable<string> allLines, IStrategyResult sr)
        {
            NetworkCommunication[] Messages = ExtractMessages(allLines, sr.IDTLT);
            sr.CNCID = sr.IDTLT;
            sr.InternalInfo.CollectedMessages = Messages; //Oltre alle NetwokCommunicaton potrebbe essere utile passare un parametro che suggerisce il protocollo da usare per la loro interpretazione
        }

        public string GetIDTLTByPayload(string rowLine)
        {
            char[] ch = UNITSHelper.FromSystToLDN(rowLine.Substring(4, 16)).ToCharArray();
            ch[3] = '*';
            return new string(ch);
        }

        public NetworkCommunication[] ExtractMessages(IEnumerable<string> allLines, string idtlt)
        {
            List<NetworkCommunication> lResult = new List<NetworkCommunication>();
            foreach (string line in allLines)
            {
                try
                {
                    NetworkCommunication result = new NetworkCommunication();
                    result.InfoData.Add(GetPushMessage(line));
                    lResult.Add(result);
                }
                catch (Exception ex)
                {
                    LoggerManager.Error($"ID {idtlt}: Exception reading payload: {line} - {ex.Message}", ex);
                }
            }
            return lResult.ToArray();
        }

        public virtual PushMessage GetPushMessage(string line)
        {
            return null;
        }
    }
}
