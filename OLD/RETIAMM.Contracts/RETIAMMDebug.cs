using TammMobile.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;

namespace TammMobile.Contracts
{
    public enum DebugLogSources
    {
        General,
        DeviceIO,
        DeviceCommunication,
        TaskExecution,
        UI,
        UIValidation,
    }

    public static class RETIAMMDebug
    {
        static RETIAMMDebug()
        {
#if DEBUG_TEST_FEATURES
            if (DEBUG_TRACE_TO_FILE)
            {
                TextWriterTraceListener listener = new TextWriterTraceListener("TAMM_MOBILE.log");
                Trace.AutoFlush = true;
                Trace.Listeners.Add(listener);
            }
#endif
        }

#if DEBUG_TEST_FEATURES
        public static bool DEBUG_EARLY_WINDOW = false;
        public static bool DEBUG_APP2APP = false;
        public static bool DEBUG_SKIP_ONLINE_LOGIN = !DEBUG_APP2APP && true;
        public static bool DEBUG_SKIP_LOGIN = !DEBUG_APP2APP && true;
        public static bool DEBUG_PRESELECT_MODEL = !DEBUG_APP2APP && true;
        public static bool DEBUG_COMM_DEMO = true;
        public static bool DEBUG_ZVEI_ALIVE = false;
        public static bool DEBUG_REALTIME = false;
        public static bool DEBUG_LOG_MINIDL_READINGS = false;
        public static bool DEBUG_FILL_FIRMWARE_WITH_DUMMY_DATA = false;
        public static bool DEBUG_FORCE_CROSS_CALL = false;
        public static bool DEBUG_TRACE_TO_FILE = false;
        public static bool DEBUG_OUTPUT_GENERAL = false;
        public static bool DEBUG_OUTPUT_DEVICE_IO = true;
        public static bool DEBUG_OUTPUT_DEVICE_COMMUNICATION = true;
        public static bool DEBUG_OUTPUT_TASK_EXECUTION = false;
        public static bool DEBUG_OUTPUT_UI = false;
        public static bool DEBUG_OUTPUT_UIVALIDATION = false;
#else
        public static readonly bool DEBUG_EARLY_WINDOW = false;
        public static readonly bool DEBUG_APP2APP = false;
        public static readonly bool DEBUG_SKIP_ONLINE_LOGIN = false;
        public static readonly bool DEBUG_SKIP_LOGIN = false;
        public static readonly bool DEBUG_PRESELECT_MODEL = false;
        public static readonly bool DEBUG_COMM_DEMO = false;
        public static readonly bool DEBUG_ZVEI_ALIVE = false;
        public static readonly bool DEBUG_REALTIME = false;
        public static readonly bool DEBUG_LOG_MINIDL_READINGS = false;
        public static readonly bool DEBUG_FILL_FIRMWARE_WITH_DUMMY_DATA = false;
        public static readonly bool DEBUG_FORCE_CROSS_CALL = false;
        public static readonly bool DEBUG_TRACE_TO_FILE = false;
        public static readonly bool DEBUG_OUTPUT_GENERAL = false;
        public static readonly bool DEBUG_OUTPUT_DEVICE_IO = false;
        public static readonly bool DEBUG_OUTPUT_DEVICE_COMMUNICATION = false;
        public static readonly bool DEBUG_OUTPUT_TASK_EXECUTION = false;
        public static readonly bool DEBUG_OUTPUT_UI = false;
        public static readonly bool DEBUG_OUTPUT_UIVALIDATION = false;
#endif

        public static DeviceModelNames DebugPreselectedModel { get { return DeviceModelNames.FIORENTINI_EXPLORER_MINIEVCD; } }

        public static int DebugZveiAliveIntervalMsecs { get { return 1; } }

        private static bool CanShowOutputFor(DebugLogSources source)
        {
            switch (source)
            {
                case DebugLogSources.General:
                    return DEBUG_OUTPUT_GENERAL;

                case DebugLogSources.DeviceIO:
                    return DEBUG_OUTPUT_DEVICE_IO;

                case DebugLogSources.DeviceCommunication:
                    return DEBUG_OUTPUT_DEVICE_COMMUNICATION;

                case DebugLogSources.TaskExecution:
                    return DEBUG_OUTPUT_TASK_EXECUTION;

                case DebugLogSources.UI:
                    return DEBUG_OUTPUT_UI;

                case DebugLogSources.UIValidation:
                    return DEBUG_OUTPUT_UIVALIDATION;

                default:
                    return true;
            }
        }

        public static void Log(DebugLogSources source, string format, params object[] args)
        {
#if DEBUG_TEST_FEATURES
            if (CanShowOutputFor(source))
                Debug.WriteLine("---- {0} - Thread:{1} - {2}",
                                DateTime.Now.ToString("yyyyMMdd hh:mm:ss", CultureInfo.InvariantCulture),
                                Thread.CurrentThread.ManagedThreadId,
                                string.Format(format, args));
#endif
        }
    }
}
