//using TammMobile.Common;
//using TammMobile.Common.Apm;



//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using ClientResources = RETIAMM.Resources.ResourcesHelper;
//using TammMobile.Comm.Ctr.Layers;
//using TammMobile.Comm.Ctr;
//using TammMobile.Common.Comm.Layers;

//namespace TammMobile.Comm.Tasks.Ctr
//{
//    public class PingDeviceForCtrActivityTask : TMDeviceActivityTaskBaseForCtr<Exception>
//    {
//        private const uint DefaultPingDurationMsecs = 2500;

//        private const int IdentificationTimeout = 1000;

//        public PingDeviceForCtrActivityTask(CtrDeviceAdapter adapter)
//            : base(adapter, null)
//        {
//            IsProgressIndeterminate = true;
//        }

//        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
//        {
//            try
//            {
//                IdentifyDeviceForCtrActivityTask.PerformIdentification(this, Adapter, asyncResult);
//            }
//            catch (Exception ex)
//            {
//                TrnLogger.Instance.WriteError(ex);
//                try
//                {
//                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<CtrSettings>());
//                }
//                catch
//                {
//                    //intentionally empty
//                }

//                asyncResult.SetAsCompleted(ex, false);
//            }
//        }

//        protected override void PreparePendingOperations()
//        {
//            //nothing to do here
//        }

//        protected override Exception DefaultResult { get { return null; } }
//    }
//}