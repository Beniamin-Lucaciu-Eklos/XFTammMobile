


using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Common;
using TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Communication;
using TammMobile.Common.Apm;
using TammMobile.Comm.Modbus;
using TammMobile.Comm.Modbus.Methods.FIO.MiniDL;
using TammMobile.Comm.Modbus.Layers;

namespace TammMobile.Comm.Tasks.Modbus.FIO.MiniDL
{
    public class SacCommunicationTestForMiniDLActivityTask : TMDeviceActivityTaskBaseForMiniDL<Exception>
    {
        private MiniDLCommunicationInProgressAttribute _attrCommInProgress;
        private MiniDLCommunicationLastResultAttribute _attrCommResult;
        private bool _isCritical;

        public SacCommunicationTestForMiniDLActivityTask(ModbusDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _attrCommInProgress = new MiniDLCommunicationInProgressAttribute(Activity.Device);
            _attrCommResult = new MiniDLCommunicationLastResultAttribute(Activity.Device);
            _isCritical = isCritical;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            IDeviceOperation opeStartTest = Activity.CurrentSequence.Add(DeviceOperationKind.TCO_A);
            opeStartTest.IsCritical = _isCritical;
            try
            {
                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartComunicationTest"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalker();

                try
                {
                    //EX999: da verificare se serve e in quali versioni del dispositivo restituisce questa informazione
                    //CommunicationInfo lastInfoBeforeCommTest = RetrieveLastCommunicationInfo();

                    PerformOperation(opeStartTest);

                    MiniDLModemCallMethod m = new MiniDLModemCallMethod(Adapter.Device);
                    IDeviceOperation opeReadRecord = CreateTemporarySequence().Add(DeviceOperationKind.DUMMY_G);
                    PerformOperation(opeReadRecord, m);


                    if (opeStartTest.Result == DeviceOperationResult.Successful)
                    {
                        Adapter.DisconnectTalker(Adapter.CurrentSettings);
                        WaitWithProgress(Activity.Device.Model.CommunicationTestAfterWritingDelaySeconds, ClientResources.GetResourceString("CommunicationTestInProgress"));

                        IDeviceOperation opeCheckCommTest = CreateTemporarySequence().Add(DeviceOperationKind.COM_G);
                        ReadTestResults(opeCheckCommTest);
                        opeStartTest.SetResult(opeCheckCommTest.Result, true, opeCheckCommTest.ResultDescription);


                        //CommunicationInfo lastInfoAfterCommTest = RetrieveLastCommunicationInfo();

                        //EX999: da verificare se serve e in quali versioni del dispositivo restituisce questa informazione
                        //Comm.MiniDL.Attributes.Readings.Events.MiniDLEventRecordAttribute e = new Comm.MiniDL.Attributes.Readings.Events.MiniDLEventRecordAttribute(1000, Adapter.Device);
                        //IDeviceOperation opeRead = CreateTemporarySequence().Add(DeviceOperationKind.DUMMY_G);
                        //PerformOperation(opeRead, e);

                        //IDeviceOperation opeCheckCommTest = CreateTemporarySequence().Add(DeviceOperationKind.COM_G);
                        //ReadTestResults(opeCheckCommTest);
                        //opeStartTest.SetResult(opeCheckCommTest.Result, true, opeCheckCommTest.ResultDescription, opeCheckCommTest.ResultShortDescription);
                    }
                }
                finally
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings);
                }

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                try
                {
                    opeStartTest.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                }
                catch
                {
                    //intentionally empty
                }

                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<ModbusSettings>());
                }
                catch
                {
                    //intentionally empty
                }

                TrnLogger.Instance.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        private void ReadTestResults(IDeviceOperation opeCheckCommTest)
        {
            try
            {
                string waitMessage = ClientResources.GetResourceString("CommunicationTestInProgress");

                int cycleCount = 40;

                GsmStatus callStatus = GsmStatus.Undefined;
                CommunicationInfo lastInfo = new CommunicationInfo();

                for (int i = 1; i <= cycleCount; i++)
                {
                    Adapter.ConnectTalker();

                    lastInfo = ReadCommunicationInfo();
                    callStatus = lastInfo.GSMStatus;
                    Adapter.DisconnectTalker(Adapter.CurrentSettings);

                    if (callStatus != GsmStatus.CallInProgress)
                    {
                        if (callStatus == GsmStatus.ErrorOfAccessCommunicationModule
                        || callStatus == GsmStatus.ErrorCommunicationModuleConfiguration
                        || callStatus == GsmStatus.InsufficientField
                        || callStatus == GsmStatus.NoNetworkConnection
                        || callStatus == GsmStatus.NoConnectionWithClient
                        || callStatus == GsmStatus.CallUnsuccessful
                        || callStatus == GsmStatus.ConfigurationError
                        || callStatus == GsmStatus.SIMNotPresent
                        || callStatus == GsmStatus.WrongSIMPIN
                        || callStatus == GsmStatus.WrongCCID)
                        {
                            opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, lastInfo.GetGsmInfoMessage(false));
                            break;
                        }
                        else if (callStatus == GsmStatus.CallSuccessful)
                        {
                            opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, lastInfo.GetGsmInfoMessage(false), ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
                            break;
                        }
                    }

                    IsProgressIndeterminate = true;
                    Wait(13, waitMessage);
                }

                if (callStatus == GsmStatus.Undefined || callStatus == GsmStatus.CallInProgress)
                    opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true,string.Format("{0}\r\n{1}", ClientResources.GetResourceString("OperationTimeout"), lastInfo.GetGsmSignalQualityMessage()), ClientResources.GetResourceString("OperationTimeout"));
            }
            catch (TaskCanceledException)
            {
                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, false, ClientResources.GetResourceString("OperationCanceled"));
                //intentionally not rethrown
            }
            catch (Exception ex)
            {
                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                throw;
            }
        }

        private CommunicationInfo ReadCommunicationInfo()
        {
            IsProgressIndeterminate = false;
            string message = ClientResources.GetResourceString("VerifyInProgress");
            OnProgressChanged(message, 25);

            CommunicationInfo lastInfo = new CommunicationInfo();

            IDeviceSequence sequence = CreateTemporarySequence();
            IDeviceOperation opeRead = sequence.Add(DeviceOperationKind.COM_G);

            MiniDLCommunicationInProgressAttribute attrCommInProgress = new MiniDLCommunicationInProgressAttribute(Adapter.Device);
            PerformOperation(opeRead, attrCommInProgress);
            lastInfo.InProgress = (CommunicationInProgressValue)attrCommInProgress.Value;

            OnProgressChanged(message, 50);

            MiniDLCommunicationLastResultAttribute attrLastResult = new MiniDLCommunicationLastResultAttribute(Adapter.Device);
            PerformOperation(opeRead, attrLastResult);
            lastInfo.GSMStatus = lastInfo.InProgress == CommunicationInProgressValue.InProgress ? GsmStatus.CallInProgress : attrLastResult.Status;

            OnProgressChanged(message, 75);

            /*//EX999: da verificare se serve e in quali versioni del dispositivo restituisce questa informazione
            MiniDLCommunicationLastTimeStartAttribute attrLastTimeStart = new MiniDLCommunicationLastTimeStartAttribute(Adapter.Device);
            PerformOperation(opeRead, attrLastTimeStart);
            lastInfo.LastCommunicationStartTime = attrLastTimeStart.Value;

            MiniDLCommunicationLastTimeEndAttribute attrLastTimeEnd = new MiniDLCommunicationLastTimeEndAttribute(Adapter.Device);
            PerformOperation(opeRead, attrLastTimeEnd);
            lastInfo.LastCommunicationStartTime = attrLastTimeEnd.Value;
            
             MiniDLAlarmRecordAttribute attrAlarmRecord = new MiniDLAlarmRecordAttribute(1000, Adapter.Device);
            PerformOperation(opeRead, attrAlarmRecord);
            lastInfo.LastAlarm = attrAlarmRecord.Value;
            */

            opeRead.ResultDescription = lastInfo.GetGsmInfoMessage(true);

            Wait(2, opeRead.ResultDescription);

            return lastInfo;
        }

        private void PerformUnsafeOperation(IDeviceOperation ope, ModbusFieldBase targetAttribute)
        {
            PerformOperation(ope, targetAttribute);
            if (ope.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(ope.ResultDescription);
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }

        private enum CommunicationInProgressValue
        {
            None = 0,
            InProgress,
        }

        private class CommunicationInfo
        {
            public CommunicationInProgressValue InProgress { get; set; }

            public DateTime LastCommunicationStartTime { get; set; }

            public DateTime LastCommunicationEndTime { get; set; }

            public GsmStatus GSMStatus { get; set; }

            public ushort GsmSignalPercent { get; set; }

            public MiniDLAlarm LastAlarm { get; set; }

            public string GetGsmInfoMessage(bool inOneLine)
            {
                string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
                string gsmSignalInfoMask = ClientResources.GetResourceString("GsmSignalInfoMask");

                string message = string.Format(gsmStatusInfoMask, RETIAMM.Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(GSMStatus));

                message += inOneLine ? ", " : "\r\n";

                message += GetGsmSignalQualityMessage();

                return message;
            }

            public string GetGsmSignalQualityMessage()
            {
                string gsmSignalInfoMask = ClientResources.GetResourceString("GsmSignalInfoMask");
                string message = string.Format(gsmSignalInfoMask, GsmSignalPercent);
                message += "%";

                return message;
            }
        }
    }
}