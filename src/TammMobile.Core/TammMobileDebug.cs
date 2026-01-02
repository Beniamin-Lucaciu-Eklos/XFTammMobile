using System;

namespace TammMobile.Core
{
    public static class TammMobileDebug
    {
        static TammMobileDebug()
        {
#if DEBUG_TEST_FEATURES1
            if (TraceToFile)
            {
                TextWriterTraceListener listener = new TextWriterTraceListener("TAMM_MOBILE.log");
                Trace.AutoFlush = true;
                Trace.Listeners.Add(listener);
            }
#endif
        }
    }
}
