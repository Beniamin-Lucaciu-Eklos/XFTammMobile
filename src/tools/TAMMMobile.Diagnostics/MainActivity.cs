using System;
using System.Text;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using TammMobile.Core.Activities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace TAMMMobile.Diagnostics
{
    [Activity(Label = "@string/app_name")]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        public const int FilePickingRequestCode = 3001;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_main);

            var toolbar = FindViewById<AndroidX.AppCompat.Widget.Toolbar>(Resource.Id.toolbar);
            SetSupportActionBar(toolbar);

            var btnTestSupplyActivation = FindViewById<Button>(Resource.Id.btnTestSupplyActivation);
            btnTestSupplyActivation.Click += BtnTestSupplyActivation_Click;

            var btnTestSupplyDisconnection = FindViewById<Button>(Resource.Id.btnTestSupplyDisconnection);
            btnTestSupplyDisconnection.Click += BtnTestSupplyDisconnection_Click;

            var btnTestContractDataVariations = FindViewById<Button>(Resource.Id.btnTestContractDataVariations);
            btnTestContractDataVariations.Click += BtnTestContractDataVariations_Click;

            var btnTestAccountTransfer = FindViewById<Button>(Resource.Id.btnTestAccountTransfer);
            btnTestAccountTransfer.Click += BtnTestAccountTransfer_Click;

            var btnTestDeviceReprogramming = FindViewById<Button>(Resource.Id.btnTestDeviceReprogramming);
            btnTestDeviceReprogramming.Click += BtnTestDeviceReprogramming_Click;

            var btnTestDataReading = FindViewById<Button>(Resource.Id.btnTestDataReading);
            btnTestDataReading.Click += BtnTestDataReading_Click;

            var btnTestSupplyReductionForArrearage = FindViewById<Button>(Resource.Id.btnTestSupplyReductionForArrearage);
            btnTestSupplyReductionForArrearage.Click += BtnTestSupplyReductionForArrearage_Click;

            var btnTestSupplyDisconnectionForArrearage = FindViewById<Button>(Resource.Id.btnTestSupplyDisconnectionForArrearage);
            btnTestSupplyDisconnectionForArrearage.Click += BtnTestSupplyDisconnectionForArrearage_Click;

            var btnTestSupplyActivationPostArrearage = FindViewById<Button>(Resource.Id.btnTestSupplyActivationPostArrearage);
            btnTestSupplyActivationPostArrearage.Click += BtnTestSupplyActivationPostArrearage_Click;

            var btnTestInstallation = FindViewById<Button>(Resource.Id.btnTestInstallation);
            btnTestInstallation.Click += BtnTestInstallation_Click;

            var btnTestRemoval = FindViewById<Button>(Resource.Id.btnTestRemoval);
            btnTestRemoval.Click += BtnTestRemoval_Click;

            var btnTestShifting = FindViewById<Button>(Resource.Id.btnTestShifting);
            btnTestShifting.Click += BtnTestShifting_Click;

            var btnTestSubstitution = FindViewById<Button>(Resource.Id.btnTestSubstitution);
            btnTestSubstitution.Click += BtnTestSubstitution_Click;

            var btnTestSubstitutionWithoutReprogramming = FindViewById<Button>(Resource.Id.btnTestSubstitutionWithoutReprogramming);
            btnTestSubstitutionWithoutReprogramming.Click += BtnTestSubstitutionWithoutReprogramming_Click;

            var btnTestEmergencySubstitution = FindViewById<Button>(Resource.Id.btnTestEmergencySubstitution);
            btnTestEmergencySubstitution.Click += BtnTestEmergencySubstitution_Click;

            var btnTestDiagnosticsReset = FindViewById<Button>(Resource.Id.btnTestDiagnosticsReset);
            btnTestDiagnosticsReset.Click += BtnTestDiagnosticsReset_Click;
        }

        private void StartWorkOrderIntent(Bundle bundleOutcoming)
        {
                Intent intent = new Intent("eu.terranovasoftware.tammmobile.WORK_ORDER");
                intent.PutExtras(bundleOutcoming);
                intent.SetFlags(ActivityFlags.ClearTask);
                StartActivityForResult(intent, 100);
        }

        private void BtnTestIntallation_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.Installation, MdmWorkOrderCode.Installation);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestSupplyActivation_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.SupplyActivation, MdmWorkOrderCode.SupplyActivation);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestSupplyDisconnection_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.SupplyDisconnection, MdmWorkOrderCode.SupplyDisconnection);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestContractDataVariations_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.ContractDataVariations, MdmWorkOrderCode.ContractDataVariations);
            StartWorkOrderIntent(bundleOutcoming);
        }
        private void BtnTestAccountTransfer_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.AccountTransfer, MdmWorkOrderCode.AccountTransfer);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestDeviceReprogramming_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.DeviceReprogramming, MdmWorkOrderCode.DeviceReprogramming);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestDataReading_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.DataReading, MdmWorkOrderCode.DataReading);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestSupplyReductionForArrearage_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.SupplyReductionForArrearage, MdmWorkOrderCode.SupplyReductionForArrearage);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestSupplyDisconnectionForArrearage_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.SupplyDisconnectionForArrearage, MdmWorkOrderCode.SupplyDisconnectionForArrearage);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestSupplyActivationPostArrearage_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.SupplyActivationPostArrearage, MdmWorkOrderCode.SupplyActivationPostArrearage);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestInstallation_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.Installation, MdmWorkOrderCode.Installation);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestRemoval_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.Removal, MdmWorkOrderCode.Removal);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestShifting_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.Shifting, MdmWorkOrderCode.Installation);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestSubstitution_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.Substitution, MdmWorkOrderCode.Installation);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestSubstitutionWithoutReprogramming_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmWorkOrderCode.Removal);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestEmergencySubstitution_Click(object sender, EventArgs e)
        {
            Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode.EmergencySubstitution, MdmWorkOrderCode.Installation);
            StartWorkOrderIntent(bundleOutcoming);
        }

        private void BtnTestDiagnosticsReset_Click(object sender, EventArgs e)
        {
            //Bundle bundleOutcoming = SampleWorkOrderHelper.BuildSampleDirectOutcomingBundle(MdmWorkOrderCode..DiagnosticsReset, MdmWorkOrderCode.DeviceReprogramming);
            //StartWorkOrderIntent(bundleOutcoming);
        }

        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(Resource.Menu.menu_main, menu);
            return true;
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            int id = item.ItemId;
            if (id == Resource.Id.action_settings)
            {
                return true;
            }

            return base.OnOptionsItemSelected(item);
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }

        protected override void OnActivityResult(int requestCode, [GeneratedEnum] Result resultCode, Intent data)
        {
            base.OnActivityResult(requestCode, resultCode, data);
            if (requestCode == 100)
            {
                var label = FindViewById<TextView>(Resource.Id.txtResult);
                if (resultCode != Result.Ok)
                {
                    label.Text = $"Cancel with resultcode: {resultCode}";
                }
                else
                {
                    StringBuilder sbBundleExtras = new StringBuilder();
                    if (data.GetBundleExtra("OUTCOME") != null)
                    {
                        var outcomeBundle = data.GetBundleExtra("OUTCOME");
                        sbBundleExtras.AppendLine("Outcome:");
                        sbBundleExtras.AppendLine($"WORK_ORDER_ID {outcomeBundle?.GetString("WORK_ORDER_ID")}");
                        sbBundleExtras.AppendLine($"WORK_ORDER_EXTERNAL_ID {outcomeBundle?.GetString("WORK_ORDER_EXTERNAL_ID")}");

                        string[] activities = outcomeBundle?.GetStringArray("ACTIVITIES");
                        sbBundleExtras.AppendFormat("ACTIVITIES {0} \n",
                            activities != null ? string.Join(",", activities) : "-");
                        sbBundleExtras.AppendLine($"RAW_CONTENT {outcomeBundle?.GetByteArray("RAW_CONTENT")}");
                    }

                    if (data.GetBundleExtra("DEVICE") != null)
                    {
                        var deviceBundle = data.GetBundleExtra("DEVICE");
                        sbBundleExtras.AppendLine("DEVICE:");
                        sbBundleExtras.AppendLine($"SERIAL_NUMBER {deviceBundle?.GetString("SERIAL_NUMBER")}");
                        sbBundleExtras.AppendLine($"PROTOCOL_CODE {deviceBundle?.GetString("PROTOCOL_CODE")}");
                        sbBundleExtras.AppendLine($"MANUFACTURER {deviceBundle?.GetString("MANUFACTURER")}");
                        sbBundleExtras.AppendLine($"MODEL {deviceBundle?.GetString("MODEL")}");
                        sbBundleExtras.AppendLine($"PRIMARY_ELEMENT_RATIO_TRANSFORMER {deviceBundle?.GetInt("PRIMARY_ELEMENT_RATIO_TRANSFORMER")}");
                        sbBundleExtras.AppendLine($"SECONDARY_ELEMENT_RATIO_TRANSFORMER {deviceBundle?.GetInt("SECONDARY_ELEMENT_RATIO_TRANSFORMER")}");
                    }

                    if (data.GetBundleExtra("READINGS") != null)
                    {
                        var readingsBundle = data.GetBundleExtra("READINGS");
                        sbBundleExtras.AppendLine($"TIMESTAMP {readingsBundle?.GetDouble("TIMESTAMP")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY_T1 {readingsBundle?.GetDouble("ACTIVE_ENERGY_T1")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY_T1 { readingsBundle?.GetDouble("REACTIVE_ENERGY_T1")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER_T1 { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER_T1")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY_T2 { readingsBundle?.GetDouble("ACTIVE_ENERGY_T2")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY_T2 { readingsBundle?.GetDouble("REACTIVE_ENERGY_T2")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER_T2 { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER_T2")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY_T3 { readingsBundle?.GetDouble("ACTIVE_ENERGY_T3")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY_T3 { readingsBundle?.GetDouble("REACTIVE_ENERGY_T3")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER_T3 { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER_T3")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY_T4 { readingsBundle?.GetDouble("ACTIVE_ENERGY_T4")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY_T4 { readingsBundle?.GetDouble("REACTIVE_ENERGY_T4")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER_T4 { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER_T4")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY_T5 { readingsBundle?.GetDouble("ACTIVE_ENERGY_T5")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY_T5 { readingsBundle?.GetDouble("REACTIVE_ENERGY_T5")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER_T5 { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER_T5")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY_T6 { readingsBundle?.GetDouble("ACTIVE_ENERGY_T6")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY_T6 { readingsBundle?.GetDouble("REACTIVE_ENERGY_T6")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER_T6 { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER_T6")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY_INPUT_T1 { readingsBundle?.GetDouble("ACTIVE_ENERGY_INPUT_T1")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY_INPUT_T1 { readingsBundle?.GetDouble("REACTIVE_ENERGY_INPUT_T1")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER_INPUT_T1 { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER_INPUT_T1")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY_INPUT_T2 { readingsBundle?.GetDouble("ACTIVE_ENERGY_INPUT_T2")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY_INPUT_T2 { readingsBundle?.GetDouble("REACTIVE_ENERGY_INPUT_T2")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER_INPUT_T2 { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER_INPUT_T2")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY_INPUT_T3 { readingsBundle?.GetDouble("ACTIVE_ENERGY_INPUT_T3")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY_INPUT_T3 { readingsBundle?.GetDouble("REACTIVE_ENERGY_INPUT_T3")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER_INPUT_T3 { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER_INPUT_T3")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY_INPUT_T4 { readingsBundle?.GetDouble("ACTIVE_ENERGY_INPUT_T4")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY_INPUT_T4 { readingsBundle?.GetDouble("REACTIVE_ENERGY_INPUT_T4")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER_INPUT_T4 { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER_INPUT_T4")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY_INPUT_T5 { readingsBundle?.GetDouble("ACTIVE_ENERGY_INPUT_T5")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY_INPUT_T5 { readingsBundle?.GetDouble("REACTIVE_ENERGY_INPUT_T5")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER_INPUT_T5 { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER_INPUT_T5")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY_INPUT_T6 { readingsBundle?.GetDouble("ACTIVE_ENERGY_INPUT_T6")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY_INPUT_T6 { readingsBundle?.GetDouble("REACTIVE_ENERGY_INPUT_T6")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER_INPUT_T6 { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER_INPUT_T6")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY { readingsBundle?.GetDouble("ACTIVE_ENERGY")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY { readingsBundle?.GetDouble("REACTIVE_ENERGY")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER")}");
                        sbBundleExtras.AppendLine($"ACTIVE_ENERGY_INPUT { readingsBundle?.GetDouble("ACTIVE_ENERGY_INPUT")}");
                        sbBundleExtras.AppendLine($"REACTIVE_ENERGY_INPUT { readingsBundle?.GetDouble("REACTIVE_ENERGY_INPUT")}");
                        sbBundleExtras.AppendLine($"ACTIVE_PEAK_POWER_INPUT { readingsBundle?.GetDouble("ACTIVE_PEAK_POWER_INPUT")}");
                        sbBundleExtras.AppendLine($"MEASURED_VOLUMES_T1 { readingsBundle?.GetDouble("MEASURED_VOLUMES_T1")}");
                        sbBundleExtras.AppendLine($"CONVERTED_VOLUMES_T1 { readingsBundle?.GetDouble("CONVERTED_VOLUMES_T1")}");
                        sbBundleExtras.AppendLine($"MEASURED_VOLUMES { readingsBundle?.GetDouble("MEASURED_VOLUMES")}");
                        sbBundleExtras.AppendLine($"CONVERTED_VOLUMES { readingsBundle?.GetDouble("CONVERTED_VOLUMES")}");
                    }

                    label.Text = sbBundleExtras.ToString();

                }
            }
        }
    }
}
