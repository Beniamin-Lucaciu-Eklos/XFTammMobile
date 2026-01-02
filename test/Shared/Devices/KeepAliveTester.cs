using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.App;
using TammMobile.Core.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.ViewModels;
using Xunit;

namespace TammMobile.Tests.Core.Devices
{
    public class KeepAliveTester : Tester
    {
        [Fact]
        public async Task RefreshSessionAsync_ShouldNavigateToLoginPage()
        {
            //await _mainPageViewModel.RefreshSessionAsync();

            //var lastPageInStack = NavigationUtilities.GetCurrentPageName();
            //Assert.True(lastPageInStack == nameof(LoginPage));
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task PingAsync(CancellationToken cancellationToken)
        {
            var uowFactory = TMApplication.Current.Services.GetRequiredService<ITMUnitOfWorkFactory<ITMUnitOfWork>>();
            using var uow = uowFactory.Create().Value;

            string eipMode;

            eipMode = uow.Context.Application.Options.EipMode;

            await uow.DbService.LoadAndConsolidateAppSettingsAsync(cancellationToken);

            IDeviceIdentity deviceIdentity = new TMDevice(nameof(KeepAliveTester), new DeviceModel(), uow.Logger);
            deviceIdentity.Acquire((IDeviceIdentity)uow.Context.Stage.Device);

            var currentIdentificationInfo = new DeviceIdentificationInfo(IdentifyReason.Detect, deviceIdentity);



            //var connectorResult = await Navigation.ShowDeviceConnectorDialogAsync(currentIdentificationInfo);

            ////TMBL Device Identify Select Model Outcome
            //if (connectorResult.Outcome is not null)
            //{
            //    if (connectorResult.Outcome.DeviceModel.Kind.GetTrnCategory() == DeviceModelCategory.GME.ToString())
            //        DeviceMain = _diagnosticGMEMeter;

            //    UnitOfWork.Logger.WriteTrace($"Start new stand alone session with model {connectorResult.Outcome.DeviceModel.Kind}", TMLogTag.DeviceActivity);

            //    var outcome = await DeviceTasksHelper.IdentifyAndReadDeviceAsync
            //    (
            //        connectorResult.Outcome,
            //        SequenceModelParam.SEQUENCE_DEFAULT,
            //        GetDeviceMainViewModelByStage(),
            //        UnitOfWork,
            //        Navigation,
            //        CancellationToken.None
            //        );

            //    if (outcome.IsSuccess)
            //    {
            //        await BindAsync();

            //        Validate();

            //        RaiseViewShouldRefresh();
            //    }

            //    BindTabItemSelections();
            //}
        }

    }
}
