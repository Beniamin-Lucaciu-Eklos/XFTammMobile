using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDataStore; 

namespace SACObjects.Communications
{
    public enum StatoBackup
    {
        GPRS,  // E' richiamabile in GPRS perchè i tentativi in GSM sono terminati senza successo (potrebbe non servire)
        GSM,   // In attesa di venir chiamato in GSM
        REMOVABLE, // E' stato chiamato in GSM e la comunicazione è stata OK oppure ha finito i tentativi
    }

    public class GSMBAckupState
    {
        public string Idtlt;
        public StatoBackup Stato { get; set; }
        public DateTime dtCall { get; set; }
        public int Retry { get; set; }
    } 

    public class GSMBackup
    {
        static Dictionary<string, GSMBAckupState> GSMBackup_Requests;
        private static object Block = new object();
        static GSMBackup()
        {
            GSMBackup_Requests = new Dictionary<string, GSMBAckupState>();
        }

        public static bool AddOrIncrement(string idtlt, DateTime dtCall, uint MAX_TRIES_BEFORE_GIVEUP)
        {
            bool GiveUp = false;
            lock (Block)
            {
                if (GSMBackup_Requests.ContainsKey(idtlt))
                {
                    GSMBackup_Requests[idtlt].Retry++;
                    if (GSMBackup_Requests[idtlt].Retry>= MAX_TRIES_BEFORE_GIVEUP)
                    {
                        GSMBackup_Requests[idtlt].Stato = StatoBackup.REMOVABLE;
                        GiveUp = true;
                    }
                        
                    else
                        GSMBackup_Requests[idtlt].Stato = StatoBackup.GSM; 
                    GSMBackup_Requests[idtlt].dtCall = dtCall;
                }
                else
                {
                    GSMBAckupState InfoState = new GSMBAckupState();
                    InfoState.Idtlt= idtlt;
                    InfoState.Stato = StatoBackup.GSM;
                    InfoState.Retry = 0;
                    InfoState.dtCall = dtCall;
                    GSMBackup_Requests.Add(idtlt, InfoState);
                }
                return GiveUp;               
            }
        }

        public static void Remove(string Idtlt)
        {
            lock (Block)
            {
                GSMBackup_Requests.Remove(Idtlt);
            }  
        }

        public static List<string> Remove_Removable()
        {
            List<string> ToTodayOutbound;
            lock (Block)
            {
                ToTodayOutbound = GSMBackup_Requests.Where(W => W.Value.Stato == StatoBackup.REMOVABLE).Select(W => W.Key).ToList();

                foreach (string Idtlt in ToTodayOutbound)
                {
                    GSMBackup_Requests.Remove(Idtlt);
                }

            }
            return ToTodayOutbound;
        }

        public static bool Check(string Idtlt)
        {
            lock (Block)
            {
                return GSMBackup_Requests.ContainsKey(Idtlt);
            }
        }

        public static GSMBAckupState Extract(string Idtlt)
        {
            lock (Block)
            {
                GSMBAckupState tmp;
                if (GSMBackup_Requests.TryGetValue(Idtlt, out tmp))
                {
                    return tmp;
                }
                else
                {
                    return null;
                }
            }
        }

        public static List<string> RecallInGSM()
        {
            lock (Block)
            {
                DateTime dt = DateTime.Now;
                // Attenzione, prendo solo i GSM e non i REMOVABLE
                return GSMBackup_Requests.Where(t => (t.Value.dtCall < dt) && (t.Value.Stato==StatoBackup.GSM)).Select(t => t.Key).ToList();
            }
        }

        public static bool ChangeState(string Idtlt, StatoBackup State)
        {
            lock (Block)
            {
                if (GSMBackup_Requests.ContainsKey(Idtlt))
                {
                    GSMBackup_Requests[Idtlt].Stato = State;
                    return true;
                }
                else
                    return false;
            }
        }

        /// <summary>
        /// Fornisce hashset delle Idtlt di quei meter che non devono essere chiamati perchè passati in GSM
        /// </summary>
        /// <returns></returns>
        public static  HashSet<string> HashAllKey()
        {
           return new HashSet<string>(GSMBackup_Requests.Where(W => W.Value.Stato != StatoBackup.GPRS).Select(W => W.Key));
        }
        

    }
}