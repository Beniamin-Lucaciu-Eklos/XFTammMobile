using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Common.Extensions
{
    public static class VarianceExtensions
    {
        public static List<T> ToLessDerivedList<T, D>(this List<D> items)
        where D : class, T, new()
        {
            IEnumerable<T> resultItems = items;
            return resultItems.ToList();
        }
    }
}
