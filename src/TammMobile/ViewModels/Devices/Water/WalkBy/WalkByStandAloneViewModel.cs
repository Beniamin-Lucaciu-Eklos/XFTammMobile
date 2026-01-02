using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm;
using TammMobile.Core.Devices.Models.Helpers;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.Tamm.Protocols.Abstractions.MeterBus.Water;
using Terranova.Tamm.Protocols.MeterBus.Water;
using Tsm.Comm;
using Tsm.Oms;
using Xamarin.Forms;
using ClientResources = TammMobile.Resources.Client.Resources;

namespace TammMobile.ViewModels.Devices.Water.WalkBy
{
    public class WalkByStandAloneViewModel : TMViewModel<ITMUnitOfWork>
    {
        private Task _taskReceiving;
        private Task _taskRecording;

        private readonly ManualResetEventSlim _mreReceiving = new ManualResetEventSlim();
        private CancellationTokenSource _ctsReceiving;

        private readonly ManualResetEventSlim _mreRecordingSession = new ManualResetEventSlim();
        private CancellationTokenSource _ctsRecording;

        private readonly BlockingCollection<OmsViewModel> OmsQueue = new BlockingCollection<OmsViewModel>();

        private string[] _groupOptionDescriptions;

        public WalkByStandAloneViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<ITMUnitOfWork> uowFactory)
           : base(navigationService, uowFactory)
        {
            StartStopReceivingCommand = new TrnTaskDelegateCommand(() => StartStopReceivingAsync(),
                                                                    () => DeviceSecurityKeys.Count > 0);

            StartStopRecordingSessionCommand = new TrnTaskDelegateCommand(() => StartStopRecordingSessionAsync(),
                                                                    () => CanStartRecordingSession);

            DetailsCommand = new TrnTaskDelegateCommand<OmsViewModel>(async (sender) =>
            {
                try
                {
                    string text = ClientResources.Oms_DetailRawFrame + Environment.NewLine + sender.RawFrame.ToHexString() + Environment.NewLine + Environment.NewLine;

                    if (!sender.ClearFrame.IsNullOrWhiteSpace())
                        text += ClientResources.Oms_DetailClearFrame + Environment.NewLine + sender.ClearFrame.ToHexString();

                    await Navigation.ShowMessageAsync(ClientResources.Oms_DetailDialogTitle, text);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    await Navigation.ShowErrorAsync(ex);
                }
            });

            ImportDeviceSecurityKeysCommandFromFile = new TrnTaskDelegateCommand(ImportDeviceSecurityKeysAync);

            _deviceSecurityKeys = new Dictionary<string, string>();
            _items = new ObservableCollection<OmsViewModel>();

            _groupOptionDescriptions = new string[] { ClientResources.WalkBy_GroupByAllTextures, ClientResources.WalkBy_GroupedBySerialNumber };
            _groupBy = ClientResources.WalkBy_GroupByAllTextures;
        }

#if DEBUG_TEST_FEATURES
        protected override async void OnNavigatedTo(ITrnNavigationParameters parameters)
#else
        protected override void OnNavigatedTo(ITrnNavigationParameters parameters)
#endif
        {
            try
            {
                base.OnNavigatedTo(parameters);

#if DEBUG_TEST_FEATURES
                //TMBL Navigation WalkBy Debug Targets
                if (UnitOfWork.Context.Application.DebugOptions.Targets.GetFlag(Core.Debugging.TMDebugTarget.DownloadKeys))
                {
                    await StartInvokeOnMainThreadAsync(ImportDeviceSecurityKeysAync);
                }
#endif
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private async Task StartStopReceivingAsync()
        {
            try
            {
                if (!_mreReceiving.IsSet)
                    await StartReceivingAsync();
                else
                    await StopReceivingAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task StartReceivingAsync()
        {
            //TMBL WalkBy 00 Start Receiving
            UnitOfWork.Logger.WriteTrace("Start Receiving", TMLogTag.WalkBy);

            _ctsReceiving = new CancellationTokenSource();

            try
            {
                _taskReceiving = Task.Run(async () =>
                {
                    //TMBL WalkBy 04 Receiver ON
                    UnitOfWork.Logger.WriteTrace("WalkBy Receiver ON", TMLogTag.WalkBy);

                    _mreReceiving.Set();
                    _mreRecordingSession.Reset();

                    BeginInvokeOnMainThread(() =>
                    {
                        RaisePropertyChanged(nameof(ReceivingActionName));
                        CanStartRecordingSession = true;
                    });

                    IUartConnection walkByConnection = null;
                    IOmsChannel omsChannel = null;

                    CancellationTokenSource ctsReceivingLocal = CancellationTokenSource.CreateLinkedTokenSource(_ctsReceiving.Token);

                    void OnWalkByConnectionStatusChanged(object sender, ConnectionStatusEventArgs e)
                    {
                        if (!e.Connected)
                        {
                            //TMBL WalkBy 11 Receiver Error Disconnected
                            UnitOfWork.Logger.WriteTrace("Receiver Error Disconnected", TMLogTag.WalkBy);

                            ctsReceivingLocal?.Cancel();
                        }
                    }

                    try
                    {
                        IOmsParser omsParser = null;

#if DEBUG_TEST_FEATURES
                        if (UnitOfWork.Context.Application.DebugOptions.IsCommDemo)
                        {
                            var simulator = new Comm.Oms.OmsFrameSimulator();
                            omsChannel = simulator;
                            omsParser = simulator;
                        }
#endif
                        if (omsChannel is null)
                        {
                            ICommDevice walkByCommDevice = CommHelper.TryDeserializeICommDevice(UnitOfWork.Context.Application.Options.SerializedCommDevice);

                            if (walkByCommDevice is null)
                                throw new TrnCriticalException("Device disconnected");

                            walkByConnection = await walkByCommDevice.OpenAsync(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan, ctsReceivingLocal.Token);

                            omsChannel = OmsChannel.Create(walkByConnection, 3000, 3);
                            omsParser = new OmsParser();

                            walkByConnection.ConnectionStatusChanged += OnWalkByConnectionStatusChanged;
                        }

                        using (omsChannel)
                        {
                            while (await omsChannel.Reader.WaitToReadAsync(ctsReceivingLocal.Token))
                            {
                                //TMBL WalkBy 05 Item Received
                                UnitOfWork.Logger.WriteTrace($"Item Received (channel:{omsChannel.Reader.Count}, queued for writing:{OmsQueue.Count})", TMLogTag.WalkBy);

                                try
                                {
                                    ctsReceivingLocal.Token.ThrowIfCancellationRequested();

                                    //TMBL WalkBy 06 Reading from Channel
                                    UnitOfWork.Logger.WriteTrace($"Reading from Channel (channel:{omsChannel.Reader.Count}, queued for writing:{OmsQueue.Count})", TMLogTag.WalkBy);
                                    byte[] rawFrame = await omsChannel.Reader.ReadAsync(ctsReceivingLocal.Token);

                                    if (!_mreRecordingSession.IsSet)
                                    {
                                        //TMBL WalkBy 08 Skip recording
                                        UnitOfWork.Logger.WriteTrace($"Skip recording", TMLogTag.WalkBy);

                                        await Task.Delay(100, ctsReceivingLocal.Token);
                                        continue;
                                    }

                                    //TMBL WalkBy 09 Process Incoming Data
                                    UnitOfWork.Logger.WriteTrace($"Process Incoming Data: {rawFrame.ValueToString()}", TMLogTag.WalkBy);

                                    var omsData = omsParser.ExtractOmsInfo(rawFrame);
                                    byte[] clearFrame = null;
                                    WaterMeterBusData wmbd = null;

                                    //Technical modules check
                                    bool isDeviceLicensed = WalkByHelper.IsDeviceLicensed(omsData.Ldn, UnitOfWork.Context.User.CompanyId, UnitOfWork.Context.Application.SoftwareOptions);
                                    if (!isDeviceLicensed)
                                    {
                                        UnitOfWork.Logger.WriteTrace($"Not licensed device with LDN {omsData.Ldn}: Skip recording", TMLogTag.WalkBy);

                                        continue;
                                    }

                                    if (!omsData.IsClearFrame)
                                    {
                                        try
                                        {
                                            if (DeviceSecurityKeys.TryGetValue(omsData.Ldn, out string key_s))
                                            {
                                                clearFrame = omsParser.Decrypt(rawFrame, key_s);
                                            }
                                            else
                                            {
                                                throw new TrnDataOperationException($"Keys not found for {omsData.Ldn}");
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            UnitOfWork.Logger.WriteTrace($"Unable to decrypt: {rawFrame.ValueToString()} - {UnitOfWork.Logger.GetExceptionDetailsMessage(ex)}", TMLogTag.WalkBy);
                                        }
                                    }
                                    else
                                    {
                                        clearFrame = omsData.OmsFrame;
                                    }

                                    if (clearFrame is not null)
                                    {
                                        wmbd = omsParser.GetWaterData(omsData.Ldn, DateTime.Now, clearFrame);
                                    }
                                    else
                                    {
                                        wmbd = new WaterMeterBusData
                                        {
                                            ReceivedTimestamp = DateTime.Now,
                                            DeviceSerialNumber = omsData.Ldn
                                        };

                                        clearFrame = omsData.OmsFrame;

                                        UnitOfWork.Logger.WriteTrace($"Unable to decode frame from {wmbd.DeviceSerialNumber}, {wmbd.ReceivedTimestamp}, {clearFrame?.ValueToString()}",
                                                                     TMLogTag.WalkBy);
                                    }

                                    if (GroupBy == _groupOptionDescriptions[1])
                                    {
                                        var old = _items.Where(t => t.OmsData.Ldn == omsData.Ldn).FirstOrDefault();
                                        if (old is not null)
                                            _items.Remove(old);
                                    }

                                    //TMBL WalkBy 10 Enqueue for Storing
                                    UnitOfWork.Logger.WriteTrace($"Enqueue for Storing (already queued:{OmsQueue.Count})" +
                                                                 $"LDN: {wmbd.DeviceSerialNumber}, " +
                                                                 $"Totalizer: {wmbd.Totalizer}, " +
                                                                 $"Timestamp: {wmbd.Timestamp}, " +
                                                                 $"Received timestamp: {wmbd.ReceivedTimestamp}",
                                                                 TMLogTag.WalkBy);
                                    try
                                    {
                                        var oms = new OmsViewModel(rawFrame, clearFrame, omsData, wmbd);
                                        OmsQueue.TryAdd(oms, Timeout.Infinite, ctsReceivingLocal.Token);

                                        Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(() =>
                                        {
                                            _items.Insert(0, oms);

                                            if (_items.Count > 30)
                                                _items.RemoveAt(_items.Count - 1);
                                        });
                                    }
                                    catch (OperationCanceledException)
                                    {
                                        OmsQueue.CompleteAdding();
                                    }
                                }
                                catch (OperationCanceledException)
                                {
                                    throw;
                                }
                                catch (Exception ex)
                                {
                                    //TMBL WalkBy 11 Receiver Error
                                    UnitOfWork.Logger.WriteError(ex, b => b.Add("Receiver Error").AddTag(TMLogTag.WalkBy.ToString()));
                                    BeginInvokeOnMainThread(() => RaisePropertyChanged(nameof(ReceivingActionName)));
                                }
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        //Nothing to do here
                    }
                    catch (Exception ex)
                    {
                        //TMBL WalkBy 04 Receiver Fatal Error
                        UnitOfWork.Logger.WriteError(ex, b => b.Add("Receiver Fatal Error").AddTag(TMLogTag.WalkBy.ToString()));
                        await Navigation.ShowErrorAsync(ex);
                    }
                    finally
                    {
                        //TMBL WalkBy 12 Receiver OFF

                        try
                        {
                            omsChannel?.Dispose();
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex);
                        }

                        try
                        {
                            if (walkByConnection is not null)
                            {
                                walkByConnection.ConnectionStatusChanged -= OnWalkByConnectionStatusChanged;
                                await walkByConnection.CloseAsync(TimeSpan.FromMilliseconds(3000), CancellationToken.None);
                            }
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex);
                        }

                        if (_mreReceiving.IsSet)
                        {
                            //TMBL WalkBy 12 Receiver stopped, try restart
                            UnitOfWork.Logger.WriteTrace(b => b.Add("Receiver stopped, try restart").AddTag(TMLogTag.WalkBy.ToString()));
                            await StartInvokeOnMainThreadAsync(StopReceivingAsync);
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);

                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task StopReceivingAsync()
        {
            //TMBL WalkBy 00 Stop Receiving
            UnitOfWork.Logger.WriteTrace("Stop Receiving", TMLogTag.WalkBy);
            try
            {
                _mreReceiving.Reset();

                await StopRecordingSessionAsync();
                _ctsReceiving?.Cancel();

                if (_taskReceiving is not null)
                {
                    await _taskReceiving;
                }

                _taskReceiving?.Dispose();
                _taskReceiving = null;

                BeginInvokeOnMainThread(() =>
                {
                    RaisePropertyChanged(nameof(ReceivingActionName));
                    CanStartRecordingSession = false;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task StartStopRecordingSessionAsync()
        {
            try
            {
                if (!_mreRecordingSession.IsSet)
                    await StartRecordingSessionAsync();
                else
                    await StopRecordingSessionAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task StartRecordingSessionAsync()
        {
            //TMBL WalkBy 00 Start Recording
            UnitOfWork.Logger.WriteTrace("Start Recording", TMLogTag.WalkBy);

            _ctsRecording = new CancellationTokenSource();
            try
            {
                _taskRecording = Task.Run(async () =>
                {
                    //TMBL WalkBy 04 Recorder ON
                    UnitOfWork.Logger.WriteTrace("WalkBy Recorder ON", TMLogTag.WalkBy);

                    _mreRecordingSession.Set();

                    BeginInvokeOnMainThread(() =>
                    {
                        RaisePropertyChanged(nameof(RecordingSessionActionName));
                    });

                    CancellationTokenSource ctsRecording = CancellationTokenSource.CreateLinkedTokenSource(_ctsRecording.Token);

                    try
                    {
                        string sessioneFileName = BuildRecordingSessionPathFileName();

                        TimeSpan timeoutTaking = TimeSpan.FromSeconds(2);

                        while (true)
                        {
                            ctsRecording.Token.ThrowIfCancellationRequested();

                            try
                            {
                                //TMBL WalkBy 06 Checking Queue
                                //UnitOfWork.Logger.WriteTrace($"Checking Queue (queued for writing:{OmsQueue.Count})", TMLogTag.WalkBy);

                                if (OmsQueue.TryTake(out OmsViewModel item, timeoutTaking.ToIntMilliseconds(), ctsRecording.Token))
                                {
                                    //TMBL WalkBy 05 Writing Item Dequeued
                                    UnitOfWork.Logger.WriteTrace($"Writing Item Dequeued (queued for writing:{OmsQueue.Count})", TMLogTag.WalkBy);

                                    try
                                    {
                                        var rawCsvLine = FormatAsCsvRow(item.ClearFrame, item.Wmbd);
                                        using (var streamWriter = new StreamWriter(sessioneFileName, append: true))
                                        {
                                            streamWriter.WriteLine(rawCsvLine);
                                        }
                                    }
                                    catch (OperationCanceledException)
                                    {
                                        throw;
                                    }
                                    catch (Exception ex)
                                    {
                                        //TMBL WalkBy 11 Recorder Error
                                        UnitOfWork.Logger.WriteError(ex, b => b.Add("Recorder Error").AddTag(TMLogTag.WalkBy.ToString()));
                                    }
                                }
                            }
                            catch (Exception)
                            {
                                throw;
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        //Nothing to do here
                    }
                    catch (Exception ex)
                    {
                        //TMBL WalkBy 04 Recorder Fatal Error
                        UnitOfWork.Logger.WriteError(ex, b => b.Add("Recorder Fatal Error").AddTag(TMLogTag.WalkBy.ToString()));
                        await Navigation.ShowErrorAsync(ex);
                    }
                    finally
                    {
                        //TMBL WalkBy 12 Recorder OFF
                        BeginInvokeOnMainThread(() => RaisePropertyChanged(nameof(RecordingSessionActionName)));
                    }
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);

                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task StopRecordingSessionAsync()
        {
            //TMBL WalkBy 00 Stop Recording
            UnitOfWork.Logger.WriteTrace("Stop Recording", TMLogTag.WalkBy);
            try
            {
                _mreRecordingSession.Reset();

                _ctsRecording?.Cancel();

                if (_taskRecording is not null)
                {
                    await _taskRecording;
                }

                _taskRecording?.Dispose();
                _taskRecording = null;

                BeginInvokeOnMainThread(() =>
                {
                    RaisePropertyChanged(nameof(RecordingSessionActionName));
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private string BuildRecordingSessionPathFileName()
        {
            string dateTime = DateTime.Now.PackDateTimeyyyyMMddHHmmss();

            string fileName = $"{UnitOfWork.Context.Application.Options.WalkByCsvFileNamePrefix}_{dateTime}.csv";

            string pathFileName = Path.Combine(UnitOfWork.Context.Application.FileStorageOptions.ExportPath, fileName);

            return pathFileName;
        }

        private string FormatAsCsvRow(byte[] clearFrame, WaterMeterBusData wmbd)
        {
            string[] fileCsvContents = new string[]
            {
                wmbd.DeviceSerialNumber,
                wmbd.ReceivedTimestamp?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.CurrentCulture),
                wmbd.Timestamp?.ToString("yyyy-MM-dd HH:mm", CultureInfo.CurrentCulture),
                wmbd?.Totalizer is not null ? Math.Round(wmbd.Totalizer.Value, 3).ToString(CultureInfo.InvariantCulture) : null,
                clearFrame?.ToHexString()
            };

            var rawCsvLine = string.Join(UnitOfWork.Context.Application.Options.WalkByCsvSeparator, fileCsvContents);
            return rawCsvLine;
        }

        private async Task ImportDeviceSecurityKeysAync()
        {
            //TMBL WalkBy 00 Import Security Keys
            UnitOfWork.Logger.WriteTrace("Import Security Keys", TMLogTag.WalkBy);

            try
            {
#if DEBUG_TEST_FEATURES
                //TMBL Navigation WalkBy Debug Targets
                if (UnitOfWork.Context.Application.DebugOptions.Targets.GetFlag(Core.Debugging.TMDebugTarget.DownloadKeys))
                {
                    DeviceSecurityKeys = new Dictionary<string, string>();
                    AddToDeviceSecurityKeysLineIfNeeded(DeviceSecurityKeys, "AXIR071005414980;AACA24104A4E2582C704B8DE09FF6010");
                    AddToDeviceSecurityKeysLineIfNeeded(DeviceSecurityKeys, "SENR076820696634;69AC01B2ACA82FC320AD77587A47B795");
                    AddToDeviceSecurityKeysLineIfNeeded(DeviceSecurityKeys, "DMER077B01400183;768D328F2C658EBDE4666BB8BB7C69F7");
                    AddToDeviceSecurityKeysLineIfNeeded(DeviceSecurityKeys, "DMER077B94205949;A9B065B25F98B2E017999EEBEEAF9C2A");
                    AddToDeviceSecurityKeysLineIfNeeded(DeviceSecurityKeys, "DMER077B02802174;A9B065B25F98B2E017999EEBEEAF9C2A");
                    AddToDeviceSecurityKeysLineIfNeeded(DeviceSecurityKeys, "MADR075120105688;69EB3698A32C92221273B8357B8FD884");
                    AddToDeviceSecurityKeysLineIfNeeded(DeviceSecurityKeys, "MADR075120105689;69EB3698A32C92221273B8357B8FD884");

                    RaisePropertyChanged(nameof(ImportedKeysLabel));
                    StartStopReceivingCommand.RaiseCanExecuteChanged();

                    return;
                }
#endif

                var file = await Xamarin.Essentials.FilePicker.PickAsync();
                if (file is not null)
                {
                    DeviceSecurityKeys.Clear();

                    var deviceSecurityKeys = new Dictionary<string, string>();

                    using (var stream = await file.OpenReadAsync())
                    using (var sr = new System.IO.StreamReader(stream, Encoding.UTF8))
                    {
                        while (sr.Peek() >= 0)
                        {
                            string line = sr.ReadLine();
                            AddToDeviceSecurityKeysLineIfNeeded(deviceSecurityKeys, line);
                        }
                    }

                    DeviceSecurityKeys = deviceSecurityKeys;
                    RaisePropertyChanged(nameof(ImportedKeysLabel));
                    StartStopReceivingCommand.RaiseCanExecuteChanged();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                DeviceSecurityKeys = new Dictionary<string, string>();
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private void AddToDeviceSecurityKeysLineIfNeeded(Dictionary<string, string> deviceSecurityKeys, string fileLine)
        {
            int? lastSeparatorIndex = fileLine?.LastIndexOf(UnitOfWork.Context.Application.Options.WalkByCsvSeparator);
            if (lastSeparatorIndex > 0)
            {
                string key = fileLine?.Substring(0, lastSeparatorIndex.Value);
                string value = fileLine?.Substring(lastSeparatorIndex.Value + 1);
                if (!key.IsNullOrWhiteSpace() && !deviceSecurityKeys.ContainsKey(key))
                    deviceSecurityKeys.Add(key, value);
            }
        }

        public string[] GroupingOptions
        {
            get => _groupOptionDescriptions;
        }

        private string _groupBy;
        public string GroupBy
        {
            get => _groupBy;
            set
            {
                if (SetProperty(ref _groupBy, value))
                {
                    _items.Clear();
                }
            }
        }

        public string ReceivingActionName
        {
            get
            {
                RaisePropertyChanged(nameof(StatusLabel));
                RaisePropertyChanged(nameof(StatusColor));

                return !_mreReceiving.IsSet ? ClientResources.WalkBy_ButtonStartReceiving : ClientResources.WalkBy_ButtonStopReceiving;
            }
        }

        public string RecordingSessionActionName => !_mreRecordingSession.IsSet ? ClientResources.WalkBy_ButtonStartSession : ClientResources.WalkBy_ButtonEndSession;

        public string StatusLabel
        {
            get => _mreReceiving.IsSet ? ClientResources.WalkBy_LabelActiveReception : ClientResources.WalkBy_LabelInactiveReception;
        }

        public Color StatusColor
        {
            get => _mreReceiving.IsSet ? Color.Green : Color.Red;
        }

        public string ImportedKeysLabel
        {
            get => DeviceSecurityKeys.Count > 0
                ? ResourcesHelper.GetMaskResource(nameof(ClientResources.General_ImportedKeysMask), DeviceSecurityKeys.Count)
                : ClientResources.General_NoKeyAvailable;
        }

        private Dictionary<string, string> _deviceSecurityKeys;
        public Dictionary<string, string> DeviceSecurityKeys
        {
            get => _deviceSecurityKeys;
            set => SetProperty(ref _deviceSecurityKeys, value);
        }

        private bool _CanStartRecordingSession;
        public bool CanStartRecordingSession
        {
            get => _CanStartRecordingSession;
            set => SetProperty(ref _CanStartRecordingSession, value);
        }

        public TrnTaskDelegateCommand StartStopReceivingCommand { get; private set; }
        public TrnTaskDelegateCommand StartStopRecordingSessionCommand { get; private set; }
        public TrnTaskDelegateCommand<OmsViewModel> DetailsCommand { get; private set; }

        public TrnTaskDelegateCommand ImportDeviceSecurityKeysCommandFromFile { get; private set; }

        private ObservableCollection<OmsViewModel> _items;
        public ObservableCollection<OmsViewModel> Items { get => _items; set => SetProperty(ref _items, value); }

        public override async void Destroy()
        {
            base.Destroy();

            try
            {
                await StopReceivingAsync();

                //_isStartSession?.Dispose();
                //_ctsStopSession?.Dispose();
            }
            catch (Exception ex)
            {
                _ = ex;
                //nothing to do here
            }
        }
    }
}
