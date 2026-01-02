using TammMobile.Common;
using TammMobile.Common.Extensions;



using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using TammMobile.Common.Apm;
using TammMobile.Comm.Modbus;
using TammMobile.Comm.Modbus.Layers;

namespace TammMobile.Comm.Tasks.Modbus.FIO.MiniDL
{
    public class BatteryChangeForMiniDLActivityTask : TMDeviceActivityTaskBaseForMiniDL<Exception>
    {
        public BatteryChangeForMiniDLActivityTask(ModbusDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalker();

                PreparePendingOperations();
                PerformPendingSequenceOperations();

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<ModbusSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }
        

        protected override void PreparePendingOperations()
        {
           PreparePendingOperation(DeviceOperationKind.BTC_A, true);
        }       

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
