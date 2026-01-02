using System;
using System.Timers;

namespace PersistentStore
{
    /// <summary>
    /// Esegue un delegato finchè non ha esito positivo (true per BoolActionDelegate e TimeSpan.Zero per TimeSpanActionDelegate)
    /// L'intervallo di tempo tra la conclusione del fallimento ed il tentativo successivo è fisso (DefaultDelay) per il BoolActionDelegate mentre è
    /// il valore ritornato per TimeSpanActionDelegate
    /// Più Start consecutivi possono o meno ricaricare il timer in funzione di un parametro
    /// </summary>
    public class TimedExecutor
    {
        readonly Timer Clock;
        readonly object ClockAccess;
        TimeSpan Delay;     //Ritardo di deafult che (in caso di TimeSpanActionDelegate) può essere modificato per le successive esecuzioni
        readonly TimeSpanActionDelegate HandlerAction;
        readonly BoolActionDelegate HandlerAction2;

        public delegate bool BoolActionDelegate();
        public delegate TimeSpan TimeSpanActionDelegate();

        public TimedExecutor(TimeSpan DefaultDelay, TimeSpanActionDelegate HandlerAction, bool Immediate) : this(DefaultDelay)
        {
            this.HandlerAction = HandlerAction;
            Init(Immediate);
        }

        public TimedExecutor(TimeSpan DefaultDelay, BoolActionDelegate HandlerAction, bool Immediate) : this(DefaultDelay)
        {
            this.HandlerAction = InternalAction;
            this.HandlerAction2 = HandlerAction;
            Init(Immediate);
        }

        private void Init(bool Immediate)
        { 
            if (Immediate)
                Clock_Elapsed(null, null);
            else
            {
                Clock.Interval = Delay.TotalMilliseconds;
                Clock.Start();
            }
        }

        protected TimedExecutor(TimeSpan Delay)
        {
            this.Delay = Delay;
            ClockAccess = new object();
            Clock = new Timer();
            Clock.Elapsed += Clock_Elapsed;
        }

        /// <summary>
        /// Riavvia una schedulazione che era già in corso, se non c'era una schedulazione in corso non ne viene predisposta un altra
        /// </summary>
        /// <returns></returns>
        public bool Restart()
        {
            lock (ClockAccess)
            {
                if (Clock.Enabled)
                {
                    Clock.Stop();
                    Clock.Interval = Delay.TotalMilliseconds;
                    Clock.Start();
                    return true;
                }
                else
                    return false;
            }
        }

        /// <summary>
        /// Avvia una schedulazione da zero oppure, se ce ne è già una in corso la fa ripartire da zero (con parametro 'restart' a true) o la lascia proseguire (con parametro 'restart' a false)
        /// </summary>
        /// <returns>false solo se la schedulazione non è stata ripristinata</returns>
        public bool Start(bool restart)
        {
            lock (ClockAccess)
            {
                if (Clock.Enabled)
                {
                    if (restart)
                        Clock.Stop();
                    else
                        return false;
                }
                Clock.Interval = Delay.TotalMilliseconds;
                Clock.Start();
                return true;
            }
        }
        /// <summary>
        /// Arresto forzato della schedulazione
        /// </summary>
        public void Stop()
        {
            lock (ClockAccess)
            {
                Clock.Stop();
            }
        }

        private void Clock_Elapsed(object sender, ElapsedEventArgs e)
        {
            lock (ClockAccess)
            {
                Clock.Stop();
                TimeSpan x = HandlerAction();
                if (x > TimeSpan.Zero)
                {
                    Clock.Interval = x.TotalMilliseconds;
                    Clock.Start();
                }
            }
        } 

        TimeSpan InternalAction()
        {
            return HandlerAction2() ? TimeSpan.Zero : Delay;
        }
    }
}
