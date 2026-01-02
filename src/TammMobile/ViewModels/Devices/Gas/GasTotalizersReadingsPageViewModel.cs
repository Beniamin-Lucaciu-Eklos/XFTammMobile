using System;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Gas;

public class GasTotalizersReadingsPageViewModel : DeviceActivityBaseViewModel
{
    public GasTotalizersReadingsPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
        : base(navigationService, uowFactory, DeviceActivityCode.TotalizersReadings)
    {
        ShowDownloadDataCommand = new TrnTaskDelegateCommand(ExecuteShowDownloadData);

        ShowReadingsDetailsCommand = new TrnTaskDelegateCommand(ShowReadingsDetailsAsync);
    }

    protected override void OnInitialize(ITrnNavigationParameters parameters)
    {
        try
        {
            Title = "TotalizersReadingsPageTitle".GetClientResource();

            LoadDemographicsData();

            base.OnInitialize(parameters);
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    private void LoadDemographicsData()
    {
    }

    public Task OnBindAsync() => BindAsync();

    protected override async Task BindAsync()
    {
        await base.BindAsync();

        IsTotalizersReadingsToBeRead = true;
        IsTotalizersReadingsEnabled = false;

        Validate();
    }

    public async Task ShowReadingsDetailsAsync()
    {
        try
        {
            var parameters = new TrnViewParameters();
            parameters.Add(nameof(StandAloneMainPageViewModel.IsArchiveTabSelected), true);
            await Navigation.GoBackAsync(parameters);
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            await Navigation.ShowErrorAsync(ex);
        }
    }

    public override void OnSetupActivityForWriting()
    {
        base.OnSetupActivityForWriting();

        IDeviceValues values = Activity.ValuesForWriting;
        ITMDevice device = Stage.Device;

        values.IsTotalizersReadingsToBeDownloaded.SetValue(IsTotalizersReadingsToBeRead);
        values.Historical.LastDailyTotalizersSearchResult.Clear();
    }

    protected async override Task OnDeviceContentChangedAsync()
    {
        try
        {
            await StartInvokeOnMainThreadAsync(BindAsync);
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            await Navigation.ShowErrorAsync(ex);
        }
    }

    private async Task ExecuteShowDownloadData()
    {
        try
        {
            var parameters = new TrnViewParameters();
            parameters.Add(nameof(StandAloneMainPageViewModel.IsArchiveTabSelected), true);
            await Navigation.GoBackAsync(parameters);
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            await Navigation.ShowErrorAsync(ex);
        }
    }

    private void AssignIsProceedEnabled()
    {
        IsProceedEnabled = IsTotalizersReadingsToBeRead;
    }

    private bool _isTotalizersReadingsToBeRead;
    public bool IsTotalizersReadingsToBeRead
    {
        get => _isTotalizersReadingsToBeRead;
        set
        {
            SetProperty(ref _isTotalizersReadingsToBeRead, value);
            AssignIsProceedEnabled();
        }
    }

    private bool _isTotalizersReadingsEnabled;
    public bool IsTotalizersReadingsEnabled
    {
        get => _isTotalizersReadingsEnabled;
        set
        {
            SetProperty(ref _isTotalizersReadingsEnabled, value);
            AssignIsProceedEnabled();
        }
    }

    public TrnTaskDelegateCommand ShowDownloadDataCommand { get; set; }

    public TrnTaskDelegateCommand ShowReadingsDetailsCommand { get; }
}
