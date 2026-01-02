using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Data;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.Tamm.Protocols.Abstractions.MeterBus.Water;
using Terranova.Tamm.Protocols.MeterBus.Water;
using Tsm.Comm;
using Tsm.Oms;
using Xamarin.Essentials;
using Xamarin.Forms;
using ClientResources = TammMobile.Resources.Client.Resources;

namespace TammMobile.ViewModels.Devices.Water.WalkBy.MassiveWorkForceActivities
{
    public class WalkByMassiveWorkForceDataReadingOrderPageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private MassiveWorkForceDataReadingManager _manager;

        private Task _taskReceiving;
        private Task _taskRecording;

        private readonly ManualResetEventSlim _mreReceiving1 = new ManualResetEventSlim();
        private CancellationTokenSource _ctsReceiving1;

        private readonly ManualResetEventSlim _mreRecordingSession1 = new ManualResetEventSlim();
        private CancellationTokenSource _ctsRecording;

        private readonly BlockingCollection<OmsViewModel> OmsQueue = new BlockingCollection<OmsViewModel>();

        private string[] _groupOptionDescriptions;

        public WalkByMassiveWorkForceDataReadingOrderPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
           : base(navigationService, uowFactory)
        {
            StartStopReceivingCommand = new TrnTaskDelegateCommand(() => StartStopReceivingAsync(),
                                                                    () => true/* Activities?.Count > 0&&
                                                                    Activities.Where(a=>a.Status!= WorkForceDataReadingActivityStatus.NotCompleted).Count()!=Activities.Count*/);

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

            NavigateToWalkByWorkForceActivityListPageCommand = new TrnTaskDelegateCommand(async () =>
            {
                await Navigation.NavigateToWalkByWorkForceActivityListPageAsync(_activities);
            });

            //ImportSecurityKeysCommandFromFile = new TrnTaskDelegateCommand(ImportSecurityKeysAync);

            _items = new ObservableCollection<OmsViewModel>();


            _groupOptionDescriptions = new string[] { ClientResources.WalkBy_GroupByAllTextures, ClientResources.WalkBy_GroupedBySerialNumber };
            _groupBy = ClientResources.WalkBy_GroupedBySerialNumber;

        }

        //TMBL [CR] move this to a mocked manager
#if DEBUG_TEST_FEATURES
        void GenerateMockData()
        {
            Bogus.Randomizer.Seed = new Random(8675309);

            var testData = new Bogus.Faker<DbWorkForceDataReadingActivity>("it")
              .RuleFor(u => u.PositionAddress, f => f.Address.StreetAddress())
              .RuleFor(u => u.PositionMunicipality, f => f.Address.City())
              .RuleFor(u => u.DeviceSerialNumber, f => f.Random.AlphaNumeric(10))
              .RuleFor(u => u.SupplyPointCode, f => f.Random.AlphaNumeric(10))
              .RuleFor(u => u.Status, f => f.PickRandom<WorkForceDataReadingActivityStatus>());

            var activities = new List<DbWorkForceDataReadingActivity>();

            for (int i = 0; i < 100; i++)
                activities.Add(testData.Generate());

            Activities = activities;


            var omsFaker = new Bogus.Faker<OmsData>("it")
                .RuleFor(p => p.Ldn, f => f.Random.AlphaNumeric(16).ToUpper());
            var wmbFaker = new Bogus.Faker<WaterMeterBusData>("it")
                .RuleFor(p => p.ReceivedTimestamp, f => f.Date.Past())
                .RuleFor(p => p.Timestamp, f => f.Date.Past())
                .RuleFor(p => p.Totalizer, f => f.Random.Double(10, 100));

            var r = new Bogus.Faker();

            Items = new ObservableCollection<OmsViewModel>();


            for (int i = 0; i < 100; i++)
            {
                var oms = omsFaker.Generate();
                var wmb = wmbFaker.Generate();
                Items.Add(new OmsViewModel(null, null, oms, wmb));
            }

        }
#endif


        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                _manager = new MassiveWorkForceDataReadingManager(UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        protected override async void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            try
            {
                CancellationToken cancellationToken = CancellationToken.None;

                base.OnNavigatedTo(parameters);

                if (parameters.ContainsKey("order"))
                    Order = parameters["order"] as DbMassiveWorkForceDataReadingOrder;

                Activities = (await _manager.LoadOrderActivitiesAsync(Order.WorkOrder.Id, cancellationToken)).ToList();

#if DEBUG_TEST_FEATURES
                //TMBL [CR] put under IsCommDemo
                if (Activities?.Count == 0)
                    GenerateMockData();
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
                if (!_mreReceiving1.IsSet)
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

#if DEBUG_TEST_FEATURES
        int simultorCounter = 0;
#endif

        private async Task StartReceivingAsync()
        {
            //TMBL WalkBy 00 Start Receiving
            UnitOfWork.Logger.WriteTrace("Start Receiving", TMLogTag.WalkBy);

            _ctsReceiving1 = new CancellationTokenSource();

            try
            {
                _taskReceiving = Task.Run(async () =>
                {
                    //TMBL WalkBy 04 Receiver ON
                    UnitOfWork.Logger.WriteTrace("WalkBy Receiver ON", TMLogTag.WalkBy);

                    _mreReceiving1.Set();
                    _mreRecordingSession1.Reset();

                    BeginInvokeOnMainThread(() =>
                    {
                        RaisePropertyChanged(nameof(ReceivingActionName));
                        CanStartRecordingSession = true;
                    });

                    IUartConnection walkByConnection = null;
                    IOmsChannel omsChannel = null;

                    CancellationTokenSource ctsReceivingLocal = CancellationTokenSource.CreateLinkedTokenSource(_ctsReceiving1.Token);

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
                            ICommDevice walkByCommDevice = Tsm.Tsm.DeserializeICommDevice(UnitOfWork.Context.Application.Options.SerializedCommDevice);

                            if (walkByCommDevice is null)
                                throw new TrnCriticalException("Device disconnected");

                            walkByConnection = await walkByCommDevice.OpenAsync(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan, ctsReceivingLocal.Token);

                            await walkByConnection.ChangeUARTModeAsync(walkByConnection.BaudRate, walkByConnection.DataBits, walkByConnection.Parity, walkByConnection.StopBits, walkByConnection.IsHardFlowControlMode, ctsReceivingLocal.Token);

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

                                    if (!_mreRecordingSession1.IsSet)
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

                                    if (!omsData.IsClearFrame)
                                    {
                                        try
                                        {
                                            var toDo = Activities.Where(a => a.DeviceSerialNumber == omsData.Ldn /*.Mac??*/).FirstOrDefault();
                                            if (toDo is not null)
                                            {
                                                clearFrame = omsParser.Decrypt(rawFrame, toDo.DeviceSecurityKey);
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
                                            DeviceSerialNumber = omsData.Ldn,
                                        };

                                        UnitOfWork.Logger.WriteTrace($"Unable to decode frame from {wmbd.DeviceSerialNumber}, {wmbd.ReceivedTimestamp}, {clearFrame?.ValueToString()}",
                                                                     TMLogTag.WalkBy);
                                    }

                                    if (GroupBy == _groupOptionDescriptions[1])
                                    {
                                        var old = _items.Where(t => t.OmsData.Ldn == omsData.Ldn).FirstOrDefault();
                                        if (old is not null)
                                            _items.Remove(old);
                                    }

                                    UnitOfWork.Logger.WriteTrace($"Enqueue for Storing (already queued:{OmsQueue.Count})" +
                                                                 $"LDN: {wmbd.DeviceSerialNumber}, " +
                                                                 $"Totalizer: {wmbd.Totalizer}, " +
                                                                 $"Timestamp: {wmbd.Timestamp}, " +
                                                                 $"Received timestamp: {wmbd.ReceivedTimestamp}",
                                                                 TMLogTag.WalkBy);
#if DEBUG_TEST_FEATURES
                                    if (UnitOfWork.Context.Application.DebugOptions.IsCommDemo)
                                    {
                                        wmbd.DeviceSerialNumber = Activities[simultorCounter++ % Activities.Count].DeviceSerialNumber;
                                    }
#endif
                                    //TODO Update Database
                                    var activity = Activities.Where(a => a.DeviceSerialNumber == wmbd.DeviceSerialNumber).FirstOrDefault();
                                    if (activity is not null)
                                    {
                                        activity.CreationDate = DateTime.Now;//Vedi PPT
                                        activity.SentDate = null;

                                        if (clearFrame is not null)
                                            activity.Status = WorkForceDataReadingActivityStatus.Completed;
                                        else
                                            //could not decode the frame
                                            activity.Status = WorkForceDataReadingActivityStatus.CompletedWithErrors;

                                        WalkByData reading = new WalkByData
                                        {
                                            RawFrame = rawFrame,
                                            OmsData = omsData,
                                            WaterMeterBusData = wmbd,
                                            Timestamp = DateTime.Now
                                        };
                                        activity.OutcomeData = reading.SerializeAsJson(TrnJsonSettings.Default);

                                        using (UnitOfWork.HoldConnection())
                                        {
                                            await UnitOfWork.DbService.UpdateWorkForceDataReadingActivityAsync(activity, ctsReceivingLocal.Token);
                                        }

                                        //if (PercentageCompletion>=100.0)
                                        //{
                                        //    await StopReceivingAsync();
                                        //    await StopRecordingSessionAsync();
                                        //}    

                                        RaisePropertyChanged(nameof(PercentageCompletion));
                                    }

                                    try
                                    {
                                        var oms = new OmsViewModel(rawFrame, clearFrame, omsData, wmbd);
                                        OmsQueue.TryAdd(oms, Timeout.Infinite, ctsReceivingLocal.Token);

                                        MainThread.BeginInvokeOnMainThread(() =>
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

                        if (_mreReceiving1.IsSet)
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
                _mreReceiving1.Reset();

                await StopRecordingSessionAsync();
                _ctsReceiving1?.Cancel();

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
                if (!_mreRecordingSession1.IsSet)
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

                    _mreRecordingSession1.Set();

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
                _mreRecordingSession1.Reset();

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

        private void AddToSecurityKeysLineIfNeeded(Dictionary<string, string> securityKeys, string fileLine)
        {
            int? lastSeparatorIndex = fileLine?.LastIndexOf(UnitOfWork.Context.Application.Options.WalkByCsvSeparator);
            if (lastSeparatorIndex > 0)
            {
                string key = fileLine?.Substring(0, lastSeparatorIndex.Value);
                string value = fileLine?.Substring(lastSeparatorIndex.Value + 1);
                if (!key.IsNullOrWhiteSpace() && !securityKeys.ContainsKey(key))
                    securityKeys.Add(key, value);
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

                return !_mreReceiving1.IsSet ? ClientResources.WalkBy_ButtonStartReceiving : ClientResources.WalkBy_ButtonStopReceiving;
            }
        }

        public string RecordingSessionActionName => !_mreRecordingSession1.IsSet ? ClientResources.WalkBy_ButtonStartSession : ClientResources.WalkBy_ButtonEndSession;

        public string StatusLabel
        {
            get => _mreReceiving1.IsSet ? ClientResources.WalkBy_LabelActiveReception : ClientResources.WalkBy_LabelInactiveReception;
        }

        public Color StatusColor
        {
            get => _mreReceiving1.IsSet ? Color.Green : Color.Red;
        }

        public string ImportedKeysLabel
        {
            get => Activities.Count > 0
                ? ResourcesHelper.GetMaskResource(nameof(ClientResources.General_ImportedKeysMask), Activities.Count)
                : ClientResources.General_NoKeyAvailable;
        }


        private bool _CanStartRecordingSession;
        public bool CanStartRecordingSession
        {
            get => _CanStartRecordingSession;
            set => SetProperty(ref _CanStartRecordingSession, value);
        }

        public TrnTaskDelegateCommand NavigateToWalkByWorkForceActivityListPageCommand { get; private set; }
        public TrnTaskDelegateCommand StartStopReceivingCommand { get; private set; }
        public TrnTaskDelegateCommand StartStopRecordingSessionCommand { get; private set; }
        public TrnTaskDelegateCommand<OmsViewModel> DetailsCommand { get; private set; }

        private ObservableCollection<OmsViewModel> _items;
        public ObservableCollection<OmsViewModel> Items { get => _items; set => SetProperty(ref _items, value); }

        private DbMassiveWorkForceDataReadingOrder _order;
        public DbMassiveWorkForceDataReadingOrder Order
        {
            get => _order;
            set => SetProperty(ref _order, value);
        }

        private List<DbWorkForceDataReadingActivity> _activities;
        public List<DbWorkForceDataReadingActivity> Activities
        {
            get => _activities;
            set
            {
                if (SetProperty(ref _activities, value))
                {
                    RaisePropertyChanged(nameof(PercentageCompletion));
                    RaisePropertyChanged(nameof(ImportedKeysLabel));
                    StartStopReceivingCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public double PercentageCompletion
        {
            get
            {
                if (_activities is null)
                    return 0.0;
                return _activities.Where(a => a.Status == WorkForceDataReadingActivityStatus.Completed).Count() * 100 / _activities.Count;
            }
        }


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
