using CoreBluetooth;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.App;
using TammMobile.Core.Comm;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Mobile.Core.App;
using Tsm;
using Tsm.Comm;
using Xamarin.Essentials;

namespace TammMobile.iOS.App;

//TMBL App Platform Service iOS
public class TMiOSPlatformService : TMPlatformService
{
    public override TrnAppVersion GetVersion()
    {
        VersionTracking.Track();

        var versionItems = VersionTracking.CurrentVersion.SafeSplit(".");

        var version = new TrnAppVersion
        {
            Major = versionItems.FirstOrDefault().TryParseAsIntInvariant() ?? 0,
            Minor = versionItems.Skip(1).FirstOrDefault().TryParseAsIntInvariant() ?? 0,
            Build = versionItems.Skip(2).FirstOrDefault().TryParseAsIntInvariant() ?? 0,
            Revision = versionItems.Skip(3).FirstOrDefault(),
        };

        return version;
    }


    protected override Task<PermissionStatus> TryGrantTMPermissionsAsync()
    {
        return Task.FromResult(PermissionStatus.Granted);
    }

    public override async Task<bool> IsBluetoothEnabledAsync()
    {
        using var manager = new CBCentralManager();

        var tcs = new TaskCompletionSource<bool>();

        using var cts = new TrnTimedCancellationTokenSource(CommLayerSettings.DefaultOpenTimeout);

        cts.Token.Register(() => tcs.SetCanceled());

        void CBCentralManager_UpdatedState(object sender, EventArgs e)
        {
            bool isEnabled = manager.State switch
            {
                CBCentralManagerState.PoweredOn => isEnabled = true,
                _ => isEnabled = false,
            };

            tcs.SetResult(isEnabled);
        }
        manager.UpdatedState += CBCentralManager_UpdatedState;

        manager.ScanForPeripherals(peripheralUuids: null);

        var isEnabled = await tcs.Task.ConfigureAwait(false);

        return isEnabled;
    }

    public override Task<ICommDevice> AcquireNfcDevice(CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public override void ReleaseNfcDevice()
    {
        throw new NotImplementedException();
    }

    public override Task<bool> IsNfcEnabledAsync()
    {
        throw new NotImplementedException();
    }

    public override HttpMessageHandler RetrieveHttpMessageHandler()
    {
        return new NSUrlSessionHandler();
    }

    public override bool IsFileUriValid(string fileUri)
    {
        try
        {
            var uri = new Uri(fileUri);

            return uri.IsFile && !string.IsNullOrWhiteSpace(uri.LocalPath);
        }
        catch
        {
            return false;
        }
    }
    
    public override void Terminate()
    {
    }

    public override string ExternalStoragePath => Environment.GetFolderPath(Environment.SpecialFolder.Personal);

    public override ITrnPermissionsManager PermissionsManager { get; protected set; }
}

