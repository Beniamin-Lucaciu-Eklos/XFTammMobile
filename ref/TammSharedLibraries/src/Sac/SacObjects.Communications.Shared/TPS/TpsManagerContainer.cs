using SACObjects.Abstractions.Configuration.WebApi;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Tps
{
    public class TpsManagerContainer
    {
        private static Dictionary<string, TpsManager> TpsManagersDict = new Dictionary<string, TpsManager>();
        private static Dictionary<string, TpsManagerType> PpmTpsManagerTypeDict = new Dictionary<string, TpsManagerType>();

        #region Caricamento del TpsManagerContainer

        public static void SetWebApiManagersList(List<WebApiManager> waManagers)
        {
            if (waManagers == null)
                return;

            foreach (WebApiManager waManager in waManagers)
            {
                TpsManager tpsManager = CreateTpsManagerFor(waManager.Type);
                if (tpsManager != null)
                {
                    tpsManager.SetWebApiManager(waManager);
                    if (string.IsNullOrEmpty(tpsManager.Ppm))
                    {
                        LoggerManager.Warn($"Can't add TpsManager {tpsManager.TpsManagerType} because PPM is empty");
                        continue;
                    }
                    TpsManagersDict.Add(waManager.Type, tpsManager);
                }
            }

            PpmTpsManagerTypeDict = TpsManagersDict.Values.ToDictionary(tps => tps.Ppm, tps => tps.TpsManagerType);
        }


        private static TpsManager CreateTpsManagerFor(string waManagerType)
        {
            return waManagerType.ToLower() switch
            {
                "c4t" => new CloudForThingsTpsManager(),
                "terranova" => new TerranovaTpsManager(),
                _ => null,
            };
        }

        #endregion Caricamento del TpsManagerContainer

        #region Lettura dei dati caricati


        //Immagino che il valore "E" per il ppm sia il valore che abilita il prepagato quando
        //c'è solo un tpsManager in configurazione.
        //Se ce ne è più di uno allora "E" non vale più, ed ogni TpsManager ha il suo PPM
        //L'elenco degli Admitted PPM viene creato al momento del caricamento dei TpsManager,
        //seguente alla lettura della configurazione. In configurazione il PPM è obbligatorio 
        //e non può assumere il valore "E"
        public static bool IsPrepaid(string ppm)
        {
            if (PpmTpsManagerTypeDict.ContainsKey(ppm))
                return true;

            if ((TpsManagersDict.Count == 1) && (ppm == "E"))
                return true;

            return false;
        }

        private static string MapPpmStringToManagerType(string ppm)
        {
            if (!PpmTpsManagerTypeDict.ContainsKey(ppm))
                return string.Empty;

            PpmTpsManagerTypeDict.TryGetValue(ppm, out TpsManagerType tpsManagerType);
            if (tpsManagerType == TpsManagerType.None)
                return string.Empty;
            return tpsManagerType.ToString();
        }


        public static TpsManager GetTpsManager(string ppm)
        {
            //Nel caso in cui in configurazione ci sia un solo TpsManager, se i meter è un
            //prepagato, mando sempre l'unico TpsManager presente. 
            if (TpsManagersDict.Count == 1)
            {
                if ((ppm == "E") || PpmTpsManagerTypeDict.ContainsKey(ppm))
                    return TpsManagersDict.First().Value;
                else
                    return null;
            }

            string waManagerType = MapPpmStringToManagerType(ppm);
            if (string.IsNullOrEmpty(waManagerType))
                return null;

            TpsManagersDict.TryGetValue(waManagerType, out TpsManager tpsManager);
            return tpsManager;
        }

        //public static TpsManager GetTpsManager(TpsManagerType tpsManagerType)
        //{
        //    string waManagerType = tpsManagerType.ToString();
        //    if (string.IsNullOrEmpty(waManagerType))
        //        return null;

        //    if (!TpsManagersDict.TryGetValue(waManagerType, out TpsManager tpsManager))
        //        return null;

        //    return tpsManager;
        //}


        #endregion Lettura dei dati caricati
    }

    public enum TpsManagerType
    {
        None,
        Terranova,
        C4T,
    }
}
