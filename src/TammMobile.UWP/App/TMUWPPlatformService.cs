using System;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.App;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;
using Tsm.Comm;
using Windows.Devices.Radios;

namespace TammMobile.UWP;

//TMBL App Platform Service UWP
public class TMUWPPlatformService : TMPlatformService
{
    public TMUWPPlatformService(App mainApp)
    {
        MainApp = mainApp;
    }

    public override TrnAppVersion GetVersion() => Assembly.GetExecutingAssembly().GetVersion();

    public override async Task<bool> IsBluetoothEnabledAsync()
    {
        var radios = await Radio.GetRadiosAsync();
        var bluetoothRadio = radios.FirstOrDefault(radio => radio.Kind == RadioKind.Bluetooth);

        return bluetoothRadio is not null && bluetoothRadio.State == RadioState.On;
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

    public override void Terminate()
    {
        throw new System.NotImplementedException();
    }

    public override HttpMessageHandler RetrieveHttpMessageHandler() => new HttpClientHandler();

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

    public App MainApp { get; }

    public object Source => MainApp;

    public override ITrnPermissionsManager PermissionsManager { get; protected set; }

    public override string ExternalStoragePath => Windows.Storage.ApplicationData.Current.LocalFolder.Path;
}