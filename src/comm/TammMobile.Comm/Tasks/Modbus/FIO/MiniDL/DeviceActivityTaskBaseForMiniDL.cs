using TammMobile.Common.Extensions;
using TammMobile.Common.Apm;
using TammMobile.Common.WorkOrder;



using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using TammMobile.Common.Comm.Layers;

using TammMobile.Comm.Modbus.Layers;
using TammMobile.Comm.Modbus;

namespace TammMobile.Comm.Tasks.Modbus.FIO.MiniDL
{
    public abstract class TMDeviceActivityTaskBaseForMiniDL<TResult> : TMDeviceActivityTaskBaseForFIO<TResult>
    {
        public DeviceActivityTaskBaseForMiniDL(ModbusDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected void PerformCommunicationTestOperation()
        {
            IDeviceOperation opeCommTest = Activity.CurrentSequence.Add(DeviceOperationKind.TCO_A);
            OnProgressChanged(opeCommTest.Description, 100);
            ITaskResult<ModbusFieldBase[]> taskResult = PerformOperation(opeCommTest);
        }
    }
}