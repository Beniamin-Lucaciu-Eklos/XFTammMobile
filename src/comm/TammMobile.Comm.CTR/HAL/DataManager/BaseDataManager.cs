using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;

namespace TammMobile.Comm.Ctr.HAL.DataManager
{
    public abstract class BaseDataManager
    {
        public BaseDataManager()
        {
        }
        /// <summary>
        /// Metodo di estrazione ed interpretazione dei dati da una lettura e conseguente inserimento nel posto corretto nella StrategyResult
        /// </summary>
        /// <param name="dataPack">Dati ricevuti corredati di quanto occorre per la loro interpretazione</param>
        /// <param name="sr">Strategy result che conterrà i risultati</param>
        /// <returns>True se l'interpretazione è avvenuta</returns>
        public abstract bool EstraiDati(object dataPack, StrategyResult sr);
        /// <summary>
        /// Metodo di post processing da richiamare dopo avere interrotto la comunicazione per eseguire tutte quelle operazioni che non avevano necssità
        /// di essere completate mentre il dispositivo remoto era collegato
        /// </summary>
        /// <param name="sr">StrategyResult che contiene dati di partenza e finali dell'elaborazione</param>
        public abstract void ProcessDati(StrategyResult sr);
        /// <summary>
        /// Metodo per la formattazione di uno o più valori da spedire al dispositivo remoto con un oggetto di comuicazione
        /// </summary>
        /// <param name="id">Oggetto di comunicazione coinvolto</param>
        /// <param name="value">Valori (formattati come stringa) da spedire al dispositivo</param>
        /// <returns>True se non si sono presentati errori nella formattazione</returns>
        public abstract byte[] FormatValue(CTRObj id, string value);

        public abstract bool EstraiDatiTable(CtrPacket answPack, StrategyResult sr);
    }
}
