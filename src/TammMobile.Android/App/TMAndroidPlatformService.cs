using Android.App;
using Android.Bluetooth;
using Android.Content;
using Android.Nfc;
using Android.Nfc.Tech;
using Android.Runtime;
using Java.Interop;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.App;
using TammMobile.Core.App;
using TammMobile.Core.Diagnostics;
using TammMobile.Droid.Devices.Enel.SMPR;
using TammMobile.Droid.WFM.WorkOrder;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Mobile.Core.App;
using Tsm.Android.Comm.Nfc;
using Tsm.Comm;
using Xamarin.Android.Net;
using Xamarin.Essentials;

namespace TammMobile.Droid.App;

public class TMAndroidPlatformService : TMPlatformService
{
    private NfcAdapter _nfcAdapter;
    private TagReceiver _tagReceiver;
    private bool _disposed = false;

    public TMAndroidPlatformService(MainActivity activity)
    {
        MainActivity = activity;
    }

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

    protected override async Task<PermissionStatus> TryGrantTMPermissionsAsync()
    {
        PermissionStatus status;

        status = await base.TryGrantTMPermissionsAsync();

        if (status == PermissionStatus.Granted)
        {
            status = await PermissionsManager.TryGrantPermissionAsync<TMAndroidPermissions>();
        }

        return status;
    }

    public override Task<bool> IsBluetoothEnabledAsync()
    {
        BluetoothAdapter mBluetoothAdapter = BluetoothAdapter.DefaultAdapter;

        return Task.FromResult(mBluetoothAdapter?.IsEnabled ?? false);
    }

    public override Task<bool> IsNfcEnabledAsync()
    {
        NfcAdapter nfcAdapter = NfcAdapter.GetDefaultAdapter(MainActivity);

        return Task.FromResult(nfcAdapter?.IsEnabled ?? false);
    }

    public override async Task<ICommDevice> AcquireNfcDevice(CancellationToken token)
    {
        try
        {
            _nfcAdapter = NfcAdapter.GetDefaultAdapter(MainActivity);

            _tagReceiver = new TagReceiver(new TaskCompletionSource<NfcV>(), token);

            _disposed = false;

            _nfcAdapter.EnableReaderMode(MainActivity, _tagReceiver, NfcReaderFlags.NfcV, null);

            var nfcv = await _tagReceiver.completionSource.Task;

            var device = new NfcCommDevice(nfcv);

            return device;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public override void ReleaseNfcDevice()
    {
        try
        {
            _nfcAdapter?.DisableReaderMode(MainActivity);

            if (!_disposed)
            {
                _nfcAdapter.Dispose();

                _tagReceiver.Dispose();

                _disposed = true;
            }
        }
        catch (Exception)
        {
            // silent fail
        }
        finally
        {
            _nfcAdapter = null;

            _tagReceiver = null;
        }
    }

    private void TrySendFailedToTammMobileBroadcastReceiver()
    {
        try
        {
            Intent message = new Intent("eu.terranovasoftware.tammmobile.Diagnostics");

            var logBundle = new TrnAndroidBundle(MainActivity?.Intent?.Extras);
            message.PutExtra(nameof(TMLogDetail.Request), logBundle.SerializeAsJson());
            message.PutExtra(nameof(AppToAppExecutionResult), OutcomingData.Result.ToString());
            MainActivity.SendBroadcast(message);
        }
        catch (Exception ex)
        {
            MainActivity.TammMobileApplication.Logger.WriteError(ex, b => b.Add("eu.terranovasoftware.tammmobile.Diagnostics TryBroadcastIncomingDataToDiagnostics"));
        }
        finally { }
    }

    private class TagReceiver : Java.Lang.Object, NfcAdapter.IReaderCallback, IJavaObject, IDisposable, IJavaPeerable
    {
        public readonly TaskCompletionSource<NfcV> completionSource;

        public void OnTagDiscovered(Tag tag)
        {
            NfcV nfcV = NfcV.Get(tag);
            if (nfcV is not null)
            {
                completionSource.TrySetResult(nfcV);
            }
        }

        public TagReceiver(TaskCompletionSource<NfcV> completionSource, CancellationToken token)
        {
            this.completionSource = completionSource;

            token.Register(() => completionSource.SetException(new OperationCanceledException()));
        }
    }

    public override HttpMessageHandler RetrieveHttpMessageHandler()
    {
        return new AndroidClientHandler();
    }

    public override bool IsFileUriValid(string fileUri)
    {
        try
        {
            var uri = Android.Net.Uri.Parse(fileUri);

            return !uri.Path.IsNullOrWhiteSpace();
        }
        catch
        {
            return false;
        }
    }

    public MainActivity MainActivity { get; }

    public object Source => MainActivity;

    public override string ExternalStoragePath => Android.OS.Environment.ExternalStorageDirectory.AbsolutePath;

    public override ITrnPermissionsManager PermissionsManager { get; protected set; }

    public override void Terminate()
    {
        if (MainActivity is null)
            return;

        if (MainActivity.TammMobileApplication?.IsAppToApp ?? false)
        {
            if (OutcomingData.Result != AppToAppExecutionResult.Executed)
            {
                TrySendFailedToTammMobileBroadcastReceiver();
                MainActivity.SetResult((Result)OutcomingData.Result);
                MainActivity.Finish();
                return;
            }

            var intent = new Intent();

            TrnAndroidBundle bundleOutcoming = new TrnAndroidBundle(OutcomingData.BuildAppToAppOutputBundle());

            MainActivity.TammMobileApplication.Logger.WriteEntry(TMLogTag.ThirdParty, TMLogDetail.Response, null, "OutcomingData.Activities", OutcomingData.Activities.SerializeAsJson(TrnJsonSettings.Default));
            MainActivity.TammMobileApplication.Logger.WriteEntry(TMLogTag.ThirdParty, TMLogDetail.Response, null, "OutcomingData.Bundle", bundleOutcoming.SerializeAsJson());

            intent.PutExtras(bundleOutcoming);

            MainActivity.SetResult(Result.Ok, intent);
        }

        MainActivity.Finish();
    }
}