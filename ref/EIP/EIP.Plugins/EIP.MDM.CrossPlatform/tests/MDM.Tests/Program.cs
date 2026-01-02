using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            new CommunicationsTraceLoggedV1ServiceTest().CommunicationsTraceLoggedTest_EnqueueExceedMaxBufferSize("jms/foreign/PublishDCStandardOutputQueue", "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishDailyClosureList xmlns:ns2=\"http://twobeat.enel.com/publishdailyclosure/types/1.0\" ns2:responseListIdentifier=\"c0b85f28561bdac4\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-02-10T04:08:38.000+01:00\" >\t<ns2:publishDailyClosure ns2:meterSerialNumber=\"08T9M5C2416606112\" ns2:supplyPointId=\"IT005E00131959\" ns2:itemId=\"1\" ns2:replyId=\"8316\" ns2:result=\"OK\" ns2:readDate=\"2020-02-10T00:33:31.000+01:00\" ns2:energyType=\"D1\" ns2:dataValidation=\"A\" ns2:timestamp=\"2020-02-10T04:08:38.000+01:00\"><ns2:samples ns2:sampleDate=\"2020-02-09T00:00:00.000+01:00\" ns2:sampleValues=\"987260$1223567$0$0$0$0$2210827\" ns2:idpmd=\"113\" ns2:idpmdDate=\"2020-02-09T21:17:13.000+01:00\" ns2:adpmd=\"428$844$0$0$0$0\"/></ns2:publishDailyClosure></ns2:publishDailyClosureList>");
            //new CommunicationsTraceLoggedV1ServiceTest().CommunicationsTraceLoggedTest_EnqueueExceedMaxBufferSize
            //(
            //    "jms/foreign/PublishDCStandardOutputQueue", 
            //    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishDailyClosureList xmlns:ns2=\"http://twobeat.enel.com/publishdailyclosure/types/1.0\" ns2:responseListIdentifier=\"c0b85f28561bdac4\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-02-10T04:08:38.000+01:00\" >\t<ns2:publishDailyClosure ns2:meterSerialNumber=\"08T9M5C2416606112\" ns2:supplyPointId=\"IT005E00131959\" ns2:itemId=\"1\" ns2:replyId=\"8316\" ns2:result=\"OK\" ns2:readDate=\"2020-02-10T00:33:31.000+01:00\" ns2:energyType=\"D1\" ns2:dataValidation=\"A\" ns2:timestamp=\"2020-02-10T04:08:38.000+01:00\"><ns2:samples ns2:sampleDate=\"2020-02-09T00:00:00.000+01:00\" ns2:sampleValues=\"987260$1223567$0$0$0$0$2210827\" ns2:idpmd=\"113\" ns2:idpmdDate=\"2020-02-09T21:17:13.000+01:00\" ns2:adpmd=\"428$844$0$0$0$0\"/></ns2:publishDailyClosure></ns2:publishDailyClosureList>"
            //);
            // new UserRepositoryTest().UserRepositoryV1_AuthAccount();
            //await new MetricsTester().LoadProfileMetricsAsync();
            //new AtlanticaV1ServiceTest().ParsePublishEvent("LoadProfilePublish", JMSStandardHesIntegrationConstants.PublishLoadProfileQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LoadProfilePublish	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/measures/loadprofiles/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/measures/loadprofiles/1.0 LoadProfilePublish-1.0.xsd\">  <tm:Outcome>Success</tm:Outcome>  <tm:LoadProfiles>    <tm:LoadProfile      tm:SamplingFrequency=\"15\"      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Date>2023-01-01</tm:Date>      <tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity>      <tm:Samples>110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0</tm:Samples>    </tm:LoadProfile>    <tm:LoadProfile      tm:SamplingFrequency=\"15\"      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Date>2023-01-01</tm:Date>      <tm:PhysicalQuantity>ImportedReactiveInductiveEnergy</tm:PhysicalQuantity>      <tm:Samples>110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0</tm:Samples>    </tm:LoadProfile>    </tm:LoadProfiles></tm:LoadProfilePublish>");

            //new MSEDBTest().TestMSESIMCreateLoadSearch();
            //new MMCDBTest().TestMMCCreateLoadSearchUpdateDelete();
            //new VirtualServices.ProcessingMarkerTester().RandomNumbersMustBeUnique();
            //await new DAL.Repositories.QueuesFileStorageV1RepositoryTest().TestRejectOnGenericErrorAsync();
            //new DAL.Repositories.QueuesFileStorageV1RepositoryTest().TestRejectOnConsumeError();
            //new DAL.Repositories.QueuesFileStorageV1RepositoryTest().TestRemoveOnSuccess();
            //new DAL.Repositories.QueuesFileStorageV1RepositoryTest().TestFilterFileTypes();

            await Task.Delay(0);
        }
    }
}
