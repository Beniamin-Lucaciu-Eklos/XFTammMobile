using System.Collections.Generic;
using Android.OS;

namespace TammMobile.Droid.Services
{
    internal class TMAndroidPermissions : Xamarin.Essentials.Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions
        {
            get
            {
                var required = new List<(string androidPermission, bool isRuntime)>();
                //(Android.Manifest.Permission.ReadExternalStorage, true),
                //(Android.Manifest.Permission.WriteExternalStorage, true),
                required.Add(new(Android.Manifest.Permission.Internet, true));
                required.Add(new(Android.Manifest.Permission.AccessNetworkState, true));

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

                //required.Add((Android.Manifest.Permission.HardwareTest, true));
                //required.Add((Android.Manifest.Permission.Vibrate, true));
                //required.Add((Android.Manifest.Permission.ReadPhoneState, true));
                //required.Add((Android.Manifest.Permission.RequestInstallPackages, true));

                return required.ToArray();
            }
        }
    }
}