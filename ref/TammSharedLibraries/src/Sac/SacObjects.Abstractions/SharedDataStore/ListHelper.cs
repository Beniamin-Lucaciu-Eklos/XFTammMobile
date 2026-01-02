using System;
using System.Collections.Generic;
using System.Linq;

namespace SharedDataStore
{
    public static class ListHelper
    {
        /// <summary>
        /// Suddivide una 'grande' lista di elementi in un enumerabile di liste 'piccole'.
        /// Queste 'piccole' liste sono tutte della dimensione indicata (tranne eventualmente l'ultima che potrebbe essere più corta)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="elements"></param>
        /// <param name="nSize"></param>
        /// <returns></returns>
        public static IEnumerable<List<T>> Split<T>(List<T> elements, int nSize = 30)
        {
            for (int i = 0; i < elements.Count; i += nSize)
            {
                yield return elements.GetRange(i, Math.Min(nSize, elements.Count - i));
            }
        }

        /// <summary>
        /// Suddivide un 'grande' array di elementi in una lista di array 'piccoli'.
        /// Gli array 'piccoli' sono tutti della dimensione indicata (tranne eventualmente l'ultimo che potrebbe essere più corto)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="buffer"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public static IEnumerable<T[]> SplitArray<T>(IEnumerable<T> buffer, int size)
        {
            return Split<T>(buffer.ToList(), size).Select(t => t.ToArray());
        }

        public static IEnumerable<List<T>> SplitEqualBetween<T>(List<T> elements, int n)
        {
            int[] size = EqualDistributeBetween(elements.Count, n);
            for (int i = 0, cnt = 0; i < size.Length && size[i] > 0; cnt += size[i++])
            {
                yield return elements.GetRange(cnt, size[i]);
            }
        }

        public static IEnumerable<List<T>> SplitEqualWithMax<T>(List<T> elements, int m)
        {
            int[] size = EqualDistributeWithMaxSize(elements.Count, m);
            for (int i = 0, cnt = 0; i < size.Length; cnt += size[i++])
            {
                yield return elements.GetRange(cnt, size[i]);
            }
        }

        //Nota: se ci sono gruppi didimensione maggiore del consentito NON vengono spezzati
        //Questa scelta deriva dal voler mandre tutti assieme i comandi di un singolo meter (ma non sono sicuro sia la scelta migliore), in ogni caso non dovrebbe mai succedere
        public static List<List<T>> SplitWithMaxSize<T>(List<List<T>> source, int capacity)
        {
            List<List<T>> result = new List<List<T>>();
            List<int> space = new List<int>();
            foreach (var item in source.OrderByDescending(t => t.Count))
            {
                int i = space.FindIndex(t => t >= item.Count);
                if (i == -1)
                {
                    i = result.Count;
                    result.Add(new List<T>());
                    space.Add(capacity);
                }
                result[i].AddRange(item);
                space[i] -= item.Count;
            }
            return result;
        }

        /// <summary>
        /// Divisione di un valore in un determinato numero di parti il più possibili uniformi (le più piccole in coda)
        /// </summary>
        /// <param name="n">Valore da suddividere</param>
        /// <param name="divisori">Numero di parti</param>
        /// <returns>Valore di ciascuna parte</returns>
        public static int[] EqualDistributeBetween(int n, int divisori)
        {
            if (n == 0 || divisori == 0)
                return new int[0];
            int MaxSize = (int)Math.Ceiling((double)n / divisori);
            return EqualDistribute(n, divisori, MaxSize);
        }

        /// <summary>
        /// Divisione di un valore in un numero di parti ciascuna non superiore al parametro indicato ed il più possibili uniformi tra loro (le più piccole in coda)
        /// </summary>
        /// <param name="n">Valore da suddividere</param>
        /// <param name="TheoricMaxSize">Valore massimo delle sottoparti</param>
        /// <returns></returns>
        public static int[] EqualDistributeWithMaxSize(int n, int TheoricMaxSize)
        {
            if (n == 0 || TheoricMaxSize == 0)
                return new int[0];
            int divisori = (int)Math.Ceiling((double)n / TheoricMaxSize);
            int MaxSize = (int)Math.Ceiling((double)n / divisori);
            return EqualDistribute(n, divisori, MaxSize);
        }

        private static int[] EqualDistribute(int n, int divisori, int MaxSize)
        {
            int[] result = new int[divisori];
            int resto = n % divisori;
            if (resto == 0)
                resto = divisori;
            for (int i = 0; i < resto; i++)
                result[i] = MaxSize;
            MaxSize--;
            for (int i = resto; i < divisori; i++)
                result[i] = MaxSize;
            return result;
        }
    }
}
