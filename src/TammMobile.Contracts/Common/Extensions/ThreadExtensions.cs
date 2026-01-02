using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;


namespace TammMobile.Common.Extensions
{
    public static class ThreadExtensions
    {
        public static Thread CreateLocalizedBackgroundThread<T>(this T obj, Action work, string name) where T : class
        {
            Thread newThread = new Thread(new ThreadStart(work))
            {
                Name = name,
                IsBackground = true,
                CurrentCulture = Thread.CurrentThread.CurrentCulture,
                CurrentUICulture = Thread.CurrentThread.CurrentUICulture
            };
            return newThread;
        }
    }
}
