using TammMobile.Comm.MiniDL.Layers;
using TammMobile.Comm.Modbus;
using TammMobile.Comm.Modbus.Layers;
using TammMobile.Common;
using TammMobile.Common.Apm;




using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Modbus.FIO.MiniDL
{
    public class ReadDeviceContentForMiniDLActivityTask : TMDeviceActivityTaskBaseForMiniDL<Exception>
    {
        public ReadDeviceContentForMiniDLActivityTask(ModbusDeviceAdapter adapter, IDeviceActivity activity)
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

                PrepareDefaultValues();
                PreparePendingOperations();
                PerformPendingSequenceOperations();

                if (TammMobileDebug.CommunicationDemo)
                    MiniDLDemoValuesStore.Instance.AcknowledgeReading(Activity.Device);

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

        protected override void PrepareDefaultValues()
        {
            IDeviceReadingData valuesForReading = Activity.Device;

            switch (Activity.CurrentSequence.ID)
            {
                case SequenceModelParam.SequenceDefault:
                    PrepareDefaultValuesForDefaultSequence();
                    break;

                case SequenceModelParam.SequenceReadDiagnosticsAdvancedMiniDL:
                    PrepareDefaultValuesForAdvancedSequence();
                    break;

                default:
                    throw new NotImplementedException("Invalid Sequence ID " + Activity.CurrentSequence.ID.ToString());
            }
        }

        protected override void PreparePendingOperations()
        {
            switch (Activity.CurrentSequence.ID)
            {
                case SequenceModelParam.SequenceDefault:
                    PrepareDefaultPendingOperations();
                    break;

                case SequenceModelParam.SequenceReadDiagnosticsAdvancedMiniDL:
                    PrepareAdvancedPendingOperations();
                    break;

                default:
                    throw new NotImplementedException("Invalid Sequence ID " + Activity.CurrentSequence.ID.ToString());
            }
        }

        private void PrepareDefaultValuesForDefaultSequence()
        {
            IDeviceReadingData valuesForReading = Activity.Device;

            valuesForReading.QB.UnitMeasure = UnitMeasure.Mc;
            valuesForReading.QM.UnitMeasure = UnitMeasure.Mc;
            valuesForReading.VB.UnitMeasure = UnitMeasure.SMc;
            valuesForReading.VE.UnitMeasure = UnitMeasure.SMc;
            valuesForReading.VM.UnitMeasure = UnitMeasure.Mc;
            valuesForReading.MiniDL.FlowComputer.VolumesVMSet.UnitMeasure = UnitMeasure.Mc;
            valuesForReading.VME.UnitMeasure = UnitMeasure.Mc;
        }

        private void PrepareDefaultPendingOperations()
        {
            DeviceOperationKind[] operationsInRightOrder = new DeviceOperationKind[]
            {
                //Slave 1
                DeviceOperationKind.FWH_G,
                DeviceOperationKind.FWL_G,
                DeviceOperationKind.SRN_G,
                DeviceOperationKind.STA_G,
                DeviceOperationKind.DCO_G,
                DeviceOperationKind.PTC_G,
                DeviceOperationKind.DST_G,
                DeviceOperationKind.CLO_G,
                DeviceOperationKind.LGS_G,
                DeviceOperationKind.BRE_G,
                DeviceOperationKind.BRM_G,
                DeviceOperationKind.GAS_G,
                DeviceOperationKind.DIV_G,
                DeviceOperationKind.ADB_R,
                DeviceOperationKind.EDB_R,
                DeviceOperationKind.UMS_G,
              
                //Slave 2
                DeviceOperationKind.S1T_G,
                DeviceOperationKind.S1V_G,
                DeviceOperationKind.S1S_G,
                DeviceOperationKind.S2T_G,
                DeviceOperationKind.S2V_G,
                DeviceOperationKind.S2S_G,
                DeviceOperationKind.LT1_G,
                DeviceOperationKind.UT1_G,
                DeviceOperationKind.LT2_G,
                DeviceOperationKind.UT2_G,
                DeviceOperationKind.PIV_G,
                
                //3, 4, 5
                DeviceOperationKind.LGI_G,

                // Slave 6
                DeviceOperationKind.DES_G,
                DeviceOperationKind.GSM_G,
                DeviceOperationKind.CAS_G,
                DeviceOperationKind.CAL_G,
                DeviceOperationKind.APN_G,
                DeviceOperationKind.PIN_G,
                DeviceOperationKind.PPP_G,
                DeviceOperationKind.AL1_G,
                DeviceOperationKind.AL2_G,
                DeviceOperationKind.RCS_G,
                DeviceOperationKind.ICC_G,
                DeviceOperationKind.TEL_G,
                DeviceOperationKind.CLV_G,
                
                // Slave 8
                DeviceOperationKind.QBI_G,
                DeviceOperationKind.QMI_G,
                DeviceOperationKind.TVB_G,
                DeviceOperationKind.TVM_G,
                DeviceOperationKind.TVA_G,
                DeviceOperationKind.DAN_G,
            };

            foreach (var ope in operationsInRightOrder)
                Activity.CurrentSequence.AddIfSupported(ope);
        }

        private void PrepareDefaultValuesForAdvancedSequence()
        {
            IDeviceReadingData valuesForReading = Activity.Device;

            valuesForReading.MiniDL.PressureUnit.SetValue(UnitMeasure.PressureBar);
        }

        private void PrepareAdvancedPendingOperations()
        {
            DeviceOperationKind[] operationsInRightOrder = new DeviceOperationKind[]
            {
                //Slave 1
                DeviceOperationKind.PTC_G,
                DeviceOperationKind.UMS_G,

                //Slave 2
                DeviceOperationKind.DO1_G,
                DeviceOperationKind.DO2_G,
                
                // Slave 6
                DeviceOperationKind.DIA_G,

                // Slave 8
                DeviceOperationKind.DAN_G,
            };

            foreach (var ope in operationsInRightOrder)
                Activity.CurrentSequence.AddIfSupported(ope);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
