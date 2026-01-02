using Android.App;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using TammMobile.Core.Mdm.WorkOrders;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Xamarin.Essentials;
using ToolBar = AndroidX.AppCompat.Widget.Toolbar;

namespace TAMMMobile.Diagnostics
{

    [Activity(Label = "@string/app_name")]
    public class AppToAppIncomingDataBuilderEditorActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        public const string TammMobileBroadcastReceiverIntentAction = "eu.terranovasoftware.tammmobile.Diagnostics";

        private Spinner _spinnerActivityCodes;
        private static string[] _activityCodes = new string[] {
            MdmWorkOrderCode.AccountTransfer,
            MdmWorkOrderCode.ContractDataVariations,
            MdmWorkOrderCode.DataReading,
            MdmWorkOrderCode.DeviceReprogramming,
           // MdmWorkOrderCode.DiagnosticsReset,
            MdmWorkOrderCode.Installation,
            MdmWorkOrderCode.Removal,
            MdmWorkOrderCode.SupplyActivation,
            MdmWorkOrderCode.SupplyActivationPostArrearage,
            MdmWorkOrderCode.SupplyDisconnection,
            MdmWorkOrderCode.SupplyDisconnectionForArrearage,
            MdmWorkOrderCode.SupplyReductionForArrearage, //OLD TammMobileActivityCode
            MdmCommandCode.TariffReprogramming
        };
        private TammMobileBroadcastReceiver _tammMobileBroadcastReceiver;
        private EditText _editTammMobileBroadcastOutcomeResult;
        private ScrollView _scrollViewContent;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            try
            {
                //  _storageAccessService = new StorageAccessService();
                base.OnCreate(savedInstanceState);

                RegisterTammMobileBroadcastReceiver();

                SetContentView(Resource.Layout.activity_incoming_builder_editor);

                var toolbar = FindViewById<ToolBar>(Resource.Id.toolbar);
                SetSupportActionBar(toolbar);

                _scrollViewContent = FindViewById<ScrollView>(Resource.Id.scrollViewContent);

                _spinnerActivityCodes = FindViewById<Spinner>(Resource.Id.spinnerActivityCodes);
                _spinnerActivityCodes.Adapter = new ArrayAdapter<string>(this, Android.Resource.Layout.SimpleListItem1, _activityCodes);

                var btnSendIntentToTamm = FindViewById<Button>(Resource.Id.btnSendIntentToTamm);
                btnSendIntentToTamm.Click += BtnSendIntentToTamm_Click;

                _editTammMobileBroadcastOutcomeResult = FindViewById<EditText>(Resource.Id.editammMobileBroadcast_outcome_result);

                var btnPickFile = FindViewById<Button>(Resource.Id.btnPickFile);
                btnPickFile.Click += BtnPickFile_Click;

                FillActivityFromLogFileIfNeedIt();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex, b => b.Add($"{nameof(AppToAppIncomingDataBuilderEditorActivity)} - OnCreate method"));
                this.ShowMessage($"{nameof(AppToAppIncomingDataBuilderEditorActivity)} => OnCreate {ex.Message}");
            }
        }

        private void RegisterTammMobileBroadcastReceiver()
        {
            _tammMobileBroadcastReceiver = new TammMobileBroadcastReceiver();
            _tammMobileBroadcastReceiver.ReceivedEnded += TammMobileBroadcastReceiver_ReceivedEnded;
            RegisterReceiver(_tammMobileBroadcastReceiver, new IntentFilter(TammMobileBroadcastReceiverIntentAction));
        }

        private void FillActivityFromLogFileIfNeedIt()
        {
            var jsonAppToAppIncomingData = Intent?.Extras?.GetString(nameof(AppToAppIncomingData));
            if (!jsonAppToAppIncomingData.IsNullOrWhiteSpace())
            {
                var incomingData = jsonAppToAppIncomingData.DeserializeJson<AppToAppIncomingData>(TrnJsonSettings.ForLog);
                if (incomingData != null)
                    AssignValuesFromIncomingData(incomingData);
            }
        }

        private async void BtnPickFile_Click(object sender, EventArgs e)
        {
            try
            {
                var file = await Xamarin.Essentials.FilePicker.PickAsync();
                if (file != null)
                {
                    using (var stream = await file.OpenReadAsync())
                    using (var sr = new System.IO.StreamReader(stream))
                    {
                        var json = await sr.ReadToEndAsync();
                        SetTextToEditText(Resource.Id.editTextWorkOrderJson, json);
                    }
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex, b => b.Add($"{nameof(AppToAppIncomingDataBuilderEditorActivity)} - BtnPickFile_Click method"));
                this.ShowMessage($"{nameof(AppToAppIncomingDataBuilderEditorActivity)} => BtnPickFile_Click {ex.Message}");
            }
        }

        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(Resource.Menu.menu_outcoming_builder_editor, menu);
            return base.OnCreateOptionsMenu(menu);
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            string wfmCode = "fewew34rf34f3434c4crt3cf34cfc34cf34!2132133z21?==818w2110";
            string userNameFromWFA = "gblasini";
            string passwordFromWFA = "Terranova89!";
            string externalCompanyCode = "0025";
            string serialNumber = "08T4E5A2414091854";
            string externalId = "ODL - 163123 - E";
            uint? allowancePowerFromWFA = 655000;
            string protocolCode = "ENEL_1G_GISM";

            AppToAppIncomingData incomingData = new AppToAppIncomingData(WorkForceActivityOrigin.AppToApp)
            {
                SkipActivityOutcomeConfirmationFromUser = true,
                WFMCode = wfmCode,
                UserName = userNameFromWFA,
                Password = passwordFromWFA,
                ExternalCompanyId = externalCompanyCode,
                SerialNumber = serialNumber,
                HesProtocolCode = protocolCode,
                ExternalId = externalId,
                AllowancePower = allowancePowerFromWFA,
                RemovedDeviceInfo = new TammMobileRemovedDeviceInfo
                {
                    SerialNumber = "Sample Test",
                    CurrentReadings = new TammMobileDeviceCurrentReadingsV1
                    {
                        Timestamp = DateTime.Now,
                        ActiveEnergyT1 = 1,
                        ReactiveEnergyT1 = 2,
                        ActivePeakPowerT1 = 2,
                        ActivePeakPowerT1Timestamp = DateTime.Now,
                        ActiveEnergyT2 = 1,
                        ReactiveEnergyT2 = 24.23,
                        ActivePeakPowerT2 = 1,
                        ActivePeakPowerT2Timestamp = DateTime.Now,
                        ActiveEnergyT3 = 1,
                        ReactiveEnergyT3 = 1,
                        ActivePeakPowerT3 = 1,
                        ActivePeakPowerT3Timestamp = DateTime.Now,
                        ActiveEnergyT4 = 1,
                        ReactiveEnergyT4 = 1,
                        ActivePeakPowerT4 = 1,
                        ActivePeakPowerT4Timestamp = DateTime.Now,
                        ActiveEnergyT5 = 1,
                        ReactiveEnergyT5 = 1,
                        ActivePeakPowerT5 = 1,
                        ActivePeakPowerT5Timestamp = DateTime.Now,
                        ActiveEnergyT6 = 1,
                        ReactiveEnergyT6 = 1,
                        ActivePeakPowerT6 = 1,
                        ActivePeakPowerT6Timestamp = DateTime.Now,
                        ActiveEnergyOutputT1 = 1,
                        ReactiveEnergyOutputT1 = 1,
                        ActivePeakPowerOutputT1 = 1,
                        ActivePeakPowerOutputT1Timestamp = DateTime.Now,
                        ActiveEnergyOutputT2 = 1,
                        ReactiveEnergyOutputT2 = 1,
                        ActivePeakPowerOutputT2 = 1,
                        ActivePeakPowerOutputT2Timestamp = DateTime.Now,
                        ActiveEnergyOutputT3 = 1,
                        ReactiveEnergyOutputT3 = 1,
                        ActivePeakPowerOutputT3 = 1,
                        ActivePeakPowerOutputT3Timestamp = DateTime.Now,
                        ActiveEnergyOutputT4 = 1,
                        ReactiveEnergyOutputT4 = 1,
                        ActivePeakPowerOutputT4 = 1,
                        ActivePeakPowerOutputT4Timestamp = DateTime.Now,
                        ActiveEnergyOutputT5 = 1,
                        ReactiveEnergyOutputT5 = 1,
                        ActivePeakPowerOutputT5 = 1,
                        ActivePeakPowerOutputT5Timestamp = DateTime.Now,
                        ActiveEnergyOutputT6 = 1,
                        ReactiveEnergyOutputT6 = 1,
                        ActivePeakPowerOutputT6 = 1,
                        ActivePeakPowerOutputT6Timestamp = DateTime.Now,
                        ActiveEnergy = 1,
                        ReactiveEnergy = 1,
                        ActivePeakPower = 1,
                        ActivePeakPowerTimestamp = DateTime.Now,
                        ActiveEnergyOutput = 1,
                        ReactiveEnergyOutput = 1,
                        ActivePeakPowerOutput = 1,
                        ActivePeakPowerOutputTimestamp = DateTime.Now,
                        MeasuredVolumesT1 = 1,
                        ConvertedVolumesT1 = 1,
                        MeasuredVolumes = 1,
                        ConvertedVolumes = 1,
                    },
                    LastBillingReadings = new TammMobileDeviceBillingReadingsV1
                    {
                        Timestamp = DateTime.Now,
                        ActiveEnergyT1 = 1,
                        ReactiveEnergyT1 = 2,
                        ActivePeakPowerT1 = 2,
                        ActivePeakPowerT1Timestamp = DateTime.Now,
                        ActiveEnergyT2 = 1,
                        ReactiveEnergyT2 = 24.23,
                        ActivePeakPowerT2 = 1,
                        ActivePeakPowerT2Timestamp = DateTime.Now,
                        ActiveEnergyT3 = 1,
                        ReactiveEnergyT3 = 1,
                        ActivePeakPowerT3 = 1,
                        ActivePeakPowerT3Timestamp = DateTime.Now,
                        ActiveEnergyT4 = 1,
                        ReactiveEnergyT4 = 1,
                        ActivePeakPowerT4 = 1,
                        ActivePeakPowerT4Timestamp = DateTime.Now,
                        ActiveEnergyT5 = 1,
                        ReactiveEnergyT5 = 1,
                        ActivePeakPowerT5 = 1,
                        ActivePeakPowerT5Timestamp = DateTime.Now,
                        ActiveEnergyT6 = 1,
                        ReactiveEnergyT6 = 1,
                        ActivePeakPowerT6 = 1,
                        ActivePeakPowerT6Timestamp = DateTime.Now,
                        ActiveEnergyOutputT1 = 1,
                        ReactiveEnergyOutputT1 = 1,
                        ActivePeakPowerOutputT1 = 1,
                        ActivePeakPowerOutputT1Timestamp = DateTime.Now,
                        ActiveEnergyOutputT2 = 1,
                        ReactiveEnergyOutputT2 = 1,
                        ActivePeakPowerOutputT2 = 1,
                        ActivePeakPowerOutputT2Timestamp = DateTime.Now,
                        ActiveEnergyOutputT3 = 1,
                        ReactiveEnergyOutputT3 = 1,
                        ActivePeakPowerOutputT3 = 1,
                        ActivePeakPowerOutputT3Timestamp = DateTime.Now,
                        ActiveEnergyOutputT4 = 1,
                        ReactiveEnergyOutputT4 = 1,
                        ActivePeakPowerOutputT4 = 1,
                        ActivePeakPowerOutputT4Timestamp = DateTime.Now,
                        ActiveEnergyOutputT5 = 1,
                        ReactiveEnergyOutputT5 = 1,
                        ActivePeakPowerOutputT5 = 1,
                        ActivePeakPowerOutputT5Timestamp = DateTime.Now,
                        ActiveEnergyOutputT6 = 1,
                        ReactiveEnergyOutputT6 = 1,
                        ActivePeakPowerOutputT6 = 1,
                        ActivePeakPowerOutputT6Timestamp = DateTime.Now,
                        ActiveEnergy = 1,
                        ReactiveEnergy = 1,
                        ActivePeakPower = 1,
                        ActivePeakPowerTimestamp = DateTime.Now,
                        ActiveEnergyOutput = 1,
                        ReactiveEnergyOutput = 1,
                        ActivePeakPowerOutput = 1,
                        ActivePeakPowerOutputTimestamp = DateTime.Now,
                        MeasuredVolumesT1 = 1,
                        ConvertedVolumesT1 = 1,
                        MeasuredVolumes = 1,
                        ConvertedVolumes = 1,
                    },

                },

                SupplyPointCode = "IT250E04047084",
            };
            string json = null;

            switch (item.ItemId)
            {
                case Resource.Id.action_sample_tariffReprogramming:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.DeviceReprogramming, MdmCommandCode.TariffReprogramming);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmCommandCode.TariffReprogramming;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_accountTransfer:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.AccountTransfer);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.AccountTransfer;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_contractDataVariations:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.ContractDataVariations);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.ContractDataVariations;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_dataReading:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.DataReading);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.DataReading;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_deviceReprogramming:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.DeviceReprogramming);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.DeviceReprogramming;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_diagnosticsReset:
                    //json = BuildSampleWorkOrderJson(MdmWorkOrderCode.DeviceReprogramming);
                    //FillOutcomingWithJson(outcoming, json);
                    //outcoming.ActivityCode = MdmWorkOrderCode.DiagnosticsReset;
                    //AssignValuesFromOutcoming(outcoming);
                    break;

                case Resource.Id.action_sample_emergencySubstitution:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.EmergencySubstitution);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.Installation;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_installation:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.Installation);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.Installation;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_removal:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.Removal);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.Removal;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_shifting:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.Shifting);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.Installation;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_substitution:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.Substitution);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.Installation;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_substitutionWithoutReprogramming:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.SubstitutionWithoutReprogramming);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.Installation;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_supplyActivation:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.SupplyActivation);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.SupplyActivation;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_supplyActivationPostArrearage:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.SupplyActivationPostArrearage);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.SupplyActivationPostArrearage;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_supplyDisconnection:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.SupplyDisconnection);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.SupplyDisconnection;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_supplyDisconnectionForArrearage:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.SupplyDisconnectionForArrearage);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.SupplyDisconnectionForArrearage;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                case Resource.Id.action_sample_supplyReductionForArrearage:
                    json = BuildSampleWorkOrderJson(MdmWorkOrderCode.SupplyReductionForArrearage);
                    FillIncomingDataFromWorkOrderJson(incomingData, json);
                    incomingData.ActivityCode = MdmWorkOrderCode.SupplyReductionForArrearage;
                    AssignValuesFromIncomingData(incomingData);
                    break;

                default:
                    break;
            }
            return base.OnOptionsItemSelected(item);
        }

        private static string BuildSampleWorkOrderJson(string workOrderCode, params string[] activityCodes)
        {
            TammMobileWorkOrderV1 workOrder = new TammMobileWorkOrderV1
            {
                ActivityCodes = new List<string>(),
                Device = new TammMobileWorkOrderDeviceV1
                {
                    SecurityKeys = new TammMobileDeviceSecurityKeysV1
                    {
                        InstallerKey = "MUeTrbzn4h0ZZBYt5buUaj7fi4aJKNgNfiyU8tInuF+87+R4qqbYvW/uZ1oyb0luBF49r8rvmHRt/Q0Lj9+pjTaoCqt5Y6WpwEsLjp2jHywT05WKz12AzU6go302KMNCXnNnGIkP/clrXNT/lDOJkBWJ6IpqE74KhvN+37UWgK1YKRPcDbC/qtoL9ffNdpmuZ8pbjVAv2IX0/bdYKpymA9FLrK4M1c1mlnCzI3UsNEEx7fDKFB1lC1Fgv34gLAjJj9YYdSRDdAtwlBU2A32LrttiSzGANfNa1JAAXT5AmC/ltfKOO2A6SABpFua3TKUOekUObMKX0yiwDp2qqJblCA==",
                        ManagementKey = null,
                        Password = null,
                        Token = "eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTc1ODc5ODY3LCJpYXQiOjE1NzUwMTU4Njd9.gNnULpzLQgKSOFgn5VdNFgdHhL6Z3YBO3lgxwmA11nYqGvgLetRlLQNGLb0d-A9hrC0mbsqhkMEjZWOMYC0PLKfkb8pkSZT-SZQ7OkFc_yhK9DM4EdVQ39OiCqnUjrKB2_k7AOoLDQiHJN7OoQGX0Jz18YdXppNmqM_t-tApp_clMYXsMaLeXLSjGss2ZcB0W9wJjtxNVdPxONd5tWD9vxA7cG83YujExKSeBnEyT47UtmOKZ7d8dVfBFwAFsWkYkB52Iv8ZhlEyz0-WAFVUbF9fPyr03BA3i1RRI8CIQGAJcLHKuSasTJbYhOuT2u-l8XpwEUkEnsFWWJItFAHl_CAf7HvkpbOqHRZBP6JLnfVnXQ_ZyEIS1JhVRA9cnyS5jQXG6qnDMnKdV_eyetwi3DWq_RdLhqujheBq-kckDM9p9nhWGomqA0HZswvcw-cmPcaULAgIacjMaNAEnK3R_-TeAyEDsi0mBlN3VlgUDRKn90HK3MwO4s-t4e87SQV4qfkeETwfIj3KOwRn66mDVF_Ar8LQx98XuPMd_MnuIJqqspkiAnkUZFm0bPQEUvOFjUeeUIsN8nwWsRC3erJlmV1gEsro3TC86KIacxEMDZ3wC25k29-46QeHbU8sMRDyFc9KHFdYxcsuMtQenxa0Bc4qvBB593tnUjSdLVWF-2o"
                    },
                    ModelCode = null,
                    HesProtocolCode = "",
                    RemoteReadingId = "",
                    SerialNumber = "16T9M5C2416614888",
                    Service = MdmServiceKind.Electric
                },
                ExecutionData = new TammMobileWorkOrderExecutionDataV1
                {
                    ExecutionStrategyCode = null,
                    ProgrammingParameters = new TammMobileWorkOrderProgrammingParametersV1
                    {
                        SupplyPointCode = "IT250E04047084",
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        EngagedPowerT1 = 100000,
                        EngagedPowerT2 = 100000,
                        EngagedPowerT3 = 100000,
                        EngagedPowerT4 = 100000,
                        EngagedPowerT5 = 100000,
                        EngagedPowerT6 = 100000,
                        AvailablePowerT1 = 100000,
                        AvailablePowerT2 = 100000,
                        AvailablePowerT3 = 100000,
                        AvailablePowerT4 = 100000,
                        AvailablePowerT5 = 100000,
                        AvailablePowerT6 = 100000,
                        AllowancePower = null,
                        DisconnectableSupply = false,
                        BidirectionalSupply = false,
                        ReductionFactor = 100,
                        SupplyStatus = MdmSupplyStatus.Activated,
                        TariffCode = "EDYM3FM",// EnelHelper.GetDefaultTariffCode(TammMobileDeviceElectricSupplyKind.Unidirectional),
                        MaximumProducedPower = null,
                        DeviceDisplayCustomMessages = new List<string> { "message 1", "message 2", "message 3", "message 4", "message 5" },
                        BillingPeriodicity = 1,//EnelHelper.GetDefaultBillingPeriodicity(),
                        BillingStartDate = DateTime.Now,
                        CalendarCode = null,//EnelHelper.GetDefaultCalendarCode(),
                        DeviceDisplayCode = "0002",
                        LoadProfileSamplingFrequency = 2,
                        SupplyStartDate = DateTime.Now,
                        SupplyEndDate = DateTime.Now.AddDays(1),
                        Tsen = null,//EnelHelper.GetDefaultTsen(),
                        DeviceDisplayCustomerCode = "cc001",
                        DeviceDisplaySupplyContractStartDate = DateTime.Now,
                        DeviceDisplayTraderDescription = "sample device display Trade",
                        DeviceDisplayTraderPhoneNumber = "0000000000000",
                        PegiCode = "001",//EnelHelper.GetDefaultPegiCode(),
                        NetworkConnectionKind = MdmNetworkConnectionKind.ThreePhase230VWithNeutralNetwork
                    },
                    ReadingParameters = new TammMobileWorkOrderReadingParametersV1
                    {
                        Informations = new List<TammMobileWorkOrderReadingParameterInfoV1> {
                            new TammMobileWorkOrderReadingParameterInfoV1 { Code = "001", From = DateTime.Now, To = DateTime.Now.AddDays(1) } }
                    },
                },
                AdditionalDevice = new TammMobileWorkOrderDeviceV1
                {
                    SecurityKeys = new TammMobileDeviceSecurityKeysV1
                    {
                        InstallerKey = "MUeTrbzn4h0ZZBYt5buUaj7fi4aJKNgNfiyU8tInuF+87+R4qqbYvW/uZ1oyb0luBF49r8rvmHRt/Q0Lj9+pjTaoCqt5Y6WpwEsLjp2jHywT05WKz12AzU6go302KMNCXnNnGIkP/clrXNT/lDOJkBWJ6IpqE74KhvN+37UWgK1YKRPcDbC/qtoL9ffNdpmuZ8pbjVAv2IX0/bdYKpymA9FLrK4M1c1mlnCzI3UsNEEx7fDKFB1lC1Fgv34gLAjJj9YYdSRDdAtwlBU2A32LrttiSzGANfNa1JAAXT5AmC/ltfKOO2A6SABpFua3TKUOekUObMKX0yiwDp2qqJblCA==",
                        ManagementKey = null,
                        Password = null,
                        Token = "eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTc1ODc5ODY3LCJpYXQiOjE1NzUwMTU4Njd9.gNnULpzLQgKSOFgn5VdNFgdHhL6Z3YBO3lgxwmA11nYqGvgLetRlLQNGLb0d-A9hrC0mbsqhkMEjZWOMYC0PLKfkb8pkSZT-SZQ7OkFc_yhK9DM4EdVQ39OiCqnUjrKB2_k7AOoLDQiHJN7OoQGX0Jz18YdXppNmqM_t-tApp_clMYXsMaLeXLSjGss2ZcB0W9wJjtxNVdPxONd5tWD9vxA7cG83YujExKSeBnEyT47UtmOKZ7d8dVfBFwAFsWkYkB52Iv8ZhlEyz0-WAFVUbF9fPyr03BA3i1RRI8CIQGAJcLHKuSasTJbYhOuT2u-l8XpwEUkEnsFWWJItFAHl_CAf7HvkpbOqHRZBP6JLnfVnXQ_ZyEIS1JhVRA9cnyS5jQXG6qnDMnKdV_eyetwi3DWq_RdLhqujheBq-kckDM9p9nhWGomqA0HZswvcw-cmPcaULAgIacjMaNAEnK3R_-TeAyEDsi0mBlN3VlgUDRKn90HK3MwO4s-t4e87SQV4qfkeETwfIj3KOwRn66mDVF_Ar8LQx98XuPMd_MnuIJqqspkiAnkUZFm0bPQEUvOFjUeeUIsN8nwWsRC3erJlmV1gEsro3TC86KIacxEMDZ3wC25k29-46QeHbU8sMRDyFc9KHFdYxcsuMtQenxa0Bc4qvBB593tnUjSdLVWF-2o"
                    },
                    ModelCode = null,
                    HesProtocolCode = null,
                    RemoteReadingId = null,
                    SerialNumber = null,
                    Service = MdmServiceKind.Electric
                },
                AdditionalExecutionData = new TammMobileWorkOrderExecutionDataV1
                {
                    ExecutionStrategyCode = null,
                    ProgrammingParameters = new TammMobileWorkOrderProgrammingParametersV1
                    {
                        SupplyPointCode = "IT250E04047084",
                        PrimaryElementRatioTransformer = 125,
                        SecondaryElementRatioTransformer = 5,
                        EngagedPowerT1 = 100000,
                        EngagedPowerT2 = 100000,
                        EngagedPowerT3 = 100000,
                        EngagedPowerT4 = 100000,
                        EngagedPowerT5 = 100000,
                        EngagedPowerT6 = 100000,
                        AvailablePowerT1 = 100000,
                        AvailablePowerT2 = 100000,
                        AvailablePowerT3 = 100000,
                        AvailablePowerT4 = 100000,
                        AvailablePowerT5 = 100000,
                        AvailablePowerT6 = 100000,
                        AllowancePower = null,
                        DisconnectableSupply = false,
                        BidirectionalSupply = false,
                        ReductionFactor = 100,
                        SupplyStatus = MdmSupplyStatus.Disconnected,
                        TariffCode = "EDYB3FM",// EnelHelper.GetDefaultTariffCode(TammMobileDeviceElectricSupplyKind.Bidirectional),
                        MaximumProducedPower = null,
                        DeviceDisplayCustomMessages = new List<string> { "message 1", "message 2", "message 3", "message 4", "message 5" },
                        BillingPeriodicity = 1,//EnelHelper.GetDefaultBillingPeriodicity(),
                        BillingStartDate = DateTime.Now,
                        CalendarCode = null,//EnelHelper.GetDefaultCalendarCode(),
                        DeviceDisplayCode = "0002",
                        LoadProfileSamplingFrequency = 2,
                        SupplyStartDate = DateTime.Now,
                        SupplyEndDate = DateTime.Now.AddDays(1),
                        Tsen = null,//EnelHelper.GetDefaultTsen(),
                        DeviceDisplayCustomerCode = "cc001",
                        DeviceDisplaySupplyContractStartDate = DateTime.Now,
                        DeviceDisplayTraderDescription = "sample device display Trade",
                        DeviceDisplayTraderPhoneNumber = "0000000000000",
                        PegiCode = "001"//EnelHelper.GetDefaultPegiCode()
                    },
                    ReadingParameters = new TammMobileWorkOrderReadingParametersV1
                    {
                        Informations = new List<TammMobileWorkOrderReadingParameterInfoV1> {
                            new TammMobileWorkOrderReadingParameterInfoV1 { Code = "001", From = DateTime.Now, To = DateTime.Now.AddDays(1) } }
                    },
                },
                Id = null,
                CompanyId = "fUkAQRE-MAkqICkkNQ",
                ExternalCompanyCode = "0025",
                ExternalId = "LA19033892",
                ExternalActivityCode = "EV1 - MC1 - C - EL M",
                Code = workOrderCode,
                SupplyPointCode = "IT250E04047084",
                Service = MdmServiceKind.Electric
            };

            activityCodes?.Each(x => workOrder.ActivityCodes.Add(x));

            string workOrderJson = workOrder.SerializeAsJson(TrnJsonSettings.Default);
            return workOrderJson;
        }

        private static void FillIncomingDataFromWorkOrderJson(AppToAppIncomingData incomingData, string json)
        {
            incomingData.RawContent = Encoding.UTF8.GetBytes(json);
            incomingData.WorkOrder = json.DeserializeJson<TammMobileWorkOrderV1>(TrnJsonSettings.Default);
        }

        private void SetTextToEditText(int editTextResourceId, string text)
        {
            FindViewById<EditText>(editTextResourceId).SetText(text, TextView.BufferType.Editable);
        }

        private void AssignValuesFromIncomingData(AppToAppIncomingData inconimgData)
        {
            FindViewById<Switch>(Resource.Id.swSkipActivityOutcomeConfirmationFromUser).Checked = inconimgData.SkipActivityOutcomeConfirmationFromUser;
            FindViewById<Switch>(Resource.Id.swEnableDeviceSecurityKeysDownload).Checked = inconimgData.EnableDeviceSecurityKeysDownload;

            SetTextToEditText(Resource.Id.editTextWFM_CODE, inconimgData.WFMCode);
            SetTextToEditText(Resource.Id.editTextUSERNAME, inconimgData.UserName);
            SetTextToEditText(Resource.Id.editTextPASSWORD, inconimgData.Password);
            SetTextToEditText(Resource.Id.editTextExternalCompanyId, inconimgData.ExternalCompanyId);

            string workOrderJson = inconimgData.RawContent != null ? Encoding.UTF8.GetString(inconimgData.RawContent) : null;
            if (workOrderJson.IsNullOrWhiteSpace() && inconimgData.WorkOrder != null)
                workOrderJson = inconimgData.WorkOrder.SerializeAsJson(TrnJsonSettings.Default);

            SetTextToEditText(Resource.Id.editTextWorkOrderJson, workOrderJson);
            if (!inconimgData.ActivityCode.IsNullOrWhiteSpace())
            {
                int selectionId = _activityCodes.ToList().IndexOf(inconimgData.ActivityCode);
                _spinnerActivityCodes.SetSelection(selectionId);
            }

            SetTextToEditText(Resource.Id.editTextExternalId, inconimgData.ExternalId);

            SetTextToEditText(Resource.Id.editTextDeviceSerialNumber, inconimgData.SerialNumber);
            SetTextToEditText(Resource.Id.editTextHesProtocolCode, inconimgData.HesProtocolCode);


            SetTextToEditText(Resource.Id.editTextRemovedDeviceInfoSerialNumber, inconimgData?.RemovedDeviceInfo.SerialNumber);
            SetValuesFromCurrentReadings(inconimgData.RemovedDeviceInfo?.CurrentReadings);
            SetValuesFromLastBillingReadings(inconimgData.RemovedDeviceInfo?.LastBillingReadings);

            SetTextToEditText(Resource.Id.editTextAllowancePower, inconimgData.AllowancePower?.ToString(CultureInfo.InvariantCulture));

            SetTextToEditText(Resource.Id.editText_ENGAGED_POWER_T1, inconimgData.EngagedPowerT1?.ToString(CultureInfo.InvariantCulture));
            SetTextToEditText(Resource.Id.editText_ENGAGED_POWER_T2, inconimgData.EngagedPowerT2?.ToString(CultureInfo.InvariantCulture));
            SetTextToEditText(Resource.Id.editText_ENGAGED_POWER_T3, inconimgData.EngagedPowerT3?.ToString(CultureInfo.InvariantCulture));
            SetTextToEditText(Resource.Id.editText_ENGAGED_POWER_T4, inconimgData.EngagedPowerT4?.ToString(CultureInfo.InvariantCulture));
            SetTextToEditText(Resource.Id.editText_ENGAGED_POWER_T5, inconimgData.EngagedPowerT5?.ToString(CultureInfo.InvariantCulture));
            SetTextToEditText(Resource.Id.editText_ENGAGED_POWER_T6, inconimgData.EngagedPowerT6?.ToString(CultureInfo.InvariantCulture));


            SetTextToEditText(Resource.Id.editText_AVAILABLE_POWER_T1, inconimgData.AvailablePowerT1?.ToString(CultureInfo.InvariantCulture));
            SetTextToEditText(Resource.Id.editText_AVAILABLE_POWER_T2, inconimgData.AvailablePowerT2?.ToString(CultureInfo.InvariantCulture));
            SetTextToEditText(Resource.Id.editText_AVAILABLE_POWER_T3, inconimgData.AvailablePowerT3?.ToString(CultureInfo.InvariantCulture));
            SetTextToEditText(Resource.Id.editText_AVAILABLE_POWER_T4, inconimgData.AvailablePowerT4?.ToString(CultureInfo.InvariantCulture));
            SetTextToEditText(Resource.Id.editText_AVAILABLE_POWER_T5, inconimgData.AvailablePowerT5?.ToString(CultureInfo.InvariantCulture));
            SetTextToEditText(Resource.Id.editText_AVAILABLE_POWER_T6, inconimgData.AvailablePowerT6?.ToString(CultureInfo.InvariantCulture));
            SetTextToEditText(Resource.Id.editTextSupplyPointCode, inconimgData.SupplyPointCode);

            _editTammMobileBroadcastOutcomeResult.Text = null;
        }

        private void SetValuesFromCurrentReadings(TammMobileDeviceReadingsV1 readings)
        {
            if (readings != null)
            {
                SetTextToEditText(Resource.Id.editTextCurrentReadingsTIMESTAMP, readings.Timestamp.TryPackDateTimeyyyyMMddHHmmss());
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergyT1, readings.ActiveEnergyT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergyT1, readings.ReactiveEnergyOutputT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerT1, readings.ActivePeakPowerT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerT1Timestamp, readings.ActivePeakPowerT1Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergyT2, readings.ActiveEnergyT2?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergyT2, readings.ReactiveEnergyT2?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerT2, readings.ActivePeakPowerT2?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerT2Timestamp, readings.ActivePeakPowerT2Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergyT3, readings.ActiveEnergyT3?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergyT3, readings.ReactiveEnergyT3?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerT3, readings.ActivePeakPowerT3?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerT3Timestamp, readings.ActivePeakPowerT3Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergyT4, readings.ActiveEnergyT4?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergyT4, readings.ReactiveEnergyT4?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerT4, readings.ActivePeakPowerT4?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerT4Timestamp, readings.ActivePeakPowerT4Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergyT5, readings.ActiveEnergyT5?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergyT5, readings.ReactiveEnergyT5?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerT5, readings.ActivePeakPowerT5?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerT5Timestamp, readings.ActivePeakPowerT5Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergyT6, readings.ActiveEnergyT6?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergyT6, readings.ReactiveEnergyT6?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerT6, readings.ActivePeakPowerT6?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerT6Timestamp, readings.ActivePeakPowerT6Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergyOutputT1, readings.ActiveEnergyOutputT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergyOutputT1, readings.ReactiveEnergyOutputT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT1, readings.ActivePeakPowerOutputT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT1Timestamp, readings.ActivePeakPowerOutputT1Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergyOutputT2, readings.ActiveEnergyOutputT2?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergyOutputT2, readings.ReactiveEnergyOutputT2?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT2, readings.ActivePeakPowerOutputT2?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT2Timestamp, readings.ActivePeakPowerOutputT2Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergyOutputT3, readings.ActiveEnergyOutputT3?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergyOutputT3, readings.ReactiveEnergyOutputT3?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT3, readings.ActivePeakPowerOutputT3?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT3Timestamp, readings.ActivePeakPowerOutputT3Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergyOutputT4, readings.ActiveEnergyOutputT4?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergyOutputT4, readings.ReactiveEnergyOutputT4?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT4, readings.ActivePeakPowerOutputT4?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT4Timestamp, readings.ActivePeakPowerOutputT4Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergyOutputT5, readings.ActiveEnergyOutputT5?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergyOutputT5, readings.ReactiveEnergyOutputT5?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT5, readings.ActivePeakPowerOutputT5?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT5Timestamp, readings.ActivePeakPowerOutputT5Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergyOutputT6, readings.ActiveEnergyOutputT6?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergyOutputT6, readings.ReactiveEnergyOutputT6?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT6, readings.ActivePeakPowerOutputT6?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT6Timestamp, readings.ActivePeakPowerOutputT6Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergy, readings.ActiveEnergy?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergy, readings.ReactiveEnergy?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPower, readings.ActivePeakPower?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerTimestamp, readings.ActivePeakPowerTimestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsActiveEnergyOutput, readings.ActiveEnergyOutput?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsReactiveEnergyOutput, readings.ReactiveEnergyOutput?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutput, readings.ActivePeakPowerOutput?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputTimestamp, readings.ActivePeakPowerOutputTimestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextCurrentReadingsMeasuredVolumesT1, readings.MeasuredVolumesT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsConvertedVolumesT1, readings.ConvertedVolumesT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsMeasuredVolumes, readings.MeasuredVolumes?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextCurrentReadingsConvertedVolumes, readings.ConvertedVolumes?.ToString(CultureInfo.InvariantCulture));
            }
        }

        private void SetValuesFromLastBillingReadings(TammMobileDeviceReadingsV1 readings)
        {
            if (readings != null)
            {
                SetTextToEditText(Resource.Id.editTextBillingReadingsTIMESTAMP, readings.Timestamp.TryPackDateTimeyyyyMMddHHmmss());
                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergyT1, readings.ActiveEnergyT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergyT1, readings.ReactiveEnergyOutputT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerT1, readings.ActivePeakPowerT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerT1Timestamp, readings.ActivePeakPowerT1Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergyT2, readings.ActiveEnergyT2?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergyT2, readings.ReactiveEnergyT2?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerT2, readings.ActivePeakPowerT2?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerT2Timestamp, readings.ActivePeakPowerT2Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergyT3, readings.ActiveEnergyT3?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergyT3, readings.ReactiveEnergyT3?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerT3, readings.ActivePeakPowerT3?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerT3Timestamp, readings.ActivePeakPowerT3Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergyT4, readings.ActiveEnergyT4?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergyT4, readings.ReactiveEnergyT4?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerT4, readings.ActivePeakPowerT4?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerT4Timestamp, readings.ActivePeakPowerT4Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergyT5, readings.ActiveEnergyT5?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergyT5, readings.ReactiveEnergyT5?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerT5, readings.ActivePeakPowerT5?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerT5Timestamp, readings.ActivePeakPowerT5Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergyT6, readings.ActiveEnergyT6?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergyT6, readings.ReactiveEnergyT6?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerT6, readings.ActivePeakPowerT6?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerT6Timestamp, readings.ActivePeakPowerT6Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergyOutputT1, readings.ActiveEnergyOutputT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergyOutputT1, readings.ReactiveEnergyOutputT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT1, readings.ActivePeakPowerOutputT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT1Timestamp, readings.ActivePeakPowerOutputT1Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergyOutputT2, readings.ActiveEnergyOutputT2?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergyOutputT2, readings.ReactiveEnergyOutputT2?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT2, readings.ActivePeakPowerOutputT2?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT2Timestamp, readings.ActivePeakPowerOutputT2Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergyOutputT3, readings.ActiveEnergyOutputT3?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergyOutputT3, readings.ReactiveEnergyOutputT3?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT3, readings.ActivePeakPowerOutputT3?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT3Timestamp, readings.ActivePeakPowerOutputT3Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergyOutputT4, readings.ActiveEnergyOutputT4?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergyOutputT4, readings.ReactiveEnergyOutputT4?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT4, readings.ActivePeakPowerOutputT4?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT4Timestamp, readings.ActivePeakPowerOutputT4Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergyOutputT5, readings.ActiveEnergyOutputT5?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergyOutputT5, readings.ReactiveEnergyOutputT5?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT5, readings.ActivePeakPowerOutputT5?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT5Timestamp, readings.ActivePeakPowerOutputT5Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergyOutputT6, readings.ActiveEnergyOutputT6?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergyOutputT6, readings.ReactiveEnergyOutputT6?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT6, readings.ActivePeakPowerOutputT6?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT6Timestamp, readings.ActivePeakPowerOutputT6Timestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergy, readings.ActiveEnergy?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergy, readings.ReactiveEnergy?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPower, readings.ActivePeakPower?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerTimestamp, readings.ActivePeakPowerTimestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsActiveEnergyOutput, readings.ActiveEnergyOutput?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsReactiveEnergyOutput, readings.ReactiveEnergyOutput?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutput, readings.ActivePeakPowerOutput?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsActivePeakPowerOutputTimestamp, readings.ActivePeakPowerOutputTimestamp.TryPackDateTimeyyyyMMddHHmmss());

                SetTextToEditText(Resource.Id.editTextBillingReadingsMeasuredVolumesT1, readings.MeasuredVolumesT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsConvertedVolumesT1, readings.ConvertedVolumesT1?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsMeasuredVolumes, readings.MeasuredVolumes?.ToString(CultureInfo.InvariantCulture));
                SetTextToEditText(Resource.Id.editTextBillingReadingsConvertedVolumes, readings.ConvertedVolumes?.ToString(CultureInfo.InvariantCulture));
            }
        }

        private void BtnSendIntentToTamm_Click(object sender, EventArgs e)
        {
            Bundle incomingDataBundle = ExtractIncomingDataBundleFromInputs();
            ScrollToOutcomeResult();
            StartWorkOrderIntent(incomingDataBundle);
        }

        private Bundle ExtractIncomingDataBundleFromInputs()
        {
            Bundle incomingDataBundle = new Bundle();

            Bundle bundleExecutionSettings = new Bundle();// EXECUTION_SETTINGS
            var swSkipActivityOutcomeConfirmationFromUser = FindViewById<Switch>(Resource.Id.swSkipActivityOutcomeConfirmationFromUser);
            bundleExecutionSettings.PutBoolean("SKIP_ACTIVITY_OUTCOME_CONFIRMATION_FROM_USER", swSkipActivityOutcomeConfirmationFromUser.Checked);
            var swEnableDeviceSecurityKeysDownload = FindViewById<Switch>(Resource.Id.swEnableDeviceSecurityKeysDownload);
            bundleExecutionSettings.PutBoolean("ENABLE_DEVICE_SECURITY_KEYS_DOWNLOAD", swEnableDeviceSecurityKeysDownload.Checked);
            incomingDataBundle.PutBundle("EXECUTION_SETTINGS", bundleExecutionSettings);

            Bundle bundleSecurity = new Bundle(); //SECURITY
            bundleSecurity.PutString("WFM_CODE", FindViewById<EditText>(Resource.Id.editTextWFM_CODE).Text);
            bundleSecurity.PutString("USERNAME", FindViewById<EditText>(Resource.Id.editTextUSERNAME).Text);
            bundleSecurity.PutString("PASSWORD", FindViewById<EditText>(Resource.Id.editTextPASSWORD).Text);
            bundleSecurity.PutString("EXTERNAL_COMPANY_CODE", FindViewById<EditText>(Resource.Id.editTextExternalCompanyId).Text);
            incomingDataBundle.PutBundle("SECURITY", bundleSecurity);

            Bundle bundleWorkOrder = new Bundle(); //WORK_ORDER
            bundleWorkOrder.PutByteArray("RAW_CONTENT", GetRawContent());
            bundleWorkOrder.PutString("ACTIVITY_CODE", _spinnerActivityCodes.SelectedItem?.ToString());
            bundleWorkOrder.PutString("EXTERNAL_ID", FindViewById<EditText>(Resource.Id.editTextExternalId).Text);
            incomingDataBundle.PutBundle("WORK_ORDER", bundleWorkOrder);

            Bundle bundleDevice = new Bundle(); //DEVICE
            bundleDevice.PutString("SERIAL_NUMBER", FindViewById<EditText>(Resource.Id.editTextDeviceSerialNumber).Text);
            bundleDevice.PutString("HES_PROTOCOL_CODE", FindViewById<EditText>(Resource.Id.editTextHesProtocolCode).Text);
            incomingDataBundle.PutBundle("DEVICE", bundleDevice);

            Bundle bundleRemovedDevice = new Bundle(); //REMOVED_DEVICE
            bundleRemovedDevice.PutString("SERIAL_NUMBER", FindViewById<EditText>(Resource.Id.editTextRemovedDeviceInfoSerialNumber).Text);
            FillBundleRemovedDeviceWithCurrentReadings(bundleRemovedDevice);
            FillBundleRemovedDeviceWithBillingReadings(bundleRemovedDevice);
            incomingDataBundle.PutBundle("REMOVED_DEVICE", bundleRemovedDevice);

            Bundle bundleProgrammingParameters = new Bundle(); //PROGRAMMING_PARAMETERS
            TryPutIntToBundle(bundleProgrammingParameters, "ALLOWANCE_POWER", Resource.Id.editTextAllowancePower);

            TryPutIntToBundle(bundleProgrammingParameters, "ENGAGED_POWER_T1", Resource.Id.editText_ENGAGED_POWER_T1);
            TryPutIntToBundle(bundleProgrammingParameters, "ENGAGED_POWER_T2", Resource.Id.editText_ENGAGED_POWER_T2);
            TryPutIntToBundle(bundleProgrammingParameters, "ENGAGED_POWER_T3", Resource.Id.editText_ENGAGED_POWER_T3);
            TryPutIntToBundle(bundleProgrammingParameters, "ENGAGED_POWER_T4", Resource.Id.editText_ENGAGED_POWER_T4);
            TryPutIntToBundle(bundleProgrammingParameters, "ENGAGED_POWER_T5", Resource.Id.editText_ENGAGED_POWER_T5);
            TryPutIntToBundle(bundleProgrammingParameters, "ENGAGED_POWER_T6", Resource.Id.editText_ENGAGED_POWER_T6);

            TryPutIntToBundle(bundleProgrammingParameters, "AVAILABLE_POWER_T1", Resource.Id.editText_AVAILABLE_POWER_T1);
            TryPutIntToBundle(bundleProgrammingParameters, "AVAILABLE_POWER_T2", Resource.Id.editText_AVAILABLE_POWER_T2);
            TryPutIntToBundle(bundleProgrammingParameters, "AVAILABLE_POWER_T3", Resource.Id.editText_AVAILABLE_POWER_T3);
            TryPutIntToBundle(bundleProgrammingParameters, "AVAILABLE_POWER_T4", Resource.Id.editText_AVAILABLE_POWER_T4);
            TryPutIntToBundle(bundleProgrammingParameters, "AVAILABLE_POWER_T5", Resource.Id.editText_AVAILABLE_POWER_T5);
            TryPutIntToBundle(bundleProgrammingParameters, "AVAILABLE_POWER_T6", Resource.Id.editText_AVAILABLE_POWER_T6);

            bundleProgrammingParameters.PutString("SUPPLY_POINT_CODE", FindViewById<EditText>(Resource.Id.editTextSupplyPointCode).Text);
            incomingDataBundle.PutBundle("PROGRAMMING_PARAMETERS", bundleProgrammingParameters);

            var version = Assembly.GetExecutingAssembly().GetVersion();
            Bundle bundleApplicationInfo = new Bundle();
            bundleApplicationInfo.PutString("HAND_HELD_ID", FindViewById<EditText>(Resource.Id.editTextApplicationInfoHandleId).Text);
            bundleApplicationInfo.PutString("DEVICE_ID", FindViewById<EditText>(Resource.Id.editTextApplicationInfoDeviceId).Text);
            bundleApplicationInfo.PutString("HAND_HELD_INFO", MdmWebApiMappingHelper.BuildV1()?.TrySerializeAsJson(TrnJsonSettings.ForLog));
            bundleApplicationInfo.PutString("APPLICATION_VERSION", version.FullVersion);
            bundleApplicationInfo.PutString("PLATFORM", DeviceInfo.Platform.ToString());
            incomingDataBundle.PutBundle("APPLICATION_INFO", bundleApplicationInfo);

            return incomingDataBundle;
        }

        private void TryPutIntToBundle(Bundle bundle, string bundleKey, int editTextResourceId)
        {
            string value = FindViewById<EditText>(editTextResourceId).Text;
            int? parsedValue = value.TryParseAsInt();
            if (parsedValue != null)
                bundle.PutInt(bundleKey, parsedValue.Value);
        }

        private void TryPutDoubleToBundle(Bundle bundle, string bundleKey, int editTextResourceId)
        {
            string value = FindViewById<EditText>(editTextResourceId).Text;
            double? parsedValue = value.TryParseAsDouble();
            if (parsedValue != null)
                bundle.PutDouble(bundleKey, parsedValue.Value);
        }

        private void FillBundleRemovedDeviceWithCurrentReadings(Bundle bundleRemovedDevice)
        {
            //REMOVAL_READINGS
            Bundle bundleCurrentReadings = new Bundle();
            bundleCurrentReadings.PutString("TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsTIMESTAMP).Text);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY_T1", Resource.Id.editTextCurrentReadingsActiveEnergyT1);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY_T1", Resource.Id.editTextCurrentReadingsReactiveEnergyT1);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER_T1", Resource.Id.editTextCurrentReadingsActivePeakPowerT1);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_T1_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerT1Timestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY_T2", Resource.Id.editTextCurrentReadingsActiveEnergyT2);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY_T2", Resource.Id.editTextCurrentReadingsReactiveEnergyT2);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER_T2", Resource.Id.editTextCurrentReadingsActivePeakPowerT2);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_T2_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerT2Timestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY_T3", Resource.Id.editTextCurrentReadingsActiveEnergyT3);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY_T3", Resource.Id.editTextCurrentReadingsReactiveEnergyT3);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER_T3", Resource.Id.editTextCurrentReadingsActivePeakPowerT3);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_T3_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerT3Timestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY_T4", Resource.Id.editTextCurrentReadingsActiveEnergyT4);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY_T4", Resource.Id.editTextCurrentReadingsReactiveEnergyT4);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER_T4", Resource.Id.editTextCurrentReadingsActivePeakPowerT4);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_T4_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerT4Timestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY_T5", Resource.Id.editTextCurrentReadingsActiveEnergyT5);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY_T5", Resource.Id.editTextCurrentReadingsReactiveEnergyT5);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER_T5", Resource.Id.editTextCurrentReadingsActivePeakPowerT5);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_T5_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerT5Timestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY_T6", Resource.Id.editTextCurrentReadingsActiveEnergyT6);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY_T6", Resource.Id.editTextCurrentReadingsReactiveEnergyT6);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER_T6", Resource.Id.editTextCurrentReadingsActivePeakPowerT6);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_T6_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerT6Timestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY_OUTPUT_T1", Resource.Id.editTextCurrentReadingsActiveEnergyOutputT1);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY_OUTPUT_T1", Resource.Id.editTextCurrentReadingsReactiveEnergyOutputT1);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER_OUTPUT_T1", Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT1);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T1_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT1Timestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY_OUTPUT_T2", Resource.Id.editTextCurrentReadingsActiveEnergyOutputT2);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY_OUTPUT_T2", Resource.Id.editTextCurrentReadingsReactiveEnergyOutputT2);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER_OUTPUT_T2", Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT2);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T2_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT2Timestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY_OUTPUT_T3", Resource.Id.editTextCurrentReadingsActiveEnergyOutputT3);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY_OUTPUT_T3", Resource.Id.editTextCurrentReadingsReactiveEnergyOutputT3);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER_OUTPUT_T3", Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT3);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T3_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT3Timestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY_OUTPUT_T4", Resource.Id.editTextCurrentReadingsActiveEnergyOutputT4);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY_OUTPUT_T4", Resource.Id.editTextCurrentReadingsReactiveEnergyOutputT4);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER_OUTPUT_T4", Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT4);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T4_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT4Timestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY_OUTPUT_T5", Resource.Id.editTextCurrentReadingsActiveEnergyOutputT5);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY_OUTPUT_T5", Resource.Id.editTextCurrentReadingsReactiveEnergyOutputT5);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER_OUTPUT_T5", Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT5);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T5_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT5Timestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY_OUTPUT_T6", Resource.Id.editTextCurrentReadingsActiveEnergyOutputT6);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY_OUTPUT_T6", Resource.Id.editTextCurrentReadingsReactiveEnergyOutputT6);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER_OUTPUT_T6", Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT6);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T6_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputT6Timestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY", Resource.Id.editTextCurrentReadingsActiveEnergy);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY", Resource.Id.editTextCurrentReadingsReactiveEnergy);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER", Resource.Id.editTextCurrentReadingsActivePeakPower);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerTimestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_ENERGY_OUTPUT", Resource.Id.editTextCurrentReadingsActiveEnergyOutput);
            TryPutDoubleToBundle(bundleCurrentReadings, "REACTIVE_ENERGY_OUTPUT", Resource.Id.editTextCurrentReadingsReactiveEnergyOutput);
            TryPutDoubleToBundle(bundleCurrentReadings, "ACTIVE_PEAK_POWER_OUTPUT", Resource.Id.editTextCurrentReadingsActivePeakPowerOutput);
            bundleCurrentReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextCurrentReadingsActivePeakPowerOutputTimestamp).Text);

            TryPutDoubleToBundle(bundleCurrentReadings, "MEASURED_VOLUMES_T1", Resource.Id.editTextCurrentReadingsMeasuredVolumesT1);
            TryPutDoubleToBundle(bundleCurrentReadings, "CONVERTED_VOLUMES_T1", Resource.Id.editTextCurrentReadingsConvertedVolumesT1);
            TryPutDoubleToBundle(bundleCurrentReadings, "MEASURED_VOLUMES", Resource.Id.editTextCurrentReadingsMeasuredVolumes);
            TryPutDoubleToBundle(bundleCurrentReadings, "CONVERTED_VOLUMES", Resource.Id.editTextCurrentReadingsConvertedVolumes);

            bundleRemovedDevice.PutBundle("REMOVAL_READINGS", bundleCurrentReadings);
        }

        private void FillBundleRemovedDeviceWithBillingReadings(Bundle bundleRemovedDevice)
        {
            //LAST_BILLING_READINGS
            Bundle bundleLastBillingReadings = new Bundle();
            bundleLastBillingReadings.PutString("TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsTIMESTAMP).Text);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY_T1", Resource.Id.editTextBillingReadingsActiveEnergyT1);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY_T1", Resource.Id.editTextBillingReadingsReactiveEnergyT1);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER_T1", Resource.Id.editTextBillingReadingsActivePeakPowerT1);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_T1_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerT1Timestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY_T2", Resource.Id.editTextBillingReadingsActiveEnergyT2);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY_T2", Resource.Id.editTextBillingReadingsReactiveEnergyT2);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER_T2", Resource.Id.editTextBillingReadingsActivePeakPowerT2);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_T2_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerT2Timestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY_T3", Resource.Id.editTextBillingReadingsActiveEnergyT3);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY_T3", Resource.Id.editTextBillingReadingsReactiveEnergyT3);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER_T3", Resource.Id.editTextBillingReadingsActivePeakPowerT3);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_T3_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerT3Timestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY_T4", Resource.Id.editTextBillingReadingsActiveEnergyT4);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY_T4", Resource.Id.editTextBillingReadingsReactiveEnergyT4);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER_T4", Resource.Id.editTextBillingReadingsActivePeakPowerT4);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_T4_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerT4Timestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY_T5", Resource.Id.editTextBillingReadingsActiveEnergyT5);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY_T5", Resource.Id.editTextBillingReadingsReactiveEnergyT5);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER_T5", Resource.Id.editTextBillingReadingsActivePeakPowerT5);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_T5_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerT5Timestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY_T6", Resource.Id.editTextBillingReadingsActiveEnergyT6);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY_T6", Resource.Id.editTextBillingReadingsReactiveEnergyT6);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER_T6", Resource.Id.editTextBillingReadingsActivePeakPowerT6);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_T6_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerT6Timestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY_OUTPUT_T1", Resource.Id.editTextBillingReadingsActiveEnergyOutputT1);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY_OUTPUT_T1", Resource.Id.editTextBillingReadingsReactiveEnergyOutputT1);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER_OUTPUT_T1", Resource.Id.editTextBillingReadingsActivePeakPowerOutputT1);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T1_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT1Timestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY_OUTPUT_T2", Resource.Id.editTextBillingReadingsActiveEnergyOutputT2);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY_OUTPUT_T2", Resource.Id.editTextBillingReadingsReactiveEnergyOutputT2);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER_OUTPUT_T2", Resource.Id.editTextBillingReadingsActivePeakPowerOutputT2);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T2_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT2Timestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY_OUTPUT_T3", Resource.Id.editTextBillingReadingsActiveEnergyOutputT3);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY_OUTPUT_T3", Resource.Id.editTextBillingReadingsReactiveEnergyOutputT3);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER_OUTPUT_T3", Resource.Id.editTextBillingReadingsActivePeakPowerOutputT3);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T3_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT3Timestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY_OUTPUT_T4", Resource.Id.editTextBillingReadingsActiveEnergyOutputT4);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY_OUTPUT_T4", Resource.Id.editTextBillingReadingsReactiveEnergyOutputT4);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER_OUTPUT_T4", Resource.Id.editTextBillingReadingsActivePeakPowerOutputT4);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T4_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT4Timestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY_OUTPUT_T5", Resource.Id.editTextBillingReadingsActiveEnergyOutputT5);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY_OUTPUT_T5", Resource.Id.editTextBillingReadingsReactiveEnergyOutputT5);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER_OUTPUT_T5", Resource.Id.editTextBillingReadingsActivePeakPowerOutputT5);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T5_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT5Timestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY_OUTPUT_T6", Resource.Id.editTextBillingReadingsActiveEnergyOutputT6);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY_OUTPUT_T6", Resource.Id.editTextBillingReadingsReactiveEnergyOutputT6);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER_OUTPUT_T6", Resource.Id.editTextBillingReadingsActivePeakPowerOutputT6);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_T6_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerOutputT6Timestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY", Resource.Id.editTextBillingReadingsActiveEnergy);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY", Resource.Id.editTextBillingReadingsReactiveEnergy);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER", Resource.Id.editTextBillingReadingsActivePeakPower);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerTimestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_ENERGY_OUTPUT", Resource.Id.editTextBillingReadingsActiveEnergyOutput);
            TryPutDoubleToBundle(bundleLastBillingReadings, "REACTIVE_ENERGY_OUTPUT", Resource.Id.editTextBillingReadingsReactiveEnergyOutput);
            TryPutDoubleToBundle(bundleLastBillingReadings, "ACTIVE_PEAK_POWER_OUTPUT", Resource.Id.editTextBillingReadingsActivePeakPowerOutput);
            bundleLastBillingReadings.PutString("ACTIVE_PEAK_POWER_OUTPUT_TIMESTAMP", FindViewById<EditText>(Resource.Id.editTextBillingReadingsActivePeakPowerOutputTimestamp).Text);

            TryPutDoubleToBundle(bundleLastBillingReadings, "MEASURED_VOLUMES_T1", Resource.Id.editTextBillingReadingsMeasuredVolumesT1);
            TryPutDoubleToBundle(bundleLastBillingReadings, "CONVERTED_VOLUMES_T1", Resource.Id.editTextBillingReadingsConvertedVolumesT1);
            TryPutDoubleToBundle(bundleLastBillingReadings, "MEASURED_VOLUMES", Resource.Id.editTextBillingReadingsMeasuredVolumes);
            TryPutDoubleToBundle(bundleLastBillingReadings, "CONVERTED_VOLUMES", Resource.Id.editTextBillingReadingsConvertedVolumes);
            bundleRemovedDevice.PutBundle("LAST_BILLING_READINGS", bundleLastBillingReadings);
        }

        private byte[] GetRawContent()
        {
            string json = FindViewById<EditText>(Resource.Id.editTextWorkOrderJson).Text;
            byte[] rawContent = !json.IsNullOrWhiteSpace() ? ExtractValidRawContent(json) : null;
            return rawContent;
        }

        private static byte[] ExtractValidRawContent(string json)
        {
            try
            {
                TammMobileWorkOrderV1 tammMobileWorkOrder = json.DeserializeJson<TammMobileWorkOrderV1>(TrnJsonSettings.Default);
                byte[] rawContent = tammMobileWorkOrder != null ? Encoding.UTF8.GetBytes(tammMobileWorkOrder.SerializeAsJson(TrnJsonSettings.Default)) : null;
                return rawContent;
            }
            catch (Exception)
            {
                //invalid json
                return null;
            }
        }

        private void ScrollToOutcomeResult()
        {
            _scrollViewContent.Post(() =>
            {
                new Java.Lang.Runnable(() =>
                {
                    _scrollViewContent.FullScroll(FocusSearchDirection.Down);
                }).Run();
            });
        }

        private void StartWorkOrderIntent(Bundle incomingDataBundle)
        {
            TrnLogger.Instance.WriteTrace(b => b.Add($"CommunicationWithThirdParty: incomingData bundle is{System.Environment.NewLine}{incomingDataBundle}"));

            Intent intent = new Intent("eu.terranovasoftware.tammmobile.WORK_ORDER");
            intent.PutExtras(incomingDataBundle);
            intent.SetFlags(ActivityFlags.ClearTask);
            StartActivityForResult(intent, 100);
        }

        private void TammMobileBroadcastReceiver_ReceivedEnded(object sender, EventArgs e)
        {
            _editTammMobileBroadcastOutcomeResult.Text = $"{nameof(AppToAppExecutionResult)} : {_tammMobileBroadcastReceiver.AppToAppExecutionResult} "
                + $"\r\n {nameof(TammMobile.TMLogDetail.Request)} : {_tammMobileBroadcastReceiver.Request}";

            Toast.MakeText(this, $"{nameof(TammMobileBroadcastReceiver)} received", ToastLength.Long).Show();
        }

        protected override void OnDestroy()
        {
            if (_tammMobileBroadcastReceiver != null)
                UnregisterReceiver(_tammMobileBroadcastReceiver);
            base.OnDestroy();
        }
    }

    [BroadcastReceiver(Enabled = true, Exported = true)]
    [IntentFilter(new string[] { AppToAppIncomingDataBuilderEditorActivity.TammMobileBroadcastReceiverIntentAction })]
    public class TammMobileBroadcastReceiver : BroadcastReceiver
    {
        public event EventHandler ReceivedEnded;
        public override void OnReceive(Context context, Intent intent)
        {
            AppToAppExecutionResult = intent?.Extras?.GetString(nameof(AppToAppExecutionResult));
            Request = intent?.Extras?.GetString(nameof(TammMobile.TMLogDetail.Request));
            // TammAppErrorMessage = intent?.Extras.GetString(ErrorMessage);
            ReceivedEnded?.Invoke(this, EventArgs.Empty);
        }

        public string AppToAppExecutionResult { get; protected set; }
        public string Request { get; protected set; }
        public string TammAppErrorMessage { get; protected set; }
    }
}