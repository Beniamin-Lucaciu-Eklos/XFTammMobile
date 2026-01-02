using System.Collections.Generic;
using SharedDataStore;
using PersistentStore;

namespace SACObjects.Communications.Strategies
{
    public interface IPacketDecode
    {
        /// <summary>
        /// Decodifica di un singolo messaggio
        /// </summary>
        /// <param name="dataMessage">Messaggio</param>
        /// <returns>Risultato dell'estrazione</returns>
        IStrategyResult DecodeSinglePayload(PushMessage dataMessage);

        /// <summary>
        /// Elabora i risultati delle chiamata ed applica eventuali modifiche e correzioni
        /// </summary>
        /// <param name="Risultati"></param>
        /// <returns></returns>
        /// <remarks>Usata solo da NB-IoTSF</remarks>
        void PostProcessResults(List<IStrategyResult> Risultati); //TODO Utile davvero????

        /// <summary>
        /// Sarebbe più da IPacketEncode ma in realtà viene usata solo se si è prima Decodificato qualcosa
        /// </summary>
        /// <param name="Risultati"></param>
        /// <param name="LimitationActive">Indicazione di una limitazione nella creazione (269)</param>
        /// <returns></returns>
        List<PreProtected_BaseRequest> GenerateRequests(IEnumerable<IStrategyResult> Risultati, bool DaysLimitationActive, bool FlagCF20SkipActive);

        string Id { get; }
        string KPDR { get; }

        //void UpdateTraceMeasureDTM(IStrategyResult sr);    //TODO Perché è isolata? Non dovrebbe essere parte integrante della DecodeSinglePayload insieme alla ApplyModule?
        //forse in caso di pacchetti multipli si aspetta di avere 'fuso' le SR per poi procedere al calcolo delle TM solo sulla TM finale?
        //Sarebbe meglio avere una DecodeMultiplePayloads che ...
        //  Decodifica i singoli
        //  Unifica le SR in una (o piuù) session
        //  Per ogni session applica Moduli ed aggiorna TM? Magari solo l'ultima per evitare una corsa nella scrittura delle TM?

        //void UpdateTraceMeasureDTM(StrategyResult sr);  //TODO Perché è isolata? Non dovrebbe essere parte integrante della DecodeSinglePayload insieme alla ApplyModule?
        TMR BuildUpdatedTm();
        //forse in caso di pacchetti multipli si aspetta di avere 'fuso' le SR per poi procedere al calcolo delle TM solo sulla TM finale?
        //Sarebbe meglio avere una DecodeMultiplePayloads che ...
        //  Decodifica i singoli
        //  Unifica le SR in una (o piuù) session
        //  Per ogni session applica Moduli ed aggiorna TM? Magari solo l'ultima per evitare una corsa nella scrittura delle TM?



        public void UpdateDtmOnRedis();        //Simone§ Da spsotare fuori dalle strategie

    }
}
