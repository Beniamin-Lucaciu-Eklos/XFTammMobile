using System;
using System.Runtime.InteropServices;
using UIKit;
using Tsm;

namespace Test.Functional.Ios
{
    public class Application
    {

        // This is the main entry point of the application.
        static void Main(string[] args)
        {
            // if you want to use a different Application Delegate class from "AppDelegate"
            // you can specify it here.
            UIApplication.Main(args, null, "AppDelegate");
        }
    }
}