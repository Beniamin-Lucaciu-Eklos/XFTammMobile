//using System;
//using System.Collections.Generic;
//using System.Globalization;
//using System.Threading.Tasks;
//using TammMobile.Core;
//using TammMobile.Core.App;
//using TammMobile.Core.BL.Export;
//using TammMobile.Core.Data;
//using TammMobile.Core.Devices;
//using Xunit;

//namespace TammMobile.Tests.Core.Devices
//{
//    public class ReadingsExportTester : TMTest
//    {
//        [Fact]
//        public async Task ExportEventsToCsvAsync()
//        {
//            //var platformService = new FakePlatformService();
//            //await platformService.InitializeAsync(Android.OS.Environment.ExternalStorageDirectory.AbsolutePath);
//            //platformService.SetIncomingData(new AppToAppIncomingData(WorkForceActivityOrigin.App));
//            //var application = new TMApplication(platformService, false);

//var contextFactory = TammMobileApplication.Services.GetRequiredService<ITMContextFactory>();
//var context = contextFactory.Create();

//            DeviceDataEventsCsvExporter exporter = new DeviceDataEventsCsvExporter(context);

//            CultureInfo cultureInfo = CultureInfo.InvariantCulture;

//            DateTime dtNow = DateTime.Now;
//            DateTime dateTimeEvent1 = DateTime.Now.AddMinutes(-100);
//            DateTime dateTimeEvent2 = DateTime.Now.AddMinutes(-100);

//            List<DeviceEventSearchResultDescriptor> data = new List<DeviceEventSearchResultDescriptor>
//            {
//               new DeviceEventSearchResultDescriptor
//               {
//                   SerialNumber="96100246",
//                   ModelKind= DeviceModelKind.ActarisSL7000,
//                   EventKind= DeviceEventKind.Standard,
//                   OperatorId = context.User.OperatorId,
//                   SearchTimestamp = dtNow,
//                   Timestamp= dateTimeEvent1,
//                   UnitOfMeasure = UnitMeasure.Undefined,
//                   Event = new DeviceEvent(){
//                       Timestamp= dateTimeEvent1,
//                       Code = "CODE1",
//                       ID = "ID1",
//                       Kind= DeviceEventKind.Standard,
//                       MdmEvent = MdmDeviceEvent.AtmosphericPressureSensorError,
//                       RaiseKind = DeviceEventRaiseKind.Instant,
//                       RawDescription = "DES1",
//                   }
//               },
//               new DeviceEventSearchResultDescriptor
//                {
//                    SerialNumber="96100246",
//                    ModelKind= DeviceModelKind.ActarisSL7000,
//                    EventKind= DeviceEventKind.Standard,
//                    OperatorId = context.User.OperatorId,
//                    SearchTimestamp = dtNow,
//                    Timestamp= dateTimeEvent2,
//                    UnitOfMeasure = UnitMeasure.Undefined,
//                    Event = new DeviceEvent(){
//                        Timestamp= dateTimeEvent2,
//                        Code = "CODE2",
//                        ID = "ID2",
//                        Kind= DeviceEventKind.Metrologic,
//                        MdmEvent = MdmDeviceEvent.BaseTemperatureUpdated,
//                        RaiseKind = DeviceEventRaiseKind.End,
//                        RawDescription = "DES2",
//                    }
//            }
//            };

//            await exporter.ExportAsync(data);
//        }
//    }
//}
