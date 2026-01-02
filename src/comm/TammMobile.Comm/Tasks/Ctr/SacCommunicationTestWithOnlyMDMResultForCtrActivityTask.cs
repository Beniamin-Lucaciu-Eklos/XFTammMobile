//using System;
//using System.Threading.Tasks;
//using TammMobile.Comm.Ctr;
//using TammMobile.Comm.Ctr.Layers;
//using TammMobile.Core.Activities;
//using TammMobile.Core.Devices;
//using Terranova.CrossPlatform.Core.Abstractions.Tap;
//using ClientResources = TammMobile.Resources.ResourcesHelper;

//namespace TammMobile.Comm.Tasks.Ctr
//{
//    public class SacCommunicationTestWithOnlyMDMCheckForCtrActivityTask : DeviceActivityTaskForCtr
//    {
//        private bool _mustDelay;
//        private readonly bool _isCritical;

//        public SacCommunicationTestWithOnlyMDMCheckForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
//            : base(adapter, activity)
//        {
//            _isCritical = isCritical;
//        }

//        public void SetDelayOnExecution(bool mustDelay)
//        {
//            _mustDelay = mustDelay;
//        }

//        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
//        {
//            IDeviceOperation opeStartTest = Activity.CurrentSequence.Add(DeviceOperationKind.TCO_A);
//            opeStartTest.IsCritical = _isCritical;
//            try
//            {
//                Activity.CurrentSequence.RemoveAll();

//                if (!CanPerform(ClientResources.GetResourceString("StartComunicationTest"), 0))
//                    throw new TaskCanceledException();

//                if (_mustDelay)
//                    await WaitWithProgressAsync(5, ClientResources.GetResourceString("StartComunicationTest")).ConfigureAwait(false);


//                ICtrIdentityData identityData = Adapter.CtrLayer.IdentityData;

//                await Adapter.ConnectAsync(DeviceAssociationKind.Public,
//                                            identityData.Model.KeyC,
//                                            identityData.Model.KeyGarante,
//                                            identityData.Model.User0Password,
//                                            Adapter.Device.CommSessionData.CurrentBaudRate,
//                                            CtrSettings.DefaultStopBits,
//                                            CtrSettings.DefaultOpenTimeout,
//                                            CtrSettings.DefaultResponseTimeout,
//                                            CtrSettings.DefaultCloseTimeout,
//                                            CtrSettings.DefaultRetries,
//                                            false,
//                                            CancellationToken)
//                                .ConfigureAwait(false);

//                try
//                {
//                    await PerformOperationAsync(opeStartTest).ConfigureAwait(false);

//                    if (!Activity.Device.Model.Supports(TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST_RESULT_BY_MDM))
//                    {
//                        opeStartTest.SetResult(opeStartTest.Result, true, opeStartTest.Result == DeviceOperationResult.Successful ? ClientResources.GetResourceString("TestCommWithOnlyMDMCheckOutcomeUnverifiable") : opeStartTest.ResultDescription);
//                    }
//                    else
//                    {
//                        if (opeStartTest.Result == DeviceOperationResult.Successful)
//                        {
//                            await WaitWithProgressAsync(Activity.Device.Model.CommParameters.CommunicationTestAfterWritingDelaySecs, ClientResources.GetResourceString("CommunicationTestInProgress"))
//                            .ConfigureAwait(false);

//                            IDeviceOperation opeCheckCommTest = CreateTemporarySequence().Add(DeviceOperationKind.COM_G);
//                            CheckTestResults(opeCheckCommTest);
//                            opeStartTest.SetResult(opeCheckCommTest.Result, true, opeCheckCommTest.ResultDescription, opeCheckCommTest.ResultShortDescription);
//                        }
//                    }
//                }
//                finally
//                {
//                    await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
//                }

//                return new TrnTaskOutcome<Exception>(null);
//            }
//            catch (Exception ex)
//            {
//                opeStartTest.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
//                Logger.WriteError(ex);

//                try
//                {
//                    await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
//                }
//                catch
//                {
//                    //intentionally empty
//                }

//                return new TrnTaskOutcome<Exception>(ex);
//            }
//        }

//        protected override void PreparePendingOperations()
//        {
//            throw new NotImplementedException();
//        }

//        private void CheckTestResults(IDeviceOperation opeCheckCommTest)
//        {
//            try
//            {
//                int cycleCount = 72;

//                for (int i = 1; i <= cycleCount; i++)
//                {
//                    if (!_deviceSacConnectionBeforeTest.IsWebRequestValid)
//                    {
//                        opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("TestCommWithOnlyMDMCheckOutcomeUnverifiable"));
//                        return;
//                    }

//                    _deviceSacConnectionAfterTest = GetLastDeviceConnectionWithSac(ClientResources.GetResourceString("CheckingDeviceConnectionsOnSacAfterTest"));

//                    if (HasDeviceBeenConnectedWithSac())
//                    {
//                        opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, GetCommunicationResultEndedSuccessfullyInfoMessage());
//                        return;
//                    }

//                    string waitMessage = ClientResources.GetResourceString("CommunicationTestInProgress");
//                    Wait(5, waitMessage);
//                }

//                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));
//            }
//            catch (TaskCanceledException)
//            {
//                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, false, ClientResources.GetResourceString("OperationCanceled"));
//                //intentionally not rethrown
//            }
//            catch (Exception ex)
//            {
//                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
//                throw;
//            }
//        }

//        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
//    }
//}
