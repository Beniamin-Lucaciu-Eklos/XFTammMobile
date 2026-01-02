using System;
using System.Collections.Generic;

namespace SharedDataStore
{
    public class TimeIntervalsCollection : System.Collections.IEnumerable
    {
        protected List<TimeInterval> Lista; //Lista di intervalli da tenere ordinata secondo start

        public TimeIntervalsCollection()
        {
            Lista = new List<TimeInterval>();
        }

        /// <summary>
        /// Iteratore per l'enumerazione di tutti gli intervalli presenti nella collezione
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            foreach (TimeInterval item in Lista)
            {
                yield return item;
            }
        }

        public void Add(TimeInterval ti)
        {
            //Modifica: Inserire al posto 'giusto' e verificare dall'indice preceente al successivo
            if (Lista.Count == 0)
            {
                Lista.Add(ti);
            }
            else
            {
                int i = Lista.FindLastIndex(k => k.Start < ti.Start);
                Lista.Insert(i + 1, ti);
                for (int n = Math.Max(i, 0); n < Math.Min(i + 3, Lista.Count - 1); n++)
                {
                    if (Lista[n].End >= Lista[n + 1].Start)
                    {
                        if (Lista[n].End < Lista[n + 1].End)
                        {
                            Lista[n].End = Lista[n + 1].End;
                        }
                        Lista.RemoveAt(n + 1);
                        n--;
                    }
                }
            }
        }
        public void AddRange(TimeIntervalsCollection tic)
        {
            foreach (TimeInterval item in tic)
            {
                Add(item);
            }
        }
    }
}
