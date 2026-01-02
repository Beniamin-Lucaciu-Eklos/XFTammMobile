using TammMobile.Common.Extensions;
using TammMobile.Common.Apm;
using TammMobile.Common.WorkOrder;



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Common.Comm.Layers;

using TammMobile.Comm.Modbus.Layers;
using TammMobile.Comm.Modbus;
using TammMobile.Comm.MiniDL.Layers;

namespace TammMobile.Comm.Tasks.Modbus.FIO
{
    public abstract class TMDeviceActivityTaskBaseForFIO<TResult> : TMDeviceActivityTaskBase<ModbusFieldBase, ModbusSettings, TResult>
    {
        public DeviceActivityTaskBaseForFIO(ModbusDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            Adapter = adapter;
        }

        public new ModbusDeviceAdapter Adapter { get; protected set; }

        public override ITaskResult<ModbusFieldBase[]> PerformOperation(IDeviceOperation deviceOperation, ModbusFieldBase targetAttribute)
        {
            ITaskResult<ModbusFieldBase[]> taskResult = null;

            if (!TammMobileDebug.CommunicationDemo)
            {
                if (deviceOperation.OperationActionKind == DeviceOperationActionKind.Write || deviceOperation.OperationActionKind == DeviceOperationActionKind.Action)
                {
                    targetAttribute.SetValue(this.Activity.Device, this.Activity.ValuesForWriting);

                    ChangeSlaveAndConnectIfNeeded(targetAttribute.Slave);
                    taskResult = Adapter.Talker.Write(Adapter.CurrentSettings, Adapter.Device, targetAttribute);
                }
                else
                {
                    ChangeSlaveAndConnectIfNeeded(targetAttribute.Slave);
                    taskResult = Adapter.Talker.Read(Adapter.CurrentSettings, Adapter.Device, targetAttribute);
                }

                Exception exOperation = GetOperationException(taskResult);
                Exception exAcknowledge = null;

                if (deviceOperation.OperationActionKind == DeviceOperationActionKind.Write || deviceOperation.OperationActionKind == DeviceOperationActionKind.Action)
                    exAcknowledge = targetAttribute.AcknowledgeWriting(this.Activity.Device, this.Activity.ValuesForWriting, exOperation);
                else if (deviceOperation.OperationActionKind == DeviceOperationActionKind.Read)
                    exAcknowledge = targetAttribute.AknowledgeReading(this.Activity.Device, exOperation);

                if (exOperation == null && exAcknowledge != null)
                    taskResult = new TaskResult<ModbusFieldBase[]>(new ModbusFieldBase[] { targetAttribute }, false, exAcknowledge);
            }
            else
            {
                if (deviceOperation.OperationActionKind == DeviceOperationActionKind.Write || deviceOperation.OperationActionKind == DeviceOperationActionKind.Action)
                {
                    if (Activity.Device.Model.Kind == DeviceModelKind.FiorentiniExplorerMiniDL
                        || Activity.Device.Model.Kind == DeviceModelKind.FiorentiniExplorerMiniEvcd)
                    {
                        targetAttribute.SetValue(MiniDLDemoValuesStore.Instance.Values, this.Activity.ValuesForWriting);
                        targetAttribute.AcknowledgeWriting(Activity.Device, Activity.ValuesForWriting, null);
                        targetAttribute.AcknowledgeWriting(MiniDLDemoValuesStore.Instance.Values, Activity.ValuesForWriting, null);
                    }
                }

                taskResult = new TaskResult<ModbusFieldBase[]>(new ModbusFieldBase[] { targetAttribute }, false, null);
            }

            AssignOperationResult(deviceOperation, taskResult);

            return taskResult;
        }

        public override ITaskResult<ModbusFieldBase[]> PerformOperation(IDeviceOperation deviceOperation)
        {
            ITaskResult<ModbusFieldBase[]> result = null;

            foreach (var fi in deviceOperation.OperationInfo.SupportedFieldsInfosBy(Adapter.Device.Model))
            {
                IDeviceField fld = fi.CreateField(Adapter.Device);

                result = PerformOperation(deviceOperation, (ModbusFieldBase)fld);

                //Se fallisce una lettura di una operazione complessa è giusto continuare il ciclo
                //Solo nelle scritture si blocca o execute
                if (deviceOperation.OperationActionKind != DeviceOperationActionKind.Read && deviceOperation.OperationActionKind != DeviceOperationActionKind.ReadWithAccessParameters && !result.Outcome.First().IsValid)
                    break;
            }

            return result;
        }

        protected void ChangeSlaveAndConnectIfNeeded(ModbusSlave slave)
        {
            if (Adapter.CurrentSettings.Slave != slave)
            {
                var physicalSettings = new PhysicalConnectionSettings(() => ModbusDeviceAdapter.DefaultBaudRate, () => ModbusDeviceAdapter.DefaultStopBits, () => ModbusDeviceAdapter.DefaultHandshake);
                Adapter.CurrentSettings = new ModbusSettings(Adapter.Device, Adapter.CurrentSettings.ModbusMode,
                                                                Adapter.CurrentSettings.Timeout, Adapter.CurrentSettings.ConnectionRetries,
                                                                physicalSettings, Adapter.Device.Keys.KEYT, slave,
                                                                () => Adapter.Device.Model.KeepConnectionOpened,
                                                                () => Adapter.Device.Model.KeepPhysicalLayerOpened);
                Adapter.ConnectTalker();
            }
        }

        protected override string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, ModbusFieldBase taskProperty)
        {
            return this.Adapter.GetDetailedOutcomeDescription(deviceOperation, taskProperty, this.Activity.ValuesForWriting);
        }
    }
}