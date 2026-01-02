using System.Collections.Generic;
using Android.OS;

namespace TammMobile.Droid.Services
{
    internal class FakeAndroidPermissions : Xamarin.Essentials.Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions
        {
            get
            {
                var required = new List<(string androidPermission, bool isRuntime)>();

                required.Add(new(Android.Manifest.Permission.Internet, true));
                required.Add(new(Android.Manifest.Permission.AccessNetworkState, true));
                required.Add(new(Android.Manifest.Permission.Nfc, true));
                required.Add(new(Android.Manifest.Permission.NfcPreferredPaymentInfo, true));
                required.Add(new(Android.Manifest.Permission.NfcTransactionEvent, true));

                required.Add(new(Android.Manifest.Permission.AccessFineLocation, true));
                required.Add(new(Android.Manifest.Permission.AccessCoarseLocation, true));

                if (Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.S)
                {
                    required.Add(new(Android.Manifest.Permission.BluetoothScan, true));
                    required.Add(new(Android.Manifest.Permission.BluetoothConnect, true));
                }
                else
                {
                    required.Add(new(Android.Manifest.Permission.AccessCoarseLocation, true));
                    required.Add(new(Android.Manifest.Permission.Bluetooth, true));
                    required.Add(new(Android.Manifest.Permission.BluetoothAdmin, true));
                }

                return required.ToArray();
            }
        }
    }
}