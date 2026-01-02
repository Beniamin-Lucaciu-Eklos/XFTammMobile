using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security;
using System.Threading.Tasks;
using CoreBluetooth;
using Xamarin.Essentials;
using Xamarin.Forms.PlatformConfiguration;

namespace TammMobile.iOS.App;

public class BLEPermission : Permissions.BasePlatformPermission
{
    protected override Func<IEnumerable<string>> RequiredInfoPlistKeys =>
            () => new string[] { "NSBluetoothAlwaysUsageDescription" };

    public override Task<PermissionStatus> CheckStatusAsync()
    {
        EnsureDeclared();

        return Task.FromResult(CheckPermissionsStatus());
    }

    public override async Task<PermissionStatus> RequestAsync()
    {
        EnsureDeclared();

        var status = CheckPermissionsStatus();
        if (status == PermissionStatus.Granted)
            return status;

        EnsureMainThread();

        return await RequestPermissionAsync();
    }

    internal void EnsureMainThread()
    {
        if (!MainThread.IsMainThread)
            throw new PermissionException("Permission request must be invoked on main thread.");
    }

    internal PermissionStatus CheckPermissionsStatus()
    {
        return PermissionStatus.Granted;
        var status = CBManager.Authorization;
        return status switch
        {
            CBManagerAuthorization.AllowedAlways => PermissionStatus.Granted,
            CBManagerAuthorization.Denied => PermissionStatus.Denied,
            CBManagerAuthorization.Restricted => PermissionStatus.Restricted,
            _ => PermissionStatus.Unknown,
        };
    }
    TaskCompletionSource<bool> _blePermission;
    internal async Task<PermissionStatus> RequestPermissionAsync()
    {
        try
        {
            _blePermission?.TrySetResult(false);
            _blePermission = new TaskCompletionSource<bool>();
            var manager = new CBCentralManager();
            manager.UpdatedState += Manager_UpdatedState;
            //await _blePermission.Task;
            return CheckPermissionsStatus();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Unable to get Bluetooth LE permission: " + ex);
            return PermissionStatus.Unknown;
        }
    }

    private void Manager_UpdatedState(object sender, EventArgs e)
    {
        ((CBCentralManager)sender).UpdatedState -= Manager_UpdatedState;
        _blePermission?.TrySetResult(true);
    }
}

