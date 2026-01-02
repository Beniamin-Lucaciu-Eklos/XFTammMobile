using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.Tamm.Abstractions;
using Terranova.WebApi.Data;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;
namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebAlarmSettingsV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void DeviceAlarmElectricSettings_UpadateLoad()
        {
            using (var uow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SINFOKEY key = new SINFOKEY { IDN = SampleORM.SampleIDN };

                    var test = new Abstractions.V1.AlarmSettings.DeviceAlarmElectricSettingsV1();

                    test.Clock = new Abstractions.V1.AlarmSettings.ClockAlarmElectricSettingsV1()
                    {
                        Misalignment = new Abstractions.V1.AlarmSettings.ClockMisalignmentAlarmSettingsV1() { IsEnabled = true, SecThreshold = 10, Severity = Abstractions.V1.AlarmSettings.MdmAlarmSeverity.Medium }
                    };

                    test.Communications = new Abstractions.V1.AlarmSettings.CommunicationsAlarmElectricSettingsV1();
                    test.Communications.DaysOfToleranceAfterInstallation = 10;
                    test.Communications.DeviceCommunicationsStability = new Abstractions.V1.AlarmSettings.DeviceCommunicationsStabilityAlarmSettingsV1()
                    {
                        DaysThreshold = 1,
                        IsEnabled = true,
                        Severity = Abstractions.V1.AlarmSettings.MdmAlarmSeverity.Low
                    };
                    test.Communications.DeviceNeverCommunicating = new Abstractions.V1.AlarmSettings.DeviceNeverCommunicatingAlarmSettingsV1()
                    {
                        IsEnabled = true,
                        Severity = Abstractions.V1.AlarmSettings.MdmAlarmSeverity.Low
                    };
                    test.Communications.FailedDeviceCommunications = new Abstractions.V1.AlarmSettings.FailedDeviceCommunicationsAlarmSettingsV1()
                    {
                        CounterThreshold = 1,
                        IsEnabled = true,
                        Severity = Abstractions.V1.AlarmSettings.MdmAlarmSeverity.Low
                    };

                    test.Communications.MissingDeviceCommunications = new Abstractions.V1.AlarmSettings.MissingDeviceCommunicationsAlarmSettingsV1()
                    {
                        CounterThreshold = 1,
                        IsEnabled = true,
                        Severity = Abstractions.V1.AlarmSettings.MdmAlarmSeverity.Low
                    };


                    WebAlarmSettingsV1Controller controller = new WebAlarmSettingsV1Controller(uow).SetupForTest();
                    var resultCreate = controller.UpdateDeviceAlarmElectricSettings(key.GetId(uow.Encryptor), test) as TrnWebApiResult;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    var loadedItem = (resultCreate as TrnWebApiResult<DeviceAlarmElectricSettingsV1>).Content.Data;
                    AssertObjectsEqual(loadedItem.Clock.Misalignment, test.Clock.Misalignment);

                    AssertObjectsEqual(loadedItem.Communications.DaysOfToleranceAfterInstallation, test.Communications.DaysOfToleranceAfterInstallation);
                    AssertObjectsEqual(loadedItem.Communications.DeviceCommunicationsStability, test.Communications.DeviceCommunicationsStability);
                    AssertObjectsEqual(loadedItem.Communications.DeviceNeverCommunicating, test.Communications.DeviceNeverCommunicating);
                    AssertObjectsEqual(loadedItem.Communications.FailedDeviceCommunications.CounterThreshold, test.Communications.FailedDeviceCommunications.CounterThreshold);

                    controller = new WebAlarmSettingsV1Controller(uow).SetupForTest();
                    var resultSelect = controller.LoadDeviceAlarmElectricSettings(key.GetId(uow.Encryptor), new WebApi.Query.V1.TrnSearchSettingsV1()) as TrnWebApiResult<TrnDto>;
                    HttpResponseMessage responseSelect = resultSelect.ExecuteAsync(CancellationToken.None).Result;
                    loadedItem = resultSelect.Content.Data.ConvertTo<DeviceAlarmElectricSettingsV1>();
                    AssertObjectsEqual(loadedItem, test);

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact]
        public void DeviceAlarmElectricSettings_InvalidData()
        {
            using (var uow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SINFOKEY key = new SINFOKEY { IDN = SampleORM.SampleIDN };

                    var test = new Abstractions.V1.AlarmSettings.DeviceAlarmElectricSettingsV1();

                    test.Clock = new ClockAlarmElectricSettingsV1();
                    test.Clock.Misalignment = new ClockMisalignmentAlarmSettingsV1() { IsEnabled = false };
                    test.Communications = new CommunicationsAlarmElectricSettingsV1();
                    test.Communications.DeviceCommunicationsStability = new DeviceCommunicationsStabilityAlarmSettingsV1() { IsEnabled = false };
                    test.Communications.DeviceNeverCommunicating = new DeviceNeverCommunicatingAlarmSettingsV1() { IsEnabled = false };
                    test.Communications.FailedDeviceCommunications = new FailedDeviceCommunicationsAlarmSettingsV1() { IsEnabled = false };
                    test.Communications.MissingDeviceCommunications = new MissingDeviceCommunicationsAlarmSettingsV1() { IsEnabled = false };

                    var entities = new List<dynamic> {
                        test.Clock.Misalignment, test.Communications.DeviceCommunicationsStability, test.Communications.DeviceNeverCommunicating,
                        test.Communications.FailedDeviceCommunications, test.Communications.MissingDeviceCommunications

                    };
                    foreach (dynamic item in entities)
                    {
                        item.IsEnabled = true;
                        var controller = new WebAlarmSettingsV1Controller(uow).SetupForTest();
                        var resultCreate = controller.UpdateDeviceAlarmElectricSettings(key.GetId(uow.Encryptor), test) as TrnWebApiResult;
                        var responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                        AssertTrue(responseCreate.StatusCode == HttpStatusCode.BadRequest);
                        item.IsEnabled = false;
                    }

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact]
        public void DeviceEventAlarmElectricSettings_UpdateLoad()
        {
            using (var uow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SINFOKEY key = new SINFOKEY { IDN = SampleORM.SampleIDN };

                    var test = new Abstractions.V1.AlarmSettings.DeviceEventAlarmElectricSettingsV1();

                    test.DaysOfToleranceAfterInstallation = 10;


                    test.Settings = new System.Collections.Generic.List<Abstractions.V1.AlarmSettings.DeviceEventAlarmSettingsV1>();

                    test.Settings.Add(new Abstractions.V1.AlarmSettings.DeviceEventAlarmSettingsV1()
                    {
                        Category = Abstractions.V1.AlarmSettings.MdmAlarmCategory.Power
                                         ,
                        IsEnabled = true,
                        Severity = MdmAlarmSeverity.High,
                        Events = new System.Collections.Generic.List<MdmDeviceEvent>() { MdmDeviceEvent.BatteryToBeChanged }
                    });


                    WebAlarmSettingsV1Controller controller = new WebAlarmSettingsV1Controller(uow).SetupForTest();

                    var resultCreate = controller.UpdateDeviceEventAlarmElectricSettings(
                                key.GetId(uow.Encryptor), test
                                ) as TrnWebApiResult;

                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    var loadedItem = (resultCreate as TrnWebApiResult<DeviceEventAlarmElectricSettingsV1>).Content.Data;
                    AssertObjectsEqual(loadedItem, test);

                    controller = new WebAlarmSettingsV1Controller(uow).SetupForTest();
                    var resultSelect = controller.LoadDeviceEventAlarmElectricSettings(key.GetId(uow.Encryptor), new WebApi.Query.V1.TrnSearchSettingsV1()) as TrnWebApiResult<TrnDto>;
                    HttpResponseMessage responseSelect = resultSelect.ExecuteAsync(CancellationToken.None).Result;
                    loadedItem = resultSelect.Content.Data.ConvertTo<DeviceEventAlarmElectricSettingsV1>();
                    AssertObjectsEqual(loadedItem, test);

                    // Error: Invalid Event 
                    test.Settings[0].Events.Add(MdmDeviceEvent.DBReset);
                    controller = new WebAlarmSettingsV1Controller(uow).SetupForTest();
                    resultCreate = controller.UpdateDeviceEventAlarmElectricSettings(key.GetId(uow.Encryptor), test) as TrnWebApiResult;
                    responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    AssertTrue(responseCreate.StatusCode == HttpStatusCode.BadRequest);


                    //Error: multiple event
                    test.Settings[0].Events.Clear();
                    test.Settings[0].Events.Add(MdmDeviceEvent.BatteryToBeChanged);
                    test.Settings.Add(new Abstractions.V1.AlarmSettings.DeviceEventAlarmSettingsV1()
                    {
                        Category = Abstractions.V1.AlarmSettings.MdmAlarmCategory.Power,
                        IsEnabled = true,
                        Severity = MdmAlarmSeverity.Medium,
                        Events = new System.Collections.Generic.List<MdmDeviceEvent>() { MdmDeviceEvent.BatteryToBeChanged }
                    });
                    controller = new WebAlarmSettingsV1Controller(uow).SetupForTest();
                    resultCreate = controller.UpdateDeviceEventAlarmElectricSettings(key.GetId(uow.Encryptor), test) as TrnWebApiResult;
                    responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    AssertTrue(responseCreate.StatusCode == HttpStatusCode.BadRequest);


                    //Error: Multiple Alarm Category with same Severity
                    test.Settings[1].Severity = test.Settings[0].Severity;
                    controller = new WebAlarmSettingsV1Controller(uow).SetupForTest();
                    resultCreate = controller.UpdateDeviceEventAlarmElectricSettings(key.GetId(uow.Encryptor), test) as TrnWebApiResult;
                    responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    AssertTrue(responseCreate.StatusCode == HttpStatusCode.BadRequest);

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact]
        public void MeasurementAlarmElectricSettings_UpdateLoad()
        {
            using (var uow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SINFOKEY key = new SINFOKEY { IDN = SampleORM.SampleIDN };
                    string KeyCripted = key.GetId(uow.Encryptor);
                    var test = new Abstractions.V1.AlarmSettings.MeasurementAlarmElectricSettingsV1();
                    test.AutoResolutionInCaseOfDeviceRemoval = false;

                    test.Consumption = new ConsumptionAlarmElectricSettingsV1();
                    test.Consumption.AnomalousTrace = new AnomalousConsumptionAlarmElectricSettingsV1() ;
                    test.Consumption.AnomalousTrace.ActiveEnergyExport = new AnomalousSampleAlarmSettingsV1()
                    {
                        CounterThreshold = 40,
                        IsEnabled = true,
                        Severity = MdmAlarmSeverity.Medium,
                        ValidSamplesCounterThresholdForAutoResolution = 20
                    };
                    test.Consumption.AnomalousTrace.ActiveEnergyImport = new AnomalousSampleAlarmSettingsV1()
                    {
                        CounterThreshold = 41,
                        IsEnabled = true,
                        Severity = MdmAlarmSeverity.Medium,
                        ValidSamplesCounterThresholdForAutoResolution = 21
                    };
                    test.Consumption.InvalidTotalizer = new InvalidConsumptionAlarmElectricSettingsV1();
                    test.Consumption.InvalidTotalizer.ActiveEnergyExport = new InvalidSampleAlarmSettingsV1()
                    {
                        CounterThreshold = 42,
                        IsEnabled = true,
                        Severity = MdmAlarmSeverity.Medium,
                        ValidSamplesCounterThresholdForAutoResolution = 9
                    };
                    test.Consumption.InvalidTotalizer.ActiveEnergyImport = new InvalidSampleAlarmSettingsV1()
                    {
                        CounterThreshold = 43,
                        IsEnabled = true,
                        Severity = MdmAlarmSeverity.Medium,
                        ValidSamplesCounterThresholdForAutoResolution = 10
                    };

                    test.Consumption.InvalidTrace = new InvalidConsumptionAlarmElectricSettingsV1();
                    test.Consumption.InvalidTrace.ActiveEnergyExport = new InvalidSampleAlarmSettingsV1()
                    {
                        CounterThreshold = 44,
                        IsEnabled = true,
                        Severity = MdmAlarmSeverity.Medium,
                        ValidSamplesCounterThresholdForAutoResolution = 24
                    };
                    test.Consumption.InvalidTrace.ActiveEnergyImport = new InvalidSampleAlarmSettingsV1()
                    {
                        CounterThreshold = 40,
                        IsEnabled = true,
                        Severity = MdmAlarmSeverity.Medium,
                        ValidSamplesCounterThresholdForAutoResolution = 20
                    };
                    test.Consumption.DaysWithoutConsumption = new DaysWithoutConsumptionAlarmElectricSettingsV1();
                    test.Consumption.DaysWithoutConsumption.GmeDevice = new DaysWithoutConsumptionAlarmSettingsV1() { DaysThreshold = 2, IsEnabled = true, Severity = MdmAlarmSeverity.High };
                    test.Consumption.DaysWithoutConsumption.MonoPhaseDevice = new DaysWithoutConsumptionAlarmSettingsV1() { DaysThreshold = 3, IsEnabled = true, Severity = MdmAlarmSeverity.High };
                    test.Consumption.DaysWithoutConsumption.SemiDirectDevice = new DaysWithoutConsumptionAlarmSettingsV1() { DaysThreshold = 4, IsEnabled = true, Severity = MdmAlarmSeverity.High };
                    test.Consumption.DaysWithoutConsumption.ThreePhaseDevice = new DaysWithoutConsumptionAlarmSettingsV1() { DaysThreshold = 5, IsEnabled = true, Severity = MdmAlarmSeverity.High };

                    WebAlarmSettingsV1Controller controller = new WebAlarmSettingsV1Controller(uow).SetupForTest();

                    var resultCreate = controller.UpdateMeasurementAlarmElectricSettings(
                                key.GetId(uow.Encryptor), test
                                ) as TrnWebApiResult;

                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    var loadedItem = (resultCreate as TrnWebApiResult<MeasurementAlarmElectricSettingsV1>).Content.Data;
                    AssertObjectsEqual(loadedItem, test);

                    controller = new WebAlarmSettingsV1Controller(uow).SetupForTest();
                    var resultSelect = controller.LoadMeasurementAlarmElectricSettings(key.GetId(uow.Encryptor), new WebApi.Query.V1.TrnSearchSettingsV1()) as TrnWebApiResult<TrnDto>;
                    HttpResponseMessage responseSelect = resultSelect.ExecuteAsync(CancellationToken.None).Result;
                    loadedItem = resultSelect.Content.Data.ConvertTo<MeasurementAlarmElectricSettingsV1>();
                    AssertObjectsEqual(loadedItem, test);
                   
                    test.Consumption.InvalidTotalizer.ActiveEnergyExport.ValidSamplesCounterThresholdForAutoResolution = 11;
                    var responseTestCall = CallWebapi(uow, KeyCripted, test);
                    AssertTrue(responseTestCall == HttpStatusCode.BadRequest);

                    test.Consumption.InvalidTotalizer.ActiveEnergyExport.ValidSamplesCounterThresholdForAutoResolution = 0;
                    responseTestCall = CallWebapi(uow, KeyCripted, test);
                    AssertTrue(responseTestCall == HttpStatusCode.BadRequest);
                    
                    test.Consumption.InvalidTotalizer.ActiveEnergyExport.ValidSamplesCounterThresholdForAutoResolution = 10;
                    responseTestCall = CallWebapi(uow, KeyCripted, test);
                    AssertTrue(responseTestCall == HttpStatusCode.OK);

                    test.Consumption.InvalidTrace.ActiveEnergyExport.ValidSamplesCounterThresholdForAutoResolution = 97;
                    responseTestCall = CallWebapi(uow, KeyCripted, test);
                    AssertTrue(responseTestCall == HttpStatusCode.BadRequest);

                    test.Consumption.InvalidTrace.ActiveEnergyExport.ValidSamplesCounterThresholdForAutoResolution = 0;
                    responseTestCall = CallWebapi(uow, KeyCripted, test);
                    AssertTrue(responseTestCall == HttpStatusCode.BadRequest);

                    test.Consumption.InvalidTrace.ActiveEnergyExport.ValidSamplesCounterThresholdForAutoResolution = 96;
                    responseTestCall = CallWebapi(uow, KeyCripted, test);
                    AssertTrue(responseTestCall == HttpStatusCode.OK);

                    test.Consumption.AnomalousTrace.ActiveEnergyExport.ValidSamplesCounterThresholdForAutoResolution = 0;
                    responseTestCall = CallWebapi(uow, KeyCripted, test);
                    AssertTrue(responseTestCall == HttpStatusCode.BadRequest);

                    test.Consumption.AnomalousTrace.ActiveEnergyExport.ValidSamplesCounterThresholdForAutoResolution = 1;
                    test.Consumption.AnomalousTrace.ActiveEnergyExport.CounterThreshold = 0;
                    responseTestCall = CallWebapi(uow, KeyCripted, test);
                    AssertTrue(responseTestCall == HttpStatusCode.BadRequest);

                    
                    test.Consumption.AnomalousTrace.ActiveEnergyExport.CounterThreshold = 1;
                    responseTestCall = CallWebapi(uow, KeyCripted, test);
                    AssertTrue(responseTestCall == HttpStatusCode.OK);

                    test.Consumption.DaysWithoutConsumption.GmeDevice.DaysThreshold= 0;
                    responseTestCall = CallWebapi(uow, KeyCripted, test);
                    AssertTrue(responseTestCall == HttpStatusCode.BadRequest);

                    test.Consumption.DaysWithoutConsumption.GmeDevice.DaysThreshold = 3;
                    responseTestCall = CallWebapi(uow, KeyCripted, test);
                    AssertTrue(responseTestCall == HttpStatusCode.OK);

                    inTransaction.Cancel = true;
                });
            }
        }

        private HttpStatusCode CallWebapi(AlarmSettingsV1UnitOfWork uow, string key, MeasurementAlarmElectricSettingsV1 data) {
            
           var controller = new WebAlarmSettingsV1Controller(uow).SetupForTest();
            var resultCreate = controller.UpdateMeasurementAlarmElectricSettings(key, data) as TrnWebApiResult;
            var responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
            return responseCreate.StatusCode;
        }
    }
}
