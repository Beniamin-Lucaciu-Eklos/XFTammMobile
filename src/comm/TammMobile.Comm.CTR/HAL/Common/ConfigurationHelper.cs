using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    /// <summary>
    /// Memorizza su un proprio dizionario i valori di configurazione via via richiesti
    /// </summary>
    static class ConfigurationHelper
    {
        static private Dictionary<string, NameValueCollection> myDiz = new Dictionary<string, NameValueCollection>();

        static public NameValueCollection GetSection(string sezione)
        {
            if (myDiz != null && myDiz.ContainsKey(sezione))
                return myDiz[sezione];

            //NameValueCollection tmp;
            //tmp = (NameValueCollection)System.Configuration.ConfigurationManager.GetSection(sezione);
            //myDiz.Add(sezione, tmp);
            //return tmp;

            return null;
        }

        static public string GetValue(string sezione, string chiave)
        {
            NameValueCollection tmp = GetSection(sezione);
            return tmp[chiave];
        }

        static public string GetFirmwareCompletePathName(string sFileName)
        {
            return null;
            ////string sTmp;
            ////sTmp = ConfigurationSettings.AppSettings[PersistentStore.FileStore.Operations.KEY_PDRSTOREFOLDER]; //GetValue("AppSettings", PersistentStore.FileStore.Operations.KEY_PDRSTOREFOLDER);
            ////return System.IO.Path.Combine(sTmp, PersistentStore.FileStore.Operations.SUBFOLDER_FIRMWARE);
            //return Operations.BuildCompleteFilePath(Operations.KEY_PDRSTOREFOLDER, Operations.SUBFOLDER_FIRMWARE, sFileName);
        }
    }
}
