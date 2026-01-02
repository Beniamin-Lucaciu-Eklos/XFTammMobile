using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Threading;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public static class ThreadHelper
    {
        /// <summary>
        /// Attesa per la terminazione dei thread. Se dopo un primo timeout il thread non è ancora terminato viene interrotto e viene concesso
        /// altro tempo di attesa per la terminazione. Se ancora il thread non termina viene abortito e atteso un altro timeout prima del termine
        /// del metodo
        /// </summary>
        /// <param name="thread">thread da terminare</param>
        /// <param name="sLog">Stringa da utilizzare per il log</param>
        /// <param name="iMsInterruptTimeout">Tempo di attesa massima in millisecondi per la chiusura graceful</param>
        /// <param name="iMsAbortTimeout">Tempo di attesa massima in millisecondi per la chiusura dopo interrupt</param>
        /// <param name="iMsJoinTimeout">Tempo di attesa massima in millisecondi per la chiusura dopo abort</param>
        /// <returns>0 per una chiusura graceful, 1 su interrupt, 2 su abort</returns>
        public static int Terminate(Thread thread, string sLog, int iMsInterruptTimeout, int iMsAbortTimeout, int iMsJoinTimeout)
        {
            return Terminate(new Thread[] { thread }, new string[] { sLog }, iMsInterruptTimeout, iMsAbortTimeout, iMsJoinTimeout);
        }
        public static int Terminate(Thread[] threads, string[] sLogs, int iMsInterruptTimeout, int iMsAbortTimeout, int iMsJoinTimeout)
        {
            if (threads == null || threads.Length == 0)
                return 0;
            TimeSpan[] tsTimeOut = new TimeSpan[] {
                TimeSpan.FromMilliseconds(iMsInterruptTimeout),   //Tempo prima di invocare l'Interrupt
                TimeSpan.FromMilliseconds(iMsAbortTimeout),       //Tempo prima di invocare l'Abort
                TimeSpan.FromMilliseconds(iMsJoinTimeout)  };     //Tempo dopo avere invocato l'Abort
            DateTime dtExpiry;          //Ora limite dopo la quale verrano inviati gli interrupt (e poi ora limite per gli Abort)
            TimeSpan tsRemainingTime;   //Tempo rimanete al singolo thread
            int iResult = 0;
            string[] sLogResult = new string[threads.Length];
            for (int i = 0; i < threads.Length; i++)
                sLogResult[i] = "gracefully";

            for (int i = 0; i < 3; i++)
            {
                if (tsTimeOut[i] <= TimeSpan.Zero)
                    continue;
                tsRemainingTime = tsTimeOut[i];
                dtExpiry = DateTime.Now + tsTimeOut[i];

                for (int j = 0; j < threads.Length; j++)
                {
                    if (threads[j] == null || sLogResult[j] == string.Empty)
                        continue;
                    if (threads[j].Join(tsRemainingTime))
                    {
                        LoggerManager.Info("Dedicated thread for " + sLogs[j] + " terminated " + sLogResult[j]);
                        sLogResult[j] = string.Empty;
                    }
                    else
                    {
                        switch (i)
                        {
                            case 0:
                                threads[j].Interrupt();
                                iResult |= 1;
                                sLogResult[j] = "by interrupt";
                                LoggerManager.Info("Sending interrupt request to " + sLogs[j] + " dedicated thread");
                                break;
                            case 1:
                                threads[j].Abort();
                                iResult |= 2;
                                sLogResult[j] = "by abort";
                                LoggerManager.Info("Sending abort request to " + sLogs[j] + " dedicated thread");
                                break;
                            case 2:
                                iResult |= 4;
                                LoggerManager.Error("Dedicated thread " + sLogs[j] + " NOT terminated!");
                                break;
                        }
                    }
                    tsRemainingTime = dtExpiry - DateTime.Now;
                    if (tsRemainingTime < TimeSpan.Zero)
                        tsRemainingTime = TimeSpan.Zero;
                }
            }
            return iResult;
        }
    }
}
