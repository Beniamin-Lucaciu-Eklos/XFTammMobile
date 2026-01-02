using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Tests.Core.Mock
{
    public static class NaigationHelper
    {
        public static IList<string> NavigationStack { get; private set; }
        public static IList<string> NavigationModalStack { get; private set; }

        public static void Init()
        {
            NavigationStack = new List<string>();
            NavigationModalStack = new List<string>();
        }

        public static void AddPageName(string name)
        {
            string[] names = name.Split('/');
            foreach (var pageName in names)
            {
                NavigationStack.Add(pageName);
            }
        }

        public static void AddModalPageName(string name)
        {
            string[] names = name.Split('/');
            foreach (var pageName in names)
            {
                NavigationModalStack.Add(pageName);
            }
        }

        public static void RemoveLastPage()
        {
            int pageCount = NavigationStack.Count;
            if (pageCount > 0)
            {
                NavigationStack.RemoveAt(pageCount - 1);
            }
        }

        public static void RemoveLastModelPage()
        {
            int modalPageCount = NavigationModalStack.Count;
            if (modalPageCount > 0)
            {
                NavigationModalStack.RemoveAt(modalPageCount - 1);
            }
        }

        public static string GetCurrentPageName()
        {
            return NavigationStack.LastOrDefault();
        }

        public static string GetCurrentModalPageName()
        {
            return NavigationModalStack.LastOrDefault();
        }
    }
}
