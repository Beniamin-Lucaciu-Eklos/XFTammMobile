using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.ItronGallus
{
    public class SacCommunicationTestForItronGallusCellDLMSLLSCPActivityTask : DeviceActivityTaskForDlms
    {
        private bool _mustDelay;
        private DeviceSacConnectionInfo _deviceSacConnectionBeforeTest;
        private DeviceSacConnectionInfo _deviceSacConnectionAfterTest;
        private bool _isCritical;

        public SacCommunicationTestForItronGallusCellDLMSLLSCPActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _isCritical = isCritical;
        }

        public void SetDelayOnExecution(bool mustDelay)
        {
            _mustDelay = mustDelay;
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            IDeviceOperation opeStartTest = Activity.CurrentSequence.Add(DeviceOperationKind.TCO_A);
            opeStartTest.IsStartCommunicationTest = true;
            opeStartTest.IsCritical = _isCritical;
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartComunicationTest")))
                    throw new TaskCanceledException();

                if (_mustDelay)
                {
                    await WaitWithProgressAsync(5, ClientResources.GetResourceString("StartComunicationTest"))
                        .ConfigureAwait(false);
                }

                _deviceSacConnectionBeforeTest = GetLastDeviceConnectionWithSac(ClientResources.GetResourceString("CheckingDeviceConnectionsOnSacBeforeTest"));

                await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken)
                    .ConfigureAwait(false);

                await PerformOperationAsync(opeStartTest).ConfigureAwait(false);

                //Non valutare l'esito dell'avvio del test perchè il dispositivo avvia la chiamata ma va in stabilized

                if (!Activity.Device.Model.Supports(TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST_RESULT_BY_MDM))
                {
                    opeStartTest.SetResult(opeStartTest.Result, true, ClientResources.GetResourceString("TestCommWithOnlyMDMCheckOutcomeUnverifiable"));
                }
                else
                {
                    await WaitWithProgressAsync(Activity.Device.Model.CommParameters.CommunicationTestAfterWritingDelaySecs, ClientResources.GetResourceString("CommunicationTestInProgress"))
                        .ConfigureAwait(false);

                    IDeviceOperation opeCheckCommTest = CreateTemporarySequence().Add(DeviceOperationKind.COM_G);
                    await CheckTestResultsAsync(opeCheckCommTest).ConfigureAwait(false);
                    opeStartTest.SetResult(opeCheckCommTest.Result, true, opeCheckCommTest.ResultDescription, opeCheckCommTest.ResultShortDescription);
                }

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                opeStartTest.SetResultException(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        private async Task CheckTestResultsAsync(IDeviceOperation opeCheckCommTest)
        {
            try
            {
                int? wakeUpDurationMin = Activity.Device.WakeUpDurationMinutes.Value;
                int cycleCount = wakeUpDurationMin.HasValue ? (wakeUpDurationMin.Value * 12 + 10)
                    : ((Activity.Device.Model.WakeUpDurationMinutes.HasValue ? Activity.Device.Model.WakeUpDurationMinutes.Value : 5) * 12 + 10);

                ITMDevice device = Activity.Device;
                IDeviceModel model = device.Model;

                for (int i = 1; i <= cycleCount; i++)
                {
                    if (!_deviceSacConnectionBeforeTest.IsWebRequestValid)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("TestCommWithOnlyMDMCheckOutcomeUnverifiable"));
                        return;
                    }

                    _deviceSacConnectionAfterTest = GetLastDeviceConnectionWithSac(ClientResources.GetResourceString("CheckingDeviceConnectionsOnSacAfterTest"));

                    if (HasDeviceBeenConnectedWithSac())
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, GetCommunicationResultEndedSuccessfullyInfoMessage());
                        return;
                    }

                    string waitMessage = ClientResources.GetResourceString("CommunicationTestInProgress");
                    await WaitWithProgressAsync(5, waitMessage).ConfigureAwait(false);
                }

                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));
            }
            catch (Exception ex)
            {
                opeCheckCommTest.SetResultException(ex);
            }
        }

        private DeviceSacConnectionInfo GetLastDeviceConnectionWithSac(string progressDescription)
        {
            try
            {
                if (IsCheckResultsBySacApplicable())
                {
                    if (!CanPerform(progressDescription))
                        throw new TaskCanceledException();

                    //WebServiceOutcome<MDMCollegamento[]> outcome = Adapter.AMMService.GetElencoCollegamentiOdierni(Adapter.Device, true);
                    //return new DeviceSacConnectionInfo(outcome.Result.With(x => x.FirstOrDefault()), outcome.Outcome == DataOutcomes.Success);
                    //TMBL TODO
                    throw new NotImplementedException();
                }
                else
                    return new DeviceSacConnectionInfo(null, false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                return new DeviceSacConnectionInfo(null, false);
            }
        }

        private bool HasDeviceBeenConnectedWithSac()
        {
            //TMBL TODO
            throw new NotImplementedException();
            //DateTime dtBeforeTest = _deviceSacConnectionBeforeTest is not null && _deviceSacConnectionBeforeTest.IsWebRequestValid && _deviceSacConnectionBeforeTest.Connection is not null ? _deviceSacConnectionBeforeTest.Connection.Data : DateTime.Now.AddDays(-1);
            //DateTime dtAfterTest = _deviceSacConnectionAfterTest is not null && _deviceSacConnectionAfterTest.IsWebRequestValid && _deviceSacConnectionAfterTest.Connection is not null ? _deviceSacConnectionAfterTest.Connection.Data : dtBeforeTest;
            //return dtAfterTest != dtBeforeTest;
        }

        private bool IsCheckResultsBySacApplicable()
        {
            //TMBL TODO
            throw new NotImplementedException();
            //return !Adapter.Device.SupplyPointCode.IsNullOrWhiteSpace()
            //        && Adapter.Device.Model.Supports(ModelParam.MDM_SAC_COMM_TEST_RESULT)
            //        && Adapter.AMMService.IsSacModuleEnabled
            //        && Adapter.AMMService.Status == WebServiceStatus.Online;
        }

        private string GetCommunicationResultEndedSuccessfullyInfoMessage()
        {
            //TMBL TODO
            throw new NotImplementedException();
            //string infoMask = ClientResources.GetResourceString("TestCommWithOnlyMDMCheckOutcomeSuccessful");
            //return string.Format(infoMask, _deviceSacConnectionAfterTest.Connection.Data.ToString(DateTimeExtensions.FullDateTimeFormatString));
        }

        private class DeviceSacConnectionInfo
        {
            public DeviceSacConnectionInfo(MDMCollegamento connection, bool isWebRequestValid)
            {
                Connection = connection;
                IsWebRequestValid = isWebRequestValid;
            }

            public MDMCollegamento Connection { get; private set; }
            public bool IsWebRequestValid { get; private set; }

            public class MDMCollegamento
            {
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}