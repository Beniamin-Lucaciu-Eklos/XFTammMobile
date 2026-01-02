//using System;
//using System.Diagnostics;

//namespace Terranova.CrossPlatform.Core.Diagnostics
//{
//    /// <summary>
//    /// Represents an operation with context to be used for logging.
//    /// </summary>
//    public class TrnCorrelationActivity : TrnActivity2
//    {
//        protected TrnCorrelationActivity(string activityId, string operationName)
//            : base(BuildUnderlyingActivity(activityId, operationName)
//        {
//        }

//        private static Activity BuildUnderlyingActivity(string activityId, string operationName)
//        {
//            Trace.CorrelationManager.ActivityId = activityId;
//            Activity activity = new Activity(operationName);

//        }

//        protected override void Initialize()
//        {
//            base.Initialize();

//        }


//        public static TrnCorrelationActivity FromCurrentOrNull()
//        {
//            Activity activity = Activity.Current;
//            return activity is not null ? new TrnCorrelationActivity(activity) : null;
//        }

//        public virtual void UsingLogicalOperation(string activityId, object operationId, Action<ITrnLogicalOperation> performOperation)
//        {
//            ITrnLogicalOperation operation = StartLogicalOperation(activityId, operationId);

//            try
//            {
//                performOperation(operation);
//            }
//            finally
//            {
//                StopLogicalOperation(operation);
//            }
//        }

//        public void Using(string operationName, Action<TrnCorrelationActivity> performOperation)
//        {
//            var activity = new TrnCorrelationActivity(operationName);

//            activity.Start();

//            try
//            {
//                performOperation(activity);
//            }
//            finally
//            {
//                activity.Stop();
//            }
//        }
//    }
//}
