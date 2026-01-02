#if DEBUG_TEST_FEATURES
using Bogus;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core;
using TammMobile.Core.App;
using TammMobile.Core.BL.Export;
using TammMobile.Core.Data;
using TammMobile.Core.Debugging;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Services.Configuration;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using TammMobile.ViewModels.Devices.Electric.SMPR.Simulation;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Collections;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Events;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.CrossPlatform.Mobile.MVVM.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Xamarin.Essentials;

namespace TammMobile.ViewModels
{
    public class DebugAppConfigurationPageViewModel : TMViewModel<IConfigurationUnitOfWork>
    {
        private bool _isDestroyed;

        public DebugAppConfigurationPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IConfigurationUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            DebugTargetsSelectionChangedCommand = new DelegateCommand<List<object>>(OnDebugTargetsSelectionChanged);

            SetEntryForAccessTimeFontIconCommand = new TrnTaskDelegateCommand(SetEntryForAccessTimeFontIconAsync);
            SetEntryForSearchFontIconCommand = new TrnTaskDelegateCommand(SetEntryForSearchFontIconAsync);
            SetEntryForWifiFontIconCommand = new TrnTaskDelegateCommand(SetEntryForWifiFontIconAsync);
            CopyAppPathToClipboardCommand = new TrnTaskDelegateCommand(CopyAppPathToClipboardAsync);
            CancelAdCommand = new TrnTaskDelegateCommand(CancelAdAsync);
            OkAdCommand = new TrnTaskDelegateCommand(OkAdAsync);
            SelectCommunicationPortDialogCommand = new TrnTaskDelegateCommand(SelectCommunicationPortDialogAsync);
            ShowSimulationDialogCommand = new TrnTaskDelegateCommand(ShowSimulationDialogAsync);
            ShowExceptionOkDialogCommand = new TrnTaskDelegateCommand(() => Navigation.ShowErrorAsync(new NotImplementedException()));
            ShowYesNoCancelDialogCommand = new TrnTaskDelegateCommand(() => Navigation.ShowMessageAsync("Sample", "YesNoCancel?", Terranova.CrossPlatform.Mobile.Core.ViewModels.TrnMessagBoxKind.YesNoCancel));
            ShowQuestionAsyncDialogCommand = new TrnTaskDelegateCommand(() => Navigation.ShowQuestionAsync("demo question", "Sample Question Yes/No?"));
            ToogleIsEnabledTrackTouchCommand = new TrnTaskDelegateCommand(ExecuteToogleIsEnabledTrackTouch);
            ExportDeviceDataToCsvCommand = new TrnTaskDelegateCommand(ExportDeviceDataToCsvAsync);
            TouchCountChanged += OnTouchCountChanged;
            HeightProgressDialogCommand = new TrnTaskDelegateCommand(HeightProgressDialogAsync);
            DoDbTestsCommand = new TrnTaskDelegateCommand(DoDbTestsAsync);
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.Add(new TMValidationMandatoryRule(nameof(DummyDate), () => DummyDate is not null));

            Rules.Add(new TMValidationMandatoryRule(nameof(DummyTime), () => DummyTime is not null));
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            _isDestroyed = false;
            LoadDemographicsData();

            #region debug page

            this.TxtInt = null;
            this.TxtUInt = null;
            this.TxtFloat = null;
            this.TxtDouble = null;
            this.TxtDecimal = null;

            //TMBL [MOCK]
            var faker = new Faker();

            this.TxtInt = faker.Random.Number().OrNull(faker);
            this.TxtUInt = faker.Random.UInt(min: 100);
            this.TxtFloat = faker.Random.Float(min: 100);
            this.TxtDouble = faker.Random.Double(min: 100);
            this.TxtDecimal = faker.Random.Decimal(min: 100);

            this.DummyDate = faker.Date.Soon(1);
            this.DummyTime = TimeSpan.FromMinutes(faker.Random.Number(10, 180));

            var fakeUIValue = new Faker<TrnUIValue<string>>()
                 .RuleFor(x => x.Value, f => f.Random.Number(1, 10).ToString())
                 .RuleFor(x => x.Description, f => $"{f.Lorem.Sentence(2)} {f.Random.Number(0, 10)}");

            List<TrnUIValue<string>> items = fakeUIValue.Generate(9);
            this.BeginInvokeOnMainThread(() =>
            {
                foreach (var item in items)
                {
                    DummyCollection.Add(item);
                }

                SelectedValueDummy = DummyCollection.First();
            });
            #endregion
        }

        protected override void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            Bind();
        }

        private void LoadDemographicsData()
        {
            DebugTargets = ItemsSourceHelper.UIDebugTargets();
            PreselectedModelKinds = ItemsSourceHelper.UIPreselectedModelKinds();
        }

        private void Bind()
        {
            using var maskChanges = MaskChanges();

            var debugAppConfiguration = UnitOfWork.Context.Application.DebugOptions;

            IsFakeLicense = debugAppConfiguration.IsFakeLicense;
            IsOnlineLicenseToBeChecked = debugAppConfiguration.IsOnlineLicenseToBeChecked;

            UserName = debugAppConfiguration.UserName;
            UserPassword = debugAppConfiguration.UserPassword;
            UserAuthenticationKind = debugAppConfiguration.UserAutenthicationKind;
            UserCompanyInternalId = debugAppConfiguration.UserCompanyInternalId;

            HasUserAllSwFeaturesProfile = debugAppConfiguration.HasUserAllSwFeaturesProfile;
            HasUserAllTammMobileCodesEnabled = debugAppConfiguration.HasUserAllTammMobileCodesEnabled;
            IsAutoLogin = debugAppConfiguration.IsAutoLogin;
            IsOnlineLogin = debugAppConfiguration.IsOnlineLogin;

            SelectedPreselectedModelKind = PreselectedModelKinds.FirstOrDefault(x => x.Value == debugAppConfiguration.PreselectedModelKind);

            IsEnableDeviceSecurityKeysDownloadForced = debugAppConfiguration.IsEnableDeviceSecurityKeysDownloadForced;

            IsCommDemo = debugAppConfiguration.IsCommDemo;

            IsPreBind = debugAppConfiguration.IsPreBind;
            IsPreBindFirmware = debugAppConfiguration.IsPreBindFirmware;

            IsDebugPageEnabled = debugAppConfiguration.IsDebugPageEnabled;

            IsBreakOnTag = debugAppConfiguration.IsBreakOnTag.WaitOne(0);
            IsBreakOnTag = debugAppConfiguration.IsBreakOnTag.WaitOne(0);

            BindSelectedDebugTargets();

            var logTags = UnitOfWork.Context.Application.DiagnosticsOptions.LogTags;

            IsApplicationStartToggled = true || logTags.GetFlag(TMLogTag.ApplicationStart);
            IsApplicationStartEnabled = false;

            IsNavigationToggled = logTags.GetFlag(TMLogTag.Navigation);
            IsNavigationEnabled = true;

            IsValidationToggled = logTags.GetFlag(TMLogTag.Validation);
            IsValidationEnabled = true;

            IsBindingToggled = logTags.GetFlag(TMLogTag.Binding);
            IsBindingEnabled = true;

            IsTaskExecutionToggled = logTags.GetFlag(TMLogTag.TaskExecution);
            IsTaskExecutionEnabled = true;

            IsDatabaseCheckToggled = true || logTags.GetFlag(TMLogTag.DatabaseCheck);
            IsDatabaseCheckEnabled = false;

            IsSynchronizationWithServerToggled = logTags.GetFlag(TMLogTag.SynchronizationWithServer);
            IsSynchronizationWithServerEnabled = true;

            IsDeviceSecurityKeysToggled = true || logTags.GetFlag(TMLogTag.DeviceSecurityKeys);
            IsDeviceSecurityKeysEnabled = false;

            IsConfigurationCheckToggled = true || logTags.GetFlag(TMLogTag.ConfigurationCheck);
            IsConfigurationCheckEnabled = false;

            IsLoginToggled = true || logTags.GetFlag(TMLogTag.Login);
            IsLoginEnabled = false;

            IsDeviceActivityToggled = true || logTags.GetFlag(TMLogTag.DeviceActivity);
            IsDeviceActivityEnabled = false;

            IsDeviceCommFlowToggled = logTags.GetFlag(TMLogTag.DeviceCommFlow);
            IsDeviceCommFlowEnabled = true;

            IsDeviceIOToggled = logTags.GetFlag(TMLogTag.DeviceIO);
            IsDeviceIOEnabled = true;

            IsThirdPartyToggled = true || logTags.GetFlag(TMLogTag.ThirdParty);
            IsThirdPartyEnabled = false;

            IsUploadActivitiesToggled = true || logTags.GetFlag(TMLogTag.UploadActivities);
            IsUploadActivitiesEnabled = false;

            IsDownloadActivitiesToggled = true || logTags.GetFlag(TMLogTag.DownloadActivities);
            IsDownloadActivitiesEnabled = false;

            IsWalkByToggled = true || logTags.GetFlag(TMLogTag.WalkBy);
            IsWalkByEnabled = false;

            IsDeviceCommunicationTestWithMdmServiceToggled = logTags.GetFlag(TMLogTag.DeviceCommunicationTestWithMdmService);
            IsDeviceCommunicationTestWithMdmServiceEnabled = true;
        }

        private void BindSelectedDebugTargets()
        {
            List<object> debugTargets = new List<object>();
            var svcDebugSettings = UnitOfWork.Context.Application.DebugOptions;

            foreach (var debugTarget in svcDebugSettings.Targets)
            {
                bool isEnabledDebugTarget = debugTarget.Value;
                if (!isEnabledDebugTarget)
                    continue;

                TrnUIValue<TMDebugTarget> debugTargetFromList = DebugTargets.FirstOrDefault(x => x.Value == debugTarget.Key);
                debugTargets.Add(debugTargetFromList);
            }

            SelectedDebugTargets = debugTargets;
        }

        private void OnDebugTargetsSelectionChanged(List<object> selectedDebugTargets)
        {
            bool isDisallowedAssignment = IsDisallowedAssignment();
            if (isDisallowedAssignment)
                return;

            var convertedDebugTargets = selectedDebugTargets.OfType<TrnUIValue<TMDebugTarget>>()?
                                                   .Select(x => x.Value)?
                                                   .ToList() ?? new List<TMDebugTarget>();

            //TMBL [SHARING] update settings
            var debugOptions = UnitOfWork.Context.Application.Services.GetRequiredService<ITrnOptionsSingleton<TMDebugOptions>>();

            var debugTargets = debugOptions.Value.Targets;

            debugTargets.Clear();

            foreach (var convertedDebugTarget in convertedDebugTargets)
            {
                debugTargets.SetFlag(convertedDebugTarget, true);
            }

            debugOptions.NotifyChange();
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            base.OnPropertyChanged(args);

            if (MaskedChanges)
                return;

            bool isDisallowedAssignment = IsDisallowedAssignment();
            if (isDisallowedAssignment)
                return;

            Action<string, Action> fAssignPropertyIfNeeded = (propertyName, fAssignToAppSettings) =>
            {
                if (args.PropertyName == propertyName)
                    fAssignToAppSettings();
            };

            //TMBL [SHARING] update settings

            var debugSettingsSingleton = UnitOfWork.Context.Application.Services.GetRequiredService<ITrnOptionsSingleton<TMDebugOptions>>();
            var debugSettings = debugSettingsSingleton.Value;

            fAssignPropertyIfNeeded(nameof(IsFakeLicense), () => debugSettings.IsFakeLicense = IsFakeLicense);
            fAssignPropertyIfNeeded(nameof(IsOnlineLicenseToBeChecked), () => debugSettings.IsOnlineLicenseToBeChecked = IsOnlineLicenseToBeChecked);

            fAssignPropertyIfNeeded(nameof(UserName), () => debugSettings.UserName = UserName);
            fAssignPropertyIfNeeded(nameof(UserPassword), () => debugSettings.UserPassword = UserPassword);
            fAssignPropertyIfNeeded(nameof(UserAuthenticationKind), () => debugSettings.UserAutenthicationKind = UserAuthenticationKind);
            fAssignPropertyIfNeeded(nameof(UserCompanyInternalId), () => debugSettings.UserCompanyInternalId = UserCompanyInternalId);

            fAssignPropertyIfNeeded(nameof(HasUserAllSwFeaturesProfile), () => debugSettings.HasUserAllSwFeaturesProfile = HasUserAllSwFeaturesProfile);
            fAssignPropertyIfNeeded(nameof(HasUserAllTammMobileCodesEnabled), () => debugSettings.HasUserAllTammMobileCodesEnabled = HasUserAllTammMobileCodesEnabled);

            fAssignPropertyIfNeeded(nameof(IsAutoLogin), () => debugSettings.IsAutoLogin = IsAutoLogin);
            fAssignPropertyIfNeeded(nameof(IsOnlineLogin), () => debugSettings.IsOnlineLogin = IsOnlineLogin);

            fAssignPropertyIfNeeded(nameof(SelectedPreselectedModelKind), () =>
            {
                using (MaskChanges())
                    debugSettings.PreselectedModelKind = SelectedPreselectedModelKind?.Value;
            });
            fAssignPropertyIfNeeded(nameof(IsEnableDeviceSecurityKeysDownloadForced), () => debugSettings.IsEnableDeviceSecurityKeysDownloadForced = IsEnableDeviceSecurityKeysDownloadForced);

            fAssignPropertyIfNeeded(nameof(IsCommDemo), () => debugSettings.IsCommDemo = IsCommDemo);

            fAssignPropertyIfNeeded(nameof(IsPreBind), () => debugSettings.IsPreBind = IsPreBind);

            fAssignPropertyIfNeeded(nameof(IsPreBindFirmware), () => debugSettings.IsPreBindFirmware = IsPreBindFirmware);

            fAssignPropertyIfNeeded(nameof(IsDebugPageEnabled), () => debugSettings.IsDebugPageEnabled = IsDebugPageEnabled);

            fAssignPropertyIfNeeded(nameof(IsBreakOnError), () => IsBreakOnError.IfTrue(
                                                                                    () => debugSettings.IsBreakOnError.Set(),
                                                                                    () => debugSettings.IsBreakOnError.Reset()));
            fAssignPropertyIfNeeded(nameof(IsBreakOnTag), () => IsBreakOnTag.IfTrue(
                                                                                    () => debugSettings.IsBreakOnTag.Set(),
                                                                                    () => debugSettings.IsBreakOnTag.Reset()));

            debugSettingsSingleton.NotifyChange();
        }

        protected override void OnNavigatedFrom(ITrnNavigationParameters parameters)
        {
            SaveConfiguration();
            base.OnNavigatedFrom(parameters);
        }

        private void SaveConfiguration()
        {
            //TMBL [SHARING] update settings

            //var logTags = UnitOfWork.Context.Options.Application.Diagnostics.LogTags;

            //logTags.SetFlag(TMLogTag.ApplicationStart, true);
            //IsApplicationStartEnabled = false;

            //logTags.SetFlag(TMLogTag.Navigation, IsNavigationToggled);

            //logTags.SetFlag(TMLogTag.Validation, IsValidationToggled);

            //logTags.SetFlag(TMLogTag.Binding, IsBindingToggled);

            //logTags.SetFlag(TMLogTag.TaskExecution, IsTaskExecutionToggled);

            //logTags.SetFlag(TMLogTag.DatabaseCheck, true);

            //logTags.SetFlag(TMLogTag.SynchronizationWithServer, IsSynchronizationWithServerToggled);

            //logTags.SetFlag(TMLogTag.DeviceSecurityKeys, true);

            //logTags.SetFlag(TMLogTag.ConfigurationCheck, true);

            //logTags.SetFlag(TMLogTag.Login, true);

            //logTags.SetFlag(TMLogTag.DeviceActivity, true);

            //logTags.SetFlag(TMLogTag.DeviceCommFlow, IsDeviceCommFlowToggled);

            //logTags.SetFlag(TMLogTag.DeviceIO, IsDeviceIOToggled);

            //logTags.SetFlag(TMLogTag.ThirdParty, true);

            //logTags.SetFlag(TMLogTag.UploadActivities, true);

            //logTags.SetFlag(TMLogTag.DownloadActivities, true);

            //logTags.SetFlag(TMLogTag.WalkBy, true);

            //logTags.SetFlag(TMLogTag.DeviceCommunicationTestWithMdmService, IsDeviceCommunicationTestWithMdmServiceToggled);

            //UnitOfWork.Context.Application.PlatformService.WriteDiagnosticsConfigurationToFile(UnitOfWork.Context.Options.Application);

            //UnitOfWork.Context.Application.PlatformService.ReadDiagnosticsConfigurationFromFile(UnitOfWork.Context.Options.Application);
        }

        #region debug page
        private async Task HeightProgressDialogAsync()
        {
            try
            {

                var doWorkTask = new HeighProgressDummyTask(UnitOfWork.Logger);
                await Navigation.ShowProgressAsync(doWorkTask, UnitOfWork);

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
            }
        }

        private class HeighProgressDummyTask : TrnTask
        {
            public HeighProgressDummyTask(ITrnLogger logger)
                : base(nameof(HeighProgressDummyTask), logger)
            {
            }

            protected override async Task<TrnTaskOutcome<bool>> DoWorkAsync()
            {
                for (int i = 1; i < 6; i++)
                {
                    await WaitWithProgressAsync(20, new Faker().Lorem.Sentence(i * 4));
                }

                return new TrnTaskOutcome<bool>(true);
            }
        }

        private Task ExecuteToogleIsEnabledTrackTouch()
        {
            return StartInvokeOnMainThreadAsync(() =>
            {
                IsEnabledTrackTouch = !IsEnabledTrackTouch;
                IsCommunicationTypesEditable = !IsCommunicationTypesEditable;
            });
        }

        protected void OnTouchCountChanged(object sender, EventArgs args)
        {
            TrnToastEvent.ResolveAndPublish($"Touched {TouchCount} times");
        }

        private async Task DoDBDbWorkForceDataReadingActivityAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (UnitOfWork.HoldConnection())
                {
                    var workForceDataReadings = await UnitOfWork.DbService.SearchWorkForceDataReadingsAsync("0001", false, cancellationToken);

                    var item = workForceDataReadings.FirstOrDefault();

                    item.Status = WorkForceDataReadingActivityStatus.Completed;
                    item.SupplyPointCode = "1123124234";

                    await UnitOfWork.DbService.UpdateWorkForceDataReadingActivityAsync(item, cancellationToken);

                    var workForceDataReadings2 = await UnitOfWork.DbService.SearchWorkForceDataReadingsAsync("0001", false, cancellationToken);

                    var massiveWorkForceDataReadingOrders = await UnitOfWork.DbService.SearchMassiveWorkForceDataReadingOrdersAsync("12312", false, cancellationToken);
                    var massiveWorkForceDataReadingOrderitem = massiveWorkForceDataReadingOrders.FirstOrDefault();

                    massiveWorkForceDataReadingOrderitem.Status = MassiveWorkForceDataReadingOrderStatus.New;// "Y";
                    massiveWorkForceDataReadingOrderitem.PercentageCompletionThreshold = 102.24;
                    await UnitOfWork.DbService.UpdateMassiveWorkForceDataReadingOrderAsync(massiveWorkForceDataReadingOrderitem, cancellationToken);

                    var massiveWorkForceDataReadingOrderitem2 = await UnitOfWork.DbService.SearchMassiveWorkForceDataReadingOrdersAsync(null, "0001", cancellationToken);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task CopyAppPathToClipboardAsync()
        {
            try
            {
                await Clipboard.SetTextAsync(UnitOfWork.Context.Application.FileStorageOptions.AppPath);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        //TMBL [GME_CODE_REVIEW] Move to Unit Test
        private async Task ExportDeviceDataToCsvAsync()
        {
            var context = UnitOfWork.Context;

            var model = DeviceModelKind.ElsterA1700;
            var device = new TMDevice(nameof(DebugAppConfigurationPageViewModel), KnownDeviceModels.Instance.GetKnownDeviceModel(model), UnitOfWork.Logger);
            device.SerialNumber.Value = KnownDeviceModels.LdnForElsterA1700Demo;
            context.Stage.Device.Acquire(device);


            //DeviceReadingsSearchResult SearchResult = new DeviceReadingsSearchResult();
            //var path = System.IO.Path.Combine(UnitOfWork.Context.Application.StorageInfo.ImportPath.FullPath, "LettureElster.json");

            //var content = System.IO.File.ReadAllText(path);

            //List<StringBuilder> RawTraceSamplesDayStringList = content.DeserializeJson<List<StringBuilder>>(TrnJsonSettings.Legacy);

            //foreach (var item in RawTraceSamplesDayStringList)
            //{
            //    string rawData = item.ToString();

            //    try
            //    {
            //        GMEMobileElster mapper = new GMEMobileElster();
            //        string address = "Unused";
            //        GMEMobileElster.DecodeTST(rawData.Substring(2, 8), out DateTime referanceDate);
            //        List<MeterTrace> traces = mapper.Extract(referanceDate, rawData, address);
            //        List<DeviceReading> readings = traces.DailyMeterTracesToDeviceReadings();

            //        var traceNormalizer = new DeviceTraceDataNormalizer();
            //        traceNormalizer.Setup(UnitOfWork.Context);
            //        var traces2 = traceNormalizer.Normalize(readings);
            //        await new DeviceDataTraceCsvExporter(UnitOfWork.Context).ExportAsync(traces2);

            //        SearchResult.Data.AddRange(readings);
            //    }
            //    catch (Exception ex)
            //    {
            //        UnitOfWork.Logger.WriteError(ex, b => b.Add($"Raw data {rawData}"));
            //    }
            //}

            await ExportDeviceEventsDataToCsvAsync();

            await ExportDeviceTotalizerDataToCsvAsync();

            await ExportDeviceTraceDataToCsvAsync();
        }

        private async Task ExportDeviceTraceDataToCsvAsync()
        {
            var context = UnitOfWork.Context;

            var model = DeviceModelKind.EmhLZQJ;
            var device = new TMDevice(nameof(DebugAppConfigurationPageViewModel), KnownDeviceModels.Instance.GetKnownDeviceModel(model), UnitOfWork.Logger);
            device.SerialNumber.Value = "EMH08837344";
            context.Stage.Device.Acquire(device);

            DeviceDataQuarterHourlyTraceCsvExporter exporter = new DeviceDataQuarterHourlyTraceCsvExporter(context);

            CultureInfo cultureInfo = CultureInfo.InvariantCulture;

            DateTime dtNow = DateTime.Now;
            DateTime dateTime1 = DateTime.Now.AddMinutes(-100);
            DateTime dateTime2 = DateTime.Now.AddMinutes(-100);

            var samples = new List<DeviceMeasureSampleMainInfo>();
            int y = 0;
            for (int i = 1; i <= 100; i++)
            {
                DeviceMeasureValidity validity = y switch
                {
                    0 => DeviceMeasureValidity.Valid,
                    1 => DeviceMeasureValidity.Invalid,
                    2 => DeviceMeasureValidity.Null,
                    3 => DeviceMeasureValidity.Outage,
                    _ => throw new NotImplementedException(),
                };
                y++;
                if (y == 4)
                    y = 0;

                var sample = new DeviceMeasureSampleMainInfo
                {
                    Tariff = DeviceMeasureTariff.All,
                    Validity = validity,
                    Value = i
                };

                samples.Add(sample);
            }

            List<DeviceTraceSearchResultDescriptor> data = new List<DeviceTraceSearchResultDescriptor>
            {
               new DeviceTraceSearchResultDescriptor
               {
                   SerialNumber=device.SerialNumber.Value,
                   ModelKind= device.Model.Kind,
                   OperatorId = context.User.OperatorId,
                   SearchTimestamp = dtNow,
                   Timestamp= dateTime1,
                   UnitOfMeasure = UnitMeasure.Wh,
                   MeasureKind = DeviceMeasureKind.ExportedActiveEnergy,
                   Representation = DeviceMeasureRepresentation.Index,
                   TraceSamples = samples,
                   SamplingKind = DeviceMeasureSamplingKind.Instantaneous,
               },
            };

            await exporter.ExportAsync(data);
        }

        private async Task ExportDeviceEventsDataToCsvAsync()
        {
            var context = UnitOfWork.Context;

            var model = DeviceModelKind.SamgasRse169;
            var device = new TMDevice(nameof(DebugAppConfigurationPageViewModel), KnownDeviceModels.Instance.GetKnownDeviceModel(model), UnitOfWork.Logger);

            device.SerialNumber.Value = KnownDeviceModels.LdnForSamgas169Demo;

            context.Stage.Device.Acquire(device);

            var exporter = new DeviceDataNonMetrologicalEventsCsvExporter(context);

            CultureInfo cultureInfo = CultureInfo.InvariantCulture;

            DateTime dtNow = DateTime.Now;
            DateTime dateTimeEvent1 = DateTime.Now.AddMinutes(-100);
            DateTime dateTimeEvent2 = DateTime.Now.AddMinutes(-100);

            List<DeviceEventSearchResultDescriptor> data = new List<DeviceEventSearchResultDescriptor>
            {
                //new DeviceEventSearchResultDescriptor
                //{
                //    SerialNumber=device.SerialNumber.Value,
                //    ModelKind= device.Model.Kind,
                //    EventKind= DeviceEventKind.Standard,
                //    OperatorId = context.User.OperatorId,
                //    SearchTimestamp = dtNow,
                //    Timestamp= dateTimeEvent1,
                //    UnitOfMeasure = UnitMeasure.Undefined,
                //    Event = new DeviceEvent()
                //    {
                //         Timestamp = DateTime.Now,
                //         Info = DeviceEventsMapper.GetInfo(device.Model.Kind.GetHesProtocolCode(), "CODE1", MdmDeviceEventQueue.NonMetrological),

                //    //    Timestamp= dateTimeEvent1,
                //    //    Code = "CODE1",
                //    //    ID = "ID1",
                //    //    Kind= DeviceEventKind.Standard,
                //    //    MdmEvent = MdmDeviceEvent.AtmosphericPressureSensorError,
                //    //    RaiseKind = DeviceEventRaiseKind.Instant,
                //    //    RawDescription = "DES1",
                //    //}
                //},
                //new DeviceEventSearchResultDescriptor
                // {
                //     SerialNumber=device.SerialNumber.Value,
                //     ModelKind= device.Model.Kind,
                //     EventKind= DeviceEventKind.Metrologic,
                //     OperatorId = context.User.OperatorId,
                //     SearchTimestamp = dtNow,
                //     Timestamp= dateTimeEvent2,
                //     UnitOfMeasure = UnitMeasure.Undefined,
                //     Event = new DeviceEvent(){
                //         Timestamp= dateTimeEvent2,
                //         Code = "CODE2",
                //         ID = "ID2",
                //         Kind= DeviceEventKind.Metrologic,
                //         MdmEvent = MdmDeviceEvent.BaseTemperatureUpdated,
                //         RaiseKind = DeviceEventRaiseKind.End,
                //         RawDescription = "DES2",
                //     }
                //}
            };

            await exporter.ExportAsync(data);
        }

        private async Task ExportDeviceTotalizerDataToCsvAsync()
        {
            var context = UnitOfWork.Context;

            var model = DeviceModelKind.EmhLZQJ;
            var device = new TMDevice(nameof(DebugAppConfigurationPageViewModel), KnownDeviceModels.Instance.GetKnownDeviceModel(model), UnitOfWork.Logger);
            device.SerialNumber.Value = "EMH08837344";
            context.Stage.Device.Acquire(device);

            var exporter = new ElectricDeviceDataBillingPeriodTotalizerCsvExporter(context);

            CultureInfo cultureInfo = CultureInfo.InvariantCulture;

            DateTime dtNow = DateTime.Now;
            DateTime dateTime1 = DateTime.Now.AddMinutes(-100);
            DateTime dateTime2 = DateTime.Now.AddMinutes(-100);

            List<DeviceTotalizersSearchResultDescriptor> data = new List<DeviceTotalizersSearchResultDescriptor>
            {
               new DeviceTotalizersSearchResultDescriptor
               {
                   SerialNumber=device.SerialNumber.Value,
                   ModelKind= device.Model.Kind,
                   OperatorId = context.User.OperatorId,
                   SearchTimestamp = dtNow,
                   Timestamp= dateTime1,
                   UnitOfMeasure = UnitMeasure.Wh,
                   MeasureKind = DeviceMeasureKind.ExportedActiveEnergy,
                   Representation = DeviceMeasureRepresentation.Index,
                   Totalizers = new List<DeviceMeasureSampleMainInfo>
                   {
                       new DeviceMeasureSampleMainInfo { Tariff = DeviceMeasureTariff.All, Validity = DeviceMeasureValidity.Valid, Value = 1.1 },
                       new DeviceMeasureSampleMainInfo { Tariff = DeviceMeasureTariff.T1, Validity = DeviceMeasureValidity.Valid, Value = 1.11 },
                       new DeviceMeasureSampleMainInfo { Tariff = DeviceMeasureTariff.T5, Validity = DeviceMeasureValidity.Valid, Value = 1.15 }
                   }
               },
               new DeviceTotalizersSearchResultDescriptor
                {
                    SerialNumber=device.SerialNumber.Value,
                    ModelKind= device.Model.Kind,
                    OperatorId = context.User.OperatorId,
                    SearchTimestamp = dtNow,
                    Timestamp= dateTime2,
                    UnitOfMeasure = UnitMeasure.W,
                    MeasureKind = DeviceMeasureKind.ImportedActiveEnergy,
                    Representation = DeviceMeasureRepresentation.Max,
                    Totalizers = new List<DeviceMeasureSampleMainInfo>
                    {
                        new DeviceMeasureSampleMainInfo { Tariff = DeviceMeasureTariff.All, Validity = DeviceMeasureValidity.Valid, Value = 2.2 }
                    }
            }
            };

            await exporter.ExportAsync(data);
        }

        private async Task DoDbTestsAsync()
        {
            try
            {
                await TestDeviceLoadProfilesRawDataAsync();
                await TestDeviceReadingsRawDataAsync();
                //await TestDeviceEventsRawData();

                await Navigation.ShowMessageAsync(UnitOfWork.Context.Application.Title, $"Done {nameof(DoDbTestsAsync)}");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
            }
        }

        //TMBL [DATI_ISOLA] move to simulator
        private Task TestDeviceLoadProfilesRawDataAsync()
        {
            //var item = new DbDeviceLoadProfilesRawData
            //{
            //    Id = 1,
            //    OperatorId = UnitOfWork.Context.User.OperatorId,
            //    Content = "Test 1",
            //    MeasureKind = DeviceMeasureKind.Qb,
            //    UnitOfMeasure = Core.UnitMeasure.SMc,
            //    ModelKind = DeviceModelKind.IskraMT880,
            //    SentDate = null,
            //    SerialNumber = KnownDeviceModels.LdnForIskraMT880Demo,
            //    Timestamp = DateTime.Now.AddMinutes(20),
            //    SearchTimestamp = DateTime.Now.AddMinutes(120),
            //    AcquireTimestamp = DateTime.Now,
            //    MeasureSamples = new Faker<DeviceMeasureSample>()
            //                        .RuleFor(x => x.Value, f => f.Random.Double(10.2d, 200.20d))
            //                        .Generate(10)
            //};
            //await UnitOfWork.DbService.SaveDeviceLoadProfilesRawDataAsync(item).ConfigureAwait(false);
            return Task.CompletedTask;
        }

        //TMBL [DATI_ISOLA] move to simulator
        private async Task TestDeviceReadingsRawDataAsync()
        {
            CancellationToken cancellationToken = CancellationToken.None;

            using (UnitOfWork.HoldConnection())
            {
                var item = new DbDeviceReadingRawData
                {
                    Id = 1,
                    OperatorId = UnitOfWork.Context.User.OperatorId,
                    Content = "Test 1",
                    MeasureKind = DeviceMeasureKind.CompensatedVolumeInError,
                    UnitOfMeasure = Core.UnitMeasure.SMc,
                    ModelKind = DeviceModelKind.IskraMT880,
                    SentDate = DateTime.Now.AddDays(2),
                    SerialNumber = KnownDeviceModels.LdnForIskraMT880Demo,
                    Timestamp = DateTime.Now.AddMinutes(20),
                    SearchTimestamp = DateTime.Now.AddMinutes(120),
                    MeasureSamples = new List<DeviceMeasureSampleMainInfo>()
                    {
                       new DeviceMeasureSampleMainInfo { Tariff = DeviceMeasureTariff.All, Validity = DeviceMeasureValidity.Valid, Value = 12.7d },
                       new DeviceMeasureSampleMainInfo { Tariff = DeviceMeasureTariff.T1, Validity = DeviceMeasureValidity.Valid, Value = 2.1d },
                       new DeviceMeasureSampleMainInfo { Tariff = DeviceMeasureTariff.T2, Validity = DeviceMeasureValidity.Valid, Value = 33.2d },
                       new DeviceMeasureSampleMainInfo { Tariff = DeviceMeasureTariff.T3, Validity = DeviceMeasureValidity.Valid, Value = 23.2d },
                       new DeviceMeasureSampleMainInfo { Tariff = DeviceMeasureTariff.T4, Validity = DeviceMeasureValidity.Valid, Value = 1.2d },
                       new DeviceMeasureSampleMainInfo { Tariff = DeviceMeasureTariff.T5, Validity = DeviceMeasureValidity.Valid, Value = 3.2d },
                       new DeviceMeasureSampleMainInfo { Tariff = DeviceMeasureTariff.T6, Validity = DeviceMeasureValidity.Valid, Value = 5.1d },
                   }
                };
                await UnitOfWork.DbService.CreateDeviceReadingsRawDataAsync(item.EnvelopInList(), cancellationToken);

                var searchedItems = await UnitOfWork.DbService.SearchDeviceReadingsRawDataAsync
                (
                    new TrnLongFilter(1),
                    new TrnStringFilter(UnitOfWork.Context.User.OperatorId),
                    null, null, null, null, null, null, null, null, null, null, null, cancellationToken
                );
                var firstFoundItem = searchedItems.FirstOrDefault();

                await UnitOfWork.DbService.CreateDeviceReadingsRawDataAsync(firstFoundItem.EnvelopInList(), cancellationToken);
                var firstFoundItem1 = await UnitOfWork.DbService.SearchDeviceReadingsRawDataAsync
                (
                    new TrnLongFilter(1),
                    new TrnStringFilter(UnitOfWork.Context.User.OperatorId),
                    null, null, null, null, null, null, null, null, null, null, null, cancellationToken
                );
            }
        }

        //private async Task TestDeviceEventsRawData()
        //{
        //    var deviceEvent = new DeviceEvent("40", "Accensione (Power Up)", DeviceEventRaiseKind.Start, DeviceEventKind.Metrologic) { Code = "40" };
        //    var eventsRawData = new DbDeviceEventRawData
        //    {
        //        Id = 1,
        //        OperatorId = UnitOfWork.Context.User.OperatorId,
        //        Content = DeviceEventsRawDataRepositoryMappingHelper.TryGetDeviceEventAsJson(deviceEvent),
        //        EventQueue = DeviceEventKind.Metrologic,
        //        ModelKind = DeviceModelKind.IskraMT880,
        //        SentDate = DateTime.Now.AddDays(2),
        //        SerialNumber = KnownDeviceModels.LdnForIskraMT880Demo,
        //        Timestamp = DateTime.Now.AddMinutes(20),
        //        SearchTimestamp = DateTime.Now.AddMinutes(120),
        //        DeviceEvent = deviceEvent
        //    };
        //    await UnitOfWork.DbService.SaveDeviceEventsRawDataAsync(eventsRawData);
        //    var deviceEvent1 = new DeviceEvent("80", "Spegnimento (Power Down)", DeviceEventRaiseKind.End, DeviceEventKind.Standard) { Code = "80" };
        //    var eventsRawData1 = new DbDeviceEventRawData
        //    {
        //        Id = 2,
        //        OperatorId = UnitOfWork.Context.User.OperatorId,
        //        Content = DeviceEventsRawDataRepositoryMappingHelper.TryGetDeviceEventAsJson(deviceEvent1),
        //        EventQueue = DeviceEventKind.Metrologic,
        //        ModelKind = DeviceModelKind.IskraMT880,
        //        SentDate = DateTime.Now.AddDays(2),
        //        SerialNumber = KnownDeviceModels.LdnForIskraMT880Demo,
        //        Timestamp = DateTime.Now.AddMinutes(20),
        //        SearchTimestamp = DateTime.Now.AddMinutes(120),
        //        DeviceEvent = deviceEvent1
        //    };
        //    await UnitOfWork.DbService.SaveDeviceEventsRawDataAsync(eventsRawData1);

        //    //await UnitOfWork.DbService.DeleteDeviceEventsRawDataAsync("Satus1", eventsRawData.SentDate.Value);
        //    //var load22FromDBeventsRawData = await UnitOfWork.DbService.SearchDeviceEventsRawDataAsync(1, null, null, null, null, null, null, null, null);
        //}

        private async Task CancelAdAsync()
        {
            try
            {
                AppToAppOutcomingData outcomingData = AppToAppOutcomingData.Create(UnitOfWork.Context);
                outcomingData.Result = AppToAppExecutionResult.AbsentOrMalformedWorkOrder;
                UnitOfWork.Context.Application.PlatformService.SetOutcomingData(outcomingData);
                UnitOfWork.Context.Application.Terminate();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
            }
        }

        private async Task OkAdAsync()
        {
            try
            {
                var outcomingData = AppToAppOutcomingData.Create(UnitOfWork.Context);
                //var output = outcomingData
                //{
                //    /*ActiveEnergy = 1,
                //    ActiveEnergyOutput = 2,
                //    ActiveEnergyOutputT1 = 3,
                //    ActiveEnergyOutputT3 = 22,
                //    ActiveEnergyOutputT2 = 24.2D,
                //    ActiveEnergyOutputT4 = 4,
                //    ActiveEnergyOutputT5 = 4,
                //    ActiveEnergyOutputT6 = 2,
                //    ActiveEnergyT1 = 3,
                //    ActiveEnergyT2 = 4,
                //    ActiveEnergyT3 = 6,
                //    ActiveEnergyT4 = 5,
                //    ActiveEnergyT5 = 6,
                //    ActiveEnergyT6 = 34,
                //    ActivePeakPower = 45,
                //    ActivePeakPowerOutput = 44,
                //    ActivePeakPowerOutputT1 = 23,
                //    ActivePeakPowerOutputT2 = 4,
                //    ActivePeakPowerOutputT3 = 5,
                //    ActivePeakPowerOutputT4 = 4,
                //    ActivePeakPowerOutputT5 = 3,
                //    ActivePeakPowerOutputT6 = 6,
                //    ActivePeakPowerT2 = 2,
                //    ActivePeakPowerT1 = 3,
                //    ActivePeakPowerT3 = 5,
                //    ActivePeakPowerT4 = 6,
                //    ActivePeakPowerT5 = 5,
                //    ActivePeakPowerT6 = 5,
                //    ActivitiesOutcome = new List<TammMobileActivityOutcomeV1>(),
                //    ConvertedVolumes = 2,
                //    ConvertedVolumesT1 = 3,
                //    Manufacturer = "MANU",
                //    MeasuredVolumes = 23,
                //    MeasuredVolumesT1 = 5,
                //    Model = "BB",
                //    PrimaryElementRatioTransformer = 44,
                //    HesProtocolCode = "PROT",
                //    RawContent = new byte[] { 0x01, 0x02, 0x03, 0x03 },
                //    WorkOrderId = "0001",
                //    ReactiveEnergy = 2,
                //    ReactiveEnergyOutput = 4,
                //    ReactiveEnergyOutputT1 = 5,
                //    ReactiveEnergyOutputT2 = 4,
                //    ReactiveEnergyOutputT3 = 6,
                //    ReactiveEnergyOutputT4 = 6,
                //    ReactiveEnergyOutputT5 = 667,
                //    ReactiveEnergyOutputT6 = 5677,
                //    ReactiveEnergyT1 = 21.267,
                //    ReactiveEnergyT2 = 3,
                //    ReactiveEnergyT3 = 5,
                //    ReactiveEnergyT4 = 6,
                //    ReactiveEnergyT5 = 5,
                //    ReactiveEnergyT6 = 6,
                //    SecondaryElementRatioTransformer = 56,
                //    SerialNumber = "123567788888",
                //    TimeStamp = "00002323423",*/
                //    WorkOrderExternalId = "EXT0000011"
                //};
                outcomingData.Result = AppToAppExecutionResult.AbsentOrMalformedWorkOrder;
                UnitOfWork.Context.Application.PlatformService.SetOutcomingData(outcomingData);
                UnitOfWork.Context.Application.Terminate();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
            }
        }

        private async Task SelectCommunicationPortDialogAsync()
        {
            try
            {
                var selectedCommunicationPort = await Navigation.ShowCommDeviceSelectionDialogAsync();
                await Navigation.ShowMessageAsync("Selected Communication Port", $"Is {selectedCommunicationPort.Outcome}");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
            }
        }

        private async Task ShowSimulationDialogAsync()
        {
            try
            {
                var simulationInfo = new SMPRSimulationInfo
                {
                    Request = new DebugSMPRRequest()
                };
                await Navigation.ShowSMPRSimulationDialogAsync(simulationInfo);
            }
            catch (Exception ex)
            {
                await Navigation.ShowErrorAsync(ex);
            }
        }
        #endregion

        private bool IsDisallowedAssignment()
        {
            bool disallowAssignment = _isDestroyed;
            disallowAssignment |= MaskedChanges;
            disallowAssignment |= UnitOfWork is null;
            return disallowAssignment;
        }

        private bool _isApplicationStartToggled;
        public bool IsApplicationStartToggled
        {
            get => _isApplicationStartToggled;
            set => SetProperty(ref _isApplicationStartToggled, value);
        }
        private bool _isApplicationStartEnabled;
        public bool IsApplicationStartEnabled
        {
            get => _isApplicationStartEnabled;
            set => SetProperty(ref _isApplicationStartEnabled, value);
        }

        private bool _isNavigationToggled;
        public bool IsNavigationToggled
        {
            get => _isNavigationToggled;
            set => SetProperty(ref _isNavigationToggled, value);
        }
        private bool _isNavigationEnabled;
        public bool IsNavigationEnabled
        {
            get => _isNavigationEnabled;
            set => SetProperty(ref _isNavigationEnabled, value);
        }

        private bool _isValidationToggled;
        public bool IsValidationToggled
        {
            get => _isValidationToggled;
            set => SetProperty(ref _isValidationToggled, value);
        }
        private bool _isValidationEnabled;
        public bool IsValidationEnabled
        {
            get => _isValidationEnabled;
            set => SetProperty(ref _isValidationEnabled, value);
        }

        private bool _isBindingToggled;
        public bool IsBindingToggled
        {
            get => _isBindingToggled;
            set => SetProperty(ref _isBindingToggled, value);
        }
        private bool _isBindingEnabled;
        public bool IsBindingEnabled
        {
            get => _isBindingEnabled;
            set => SetProperty(ref _isBindingEnabled, value);
        }

        private bool _isTaskExecutionToggled;
        public bool IsTaskExecutionToggled
        {
            get => _isTaskExecutionToggled;
            set => SetProperty(ref _isTaskExecutionToggled, value);
        }
        private bool _isTaskExecutionEnabled;
        public bool IsTaskExecutionEnabled
        {
            get => _isTaskExecutionEnabled;
            set => SetProperty(ref _isTaskExecutionEnabled, value);
        }

        private bool _isDatabaseCheckToggled;
        public bool IsDatabaseCheckToggled
        {
            get => _isDatabaseCheckToggled;
            set => SetProperty(ref _isDatabaseCheckToggled, value);
        }
        private bool _isDatabaseCheckEnabled;
        public bool IsDatabaseCheckEnabled
        {
            get => _isDatabaseCheckEnabled;
            set => SetProperty(ref _isDatabaseCheckEnabled, value);
        }

        private bool _isSynchronizationWithServerToggled;
        public bool IsSynchronizationWithServerToggled
        {
            get => _isSynchronizationWithServerToggled;
            set => SetProperty(ref _isSynchronizationWithServerToggled, value);
        }
        private bool _isSynchronizationWithServerEnabled;
        public bool IsSynchronizationWithServerEnabled
        {
            get => _isSynchronizationWithServerEnabled;
            set => SetProperty(ref _isSynchronizationWithServerEnabled, value);
        }

        private bool _isDeviceSecurityKeysToggled;
        public bool IsDeviceSecurityKeysToggled
        {
            get => _isDeviceSecurityKeysToggled;
            set => SetProperty(ref _isDeviceSecurityKeysToggled, value);
        }
        private bool _isDeviceSecurityKeysEnabled;
        public bool IsDeviceSecurityKeysEnabled
        {
            get => _isDeviceSecurityKeysEnabled;
            set => SetProperty(ref _isDeviceSecurityKeysEnabled, value);
        }

        private bool _isConfigurationCheckToggled;
        public bool IsConfigurationCheckToggled
        {
            get => _isConfigurationCheckToggled;
            set => SetProperty(ref _isConfigurationCheckToggled, value);
        }
        private bool _isConfigurationCheckEnabled;
        public bool IsConfigurationCheckEnabled
        {
            get => _isConfigurationCheckEnabled;
            set => SetProperty(ref _isConfigurationCheckEnabled, value);
        }

        private bool _isLoginToggled;
        public bool IsLoginToggled
        {
            get => _isLoginToggled;
            set => SetProperty(ref _isLoginToggled, value);
        }

        private bool _isLoginEnabled;
        public bool IsLoginEnabled
        {
            get => _isLoginEnabled;
            set => SetProperty(ref _isLoginEnabled, value);
        }

        private bool _isDeviceActivityToggled;
        public bool IsDeviceActivityToggled
        {
            get => _isDeviceActivityToggled;
            set => SetProperty(ref _isDeviceActivityToggled, value);
        }

        private bool _isDeviceActivityEnabled;
        public bool IsDeviceActivityEnabled
        {
            get => _isDeviceActivityEnabled;
            set => SetProperty(ref _isDeviceActivityEnabled, value);
        }

        private bool _isDeviceCommFlowToggled;
        public bool IsDeviceCommFlowToggled
        {
            get => _isDeviceCommFlowToggled;
            set => SetProperty(ref _isDeviceCommFlowToggled, value);
        }

        private bool _isDeviceCommFlowEnabled;
        public bool IsDeviceCommFlowEnabled
        {
            get => _isDeviceCommFlowEnabled;
            set => SetProperty(ref _isDeviceCommFlowEnabled, value);
        }

        private bool _isDeviceIOToggled;
        public bool IsDeviceIOToggled
        {
            get => _isDeviceIOToggled;
            set => SetProperty(ref _isDeviceIOToggled, value);
        }

        private bool _isDeviceIOEnabled;
        public bool IsDeviceIOEnabled
        {
            get => _isDeviceIOEnabled;
            set => SetProperty(ref _isDeviceIOEnabled, value);
        }

        private bool _isThirdPartyToggled;
        public bool IsThirdPartyToggled
        {
            get => _isThirdPartyToggled;
            set => SetProperty(ref _isThirdPartyToggled, value);
        }
        private bool _isThirdPartyEnabled;
        public bool IsThirdPartyEnabled
        {
            get => _isThirdPartyEnabled;
            set => SetProperty(ref _isThirdPartyEnabled, value);
        }

        private bool _isUploadActivitiesToggled;
        public bool IsUploadActivitiesToggled
        {
            get => _isUploadActivitiesToggled;
            set => SetProperty(ref _isUploadActivitiesToggled, value);
        }
        private bool _isUploadActivitiesEnabled;
        public bool IsUploadActivitiesEnabled
        {
            get => _isUploadActivitiesEnabled;
            set => SetProperty(ref _isUploadActivitiesEnabled, value);
        }

        private bool _isDownloadActivitiesToggled;
        public bool IsDownloadActivitiesToggled
        {
            get => _isDownloadActivitiesToggled;
            set => SetProperty(ref _isDownloadActivitiesToggled, value);
        }
        private bool _isDownloadActivitiesEnabled;
        public bool IsDownloadActivitiesEnabled
        {
            get => _isDownloadActivitiesEnabled;
            set => SetProperty(ref _isDownloadActivitiesEnabled, value);
        }

        private bool _isWalkByToggled;
        public bool IsWalkByToggled
        {
            get => _isWalkByToggled;
            set => SetProperty(ref _isWalkByToggled, value);
        }
        private bool _isWalkByEnabled;
        public bool IsWalkByEnabled
        {
            get => _isWalkByEnabled;
            set => SetProperty(ref _isWalkByEnabled, value);
        }

        private bool _isDeviceCommunicationTestWithMdmServiceToggled;
        public bool IsDeviceCommunicationTestWithMdmServiceToggled
        {
            get => _isDeviceCommunicationTestWithMdmServiceToggled;
            set => SetProperty(ref _isDeviceCommunicationTestWithMdmServiceToggled, value);
        }
        private bool _isDeviceCommunicationTestWithMdmServiceEnabled;
        public bool IsDeviceCommunicationTestWithMdmServiceEnabled
        {
            get => _isDeviceCommunicationTestWithMdmServiceEnabled;
            set => SetProperty(ref _isDeviceCommunicationTestWithMdmServiceEnabled, value);
        }

        private string _userName;
        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        private string _userPassword;
        public string UserPassword
        {
            get => _userPassword;
            set => SetProperty(ref _userPassword, value);
        }

        private TrnAuthenticationKind _userAuthenticationKind;
        public TrnAuthenticationKind UserAuthenticationKind
        {
            get => _userAuthenticationKind;
            set => SetProperty(ref _userAuthenticationKind, value);
        }

        private string _userCompanyInternalId;
        public string UserCompanyInternalId
        {
            get => _userCompanyInternalId;
            set => SetProperty(ref _userCompanyInternalId, value);
        }

        private bool _isFakeLicense;
        public bool IsFakeLicense
        {
            get => _isFakeLicense;
            set => SetProperty(ref _isFakeLicense, value);
        }

        private bool _isOnlineLicenseToBeChecked;
        public bool IsOnlineLicenseToBeChecked
        {
            get => _isOnlineLicenseToBeChecked;
            set => SetProperty(ref _isOnlineLicenseToBeChecked, value);
        }

        private bool _hasUserAllSwFeaturesProfile;
        public bool HasUserAllSwFeaturesProfile
        {
            get => _hasUserAllSwFeaturesProfile;
            set => SetProperty(ref _hasUserAllSwFeaturesProfile, value);
        }

        private bool _hasUserAllTammMobileCodesEnabled;
        public bool HasUserAllTammMobileCodesEnabled
        {
            get => _hasUserAllTammMobileCodesEnabled;
            set => SetProperty(ref _hasUserAllTammMobileCodesEnabled, value);
        }

        private bool _isAutoLogin;
        public bool IsAutoLogin
        {
            get => _isAutoLogin;
            set => SetProperty(ref _isAutoLogin, value);
        }

        private bool _isOnlineLogin;
        public bool IsOnlineLogin
        {
            get => _isOnlineLogin;
            set => SetProperty(ref _isOnlineLogin, value);
        }

        private TrnUIObservableCollection<DeviceModelKind?> _preselectedModelKinds;
        public TrnUIObservableCollection<DeviceModelKind?> PreselectedModelKinds
        {
            get => _preselectedModelKinds;
            set => SetProperty(ref _preselectedModelKinds, value);
        }
        private TrnUIValue<DeviceModelKind?> _selectedPreselectedModelKind;
        public TrnUIValue<DeviceModelKind?> SelectedPreselectedModelKind
        {
            get => _selectedPreselectedModelKind;
            set => SetProperty(ref _selectedPreselectedModelKind, value);
        }

        private bool _isEnableDeviceSecurityKeysDownloadForced;
        public bool IsEnableDeviceSecurityKeysDownloadForced
        {
            get => _isEnableDeviceSecurityKeysDownloadForced;
            set => SetProperty(ref _isEnableDeviceSecurityKeysDownloadForced, value);
        }

        private bool _isCommDemo;
        public bool IsCommDemo
        {
            get => _isCommDemo;
            set => SetProperty(ref _isCommDemo, value);
        }

        private bool _isPreBind;
        public bool IsPreBind
        {
            get => _isPreBind;
            set => SetProperty(ref _isPreBind, value);
        }

        private bool _isPreBindFirmware;
        public bool IsPreBindFirmware
        {
            get => _isPreBindFirmware;
            set => SetProperty(ref _isPreBindFirmware, value);
        }

        private bool _isDebugPageEnabled;
        public bool IsDebugPageEnabled
        {
            get => _isDebugPageEnabled;
            set => SetProperty(ref _isDebugPageEnabled, value);
        }

        private bool _isBreakOnError;
        public bool IsBreakOnError
        {
            get => _isBreakOnError;
            set => SetProperty(ref _isBreakOnError, value);
        }

        private bool _isBreakOnTag;
        public bool IsBreakOnTag
        {
            get => _isBreakOnTag;
            set => SetProperty(ref _isBreakOnTag, value);
        }

        private TrnUIObservableCollection<TMDebugTarget> _debugTargets;
        public TrnUIObservableCollection<TMDebugTarget> DebugTargets
        {
            get => _debugTargets;
            set => SetProperty(ref _debugTargets, value);
        }
        private List<object> _selectedDebugTargets;
        public List<object> SelectedDebugTargets
        {
            get => _selectedDebugTargets;
            set
            {
                SetProperty(ref _selectedDebugTargets, value);
                RaisePropertyChanged(nameof(SelectedDebugTargets));
            }
        }

        public DelegateCommand<List<object>> DebugTargetsSelectionChangedCommand { get; }


        #region debug page properties

        public TrnTaskDelegateCommand SetEntryForAccessTimeFontIconCommand { get; private set; }

        private async Task SetEntryForAccessTimeFontIconAsync()
        {
            await Navigation.ShowMessageAsync(nameof(EntryFontIconAccessTime), $"dummy selection for {nameof(EntryFontIconAccessTime)} ");

            EntryFontIconAccessTime = new Faker().Random.Words(4);
        }

        private string _entryFontIconAccessTime;
        public string EntryFontIconAccessTime
        {
            get => _entryFontIconAccessTime;
            set => SetProperty(ref _entryFontIconAccessTime, value);
        }

        public TrnTaskDelegateCommand SetEntryForSearchFontIconCommand { get; private set; }

        private async Task SetEntryForSearchFontIconAsync()
        {
            await Navigation.ShowMessageAsync(nameof(EntryFontIconSearch), $"dummy selection for {nameof(EntryFontIconSearch)} ");

            EntryFontIconSearch = new Faker().Random.Words(6);
        }

        private string _entryFontIconSearch;
        public string EntryFontIconSearch
        {
            get => _entryFontIconSearch;
            set => SetProperty(ref _entryFontIconSearch, value);
        }

        public TrnTaskDelegateCommand SetEntryForWifiFontIconCommand { get; private set; }

        private async Task SetEntryForWifiFontIconAsync()
        {
            await Navigation.ShowMessageAsync(nameof(EntryFontIconWifi), $"dummy selection for {nameof(EntryFontIconWifi)} ");

            EntryFontIconWifi = new Faker().Random.Words(8);
        }

        private string _entryFontIconWifi;
        public string EntryFontIconWifi
        {
            get => _entryFontIconWifi;
            set => SetProperty(ref _entryFontIconWifi, value);
        }

        private int? _txtInt;
        public int? TxtInt
        {
            get => _txtInt;
            set => SetProperty(ref _txtInt, value);
        }

        private uint? _txtUInt;
        public uint? TxtUInt
        {
            get => _txtUInt;
            set => SetProperty(ref _txtUInt, value);
        }

        private double? _txtDouble;
        public double? TxtDouble
        {
            get => _txtDouble;
            set => SetProperty(ref _txtDouble, value);
        }

        private float? _txtFloat;
        public float? TxtFloat
        {
            get => _txtFloat;
            set => SetProperty(ref _txtFloat, value);
        }

        private decimal? _txtDecimal;
        public decimal? TxtDecimal
        {
            get => _txtDecimal;
            set => SetProperty(ref _txtDecimal, value);
        }

        public DateTime DummyDateTimeNow { get; } = DateTime.Now;

        private DateTime? _dummyDate;
        public DateTime? DummyDate
        {
            get => _dummyDate;
            set => SetProperty(ref _dummyDate, value);
        }

        private TimeSpan? _dummyTime;
        public TimeSpan? DummyTime
        {
            get => _dummyTime;
            set => SetProperty(ref _dummyTime, value);
        }

        public TrnUIObservableCollection<string> DummyCollection { get; } = new TrnUIObservableCollection<string>();
        private TrnUIValue<string> _selectedValueDummy;
        public TrnUIValue<string> SelectedValueDummy
        {
            get => _selectedValueDummy;
            set => SetProperty(ref _selectedValueDummy, value);
        }

        public TrnTaskDelegateCommand CopyAppPathToClipboardCommand { get; private set; }
        public TrnTaskDelegateCommand CancelAdCommand { get; private set; }
        public TrnTaskDelegateCommand OkAdCommand { get; private set; }
        public TrnTaskDelegateCommand ShowActivityWarningPopupCommand { get; private set; }
        public TrnTaskDelegateCommand SelectCommunicationPortDialogCommand { get; private set; }
        public TrnTaskDelegateCommand ShowSimulationDialogCommand { get; private set; }
        public TrnTaskDelegateCommand ShowExceptionOkDialogCommand { get; private set; }
        public TrnTaskDelegateCommand ShowYesNoCancelDialogCommand { get; private set; }
        public TrnTaskDelegateCommand ShowQuestionAsyncDialogCommand { get; private set; }
        public TrnTaskDelegateCommand ToogleIsEnabledTrackTouchCommand { get; private set; }
        public TrnTaskDelegateCommand ExportDeviceDataToCsvCommand { get; private set; }

        public TrnTaskDelegateCommand HeightProgressDialogCommand { get; private set; }

        string _txtDate;
        public string TxtDate
        {
            get => _txtDate;
            set => SetProperty(ref _txtDate, value);
        }

        private bool _isCommunicationTypesEditable = false;
        public bool IsCommunicationTypesEditable
        {
            get => _isCommunicationTypesEditable;
            set
            {
                SetProperty(ref _isCommunicationTypesEditable, value);
                RaisePropertyChanged(nameof(IsCommunicationTypesEditable));
            }
        }

        public TrnTaskDelegateCommand DoDbTestsCommand { get; private set; }
        #endregion

        public override void Destroy()
        {
            base.Destroy();

            _isDestroyed = true;
            TouchCountChanged -= OnTouchCountChanged;
        }
    }

    public class DebugSMPRRequest : ISMPRRequest
    {
        public string SMPRCommandCode => throw new NotImplementedException();

        public Func<ITrnBundle> BuildSMPRBundle => throw new NotImplementedException();

        public string SMPRToken { get; set; }
        public double AvailablePowerT1 { get; set; }
        public double AvailablePowerT2 { get; set; }
        public double AvailablePowerT3 { get; set; }
        public double AvailablePowerT4 { get; set; }
        public double AvailablePowerT5 { get; set; }
        public double AvailablePowerT6 { get; set; }
        public uint? BillingPeriodicity { get; set; }
        public DateTime? BillingStartDate { get; set; }
        public string CalendarCode { get; set; }
        public double ContractualPowerT1 { get; set; }
        public double ContractualPowerT2 { get; set; }
        public double ContractualPowerT3 { get; set; }
        public double ContractualPowerT4 { get; set; }
        public double ContractualPowerT5 { get; set; }
        public double ContractualPowerT6 { get; set; }
        public string DeviceDisplayCode { get; set; }
        public string DeviceDisplayCustomerCode { get; set; }
        public string DeviceDisplayCustomMessage1 { get; set; }
        public string DeviceDisplayCustomMessage2 { get; set; }
        public string DeviceDisplayCustomMessage3 { get; set; }
        public string DeviceDisplayCustomMessage4 { get; set; }
        public string DeviceDisplayCustomMessage5 { get; set; }
        public DateTime? DeviceDisplaySupplyContractStartDate { get; set; }
        public string DeviceDisplayTraderDescription { get; set; }
        public string DeviceDisplayTraderPhoneNumber { get; set; }
        public string DeviceSelectedLanguage { get; set; }
        public TMDisconnectableSupply DisconnectableSupply { get; set; }
        public string K1 { get; set; }
        public string K2 { get; set; }
        public uint? Kapi { get; set; }
        public uint? Kasi { get; set; }
        public uint? LastBillingReadingsActiveEnergyT1 { get; set; }
        public uint? LastBillingReadingsActiveEnergyT2 { get; set; }
        public uint? LastBillingReadingsActiveEnergyT3 { get; set; }
        public uint? LastBillingReadingsActiveEnergyT4 { get; set; }
        public uint? LastBillingReadingsActiveEnergyT5 { get; set; }
        public uint? LastBillingReadingsActiveEnergyT6 { get; set; }
        public DateTime? LastBillingReadingsTimestamp { get; set; }
        public uint? LoadProfileSamplingFrequency { get; set; }
        public string MeterCode { get; set; }
        public string MeterSerialNumber { get; set; }
        public string PegiCode { get; set; }
        public string Pod { get; set; }
        public int PowerReductionFactor { get; set; }
        public uint? RemovalReadingsActiveEnergyT1 { get; set; }
        public uint? RemovalReadingsActiveEnergyT2 { get; set; }
        public uint? RemovalReadingsActiveEnergyT3 { get; set; }
        public uint? RemovalReadingsActiveEnergyT4 { get; set; }
        public uint? RemovalReadingsActiveEnergyT5 { get; set; }
        public uint? RemovalReadingsActiveEnergyT6 { get; set; }
        public DateTime? RemovalReadingsTimestamp { get; set; }
        public DateTime? SupplyEndDate { get; set; }
        public DateTime? SupplyStartDate { get; set; }
        public MdmSupplyStatus? SupplyStatus { get; set; }
        public DeviceElectricSupplyKind? SupplyType { get; set; }
        public string TariffCode { get; set; }
        public IReadOnlyDictionary<MdmTariffDay, DayTariffConfigurationV1> TariffConfigurations { get; set; }
        public uint? Tsen { get; set; }

        public MdmNetworkConnectionKind? NetworkConnectionKind { get; set; }

        public string AlternativeSupplyPointCode { get; set; }

        public string MeterProgrammerId { get; set; }
    }
}
#endif