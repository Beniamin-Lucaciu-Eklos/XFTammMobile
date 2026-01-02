using System.Collections.Generic;

namespace Terranova.CrossPlatform.Mobile.Template.Droid
{
    internal class TemplateAndroidPermissions : Xamarin.Essentials.Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions => new List<(string androidPermission, bool isRuntime)>
        {
            (Android.Manifest.Permission.ReadExternalStorage, true),
            (Android.Manifest.Permission.WriteExternalStorage, true),
            (Android.Manifest.Permission.Internet, true),
            (Android.Manifest.Permission.AccessNetworkState, true),
            (Android.Manifest.Permission.AccessCoarseLocation, true),
            (Android.Manifest.Permission.Bluetooth, true),
            (Android.Manifest.Permission.BluetoothAdmin, true),
            //(Android.Manifest.Permission.HardwareTest, true),
            //(Android.Manifest.Permission.Vibrate, true),
            //(Android.Manifest.Permission.ReadPhoneState, true),
            //(Android.Manifest.Permission.RequestInstallPackages, true)
        }.ToArray();
    }
}