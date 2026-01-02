using System;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public static class TrnActivityExtensions
    {
        public static void Using(this ITrnLogger logger, string operationName, Action<ITrnActivity> performOperation)
        {
            var activity = new TrnActivity(operationName, logger);

            activity.Start();

            try
            {
                performOperation(activity);
            }
            finally
            {
                activity.Stop();
            }
        }
    }
}
