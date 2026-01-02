using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public static class JMSEnelTwoBeatContants
    {
        //Load Profile
        public const string EnterLpRequestQueueName = "jms/foreign/EnterLpoInputQueue";
        public const string EnterLpResponseQueueName = "jms/foreign/EnterLpoOutputQueue";
        public const string PublishLpEventQueueName = "jms/foreign/AcquireLPExecutionDataEventQueue";

        //Enter Meter
        public const string EnterMeterRequestQueueName = "jms/foreign/EnterGisDataInputQueue";
        public const string EnterMeterResponseQueueName = "jms/foreign/EnterGisDataOutputQueue";
        public const string PublishCommissioningEventQueueName = "jms/foreign/AcquireCommissioningExecutionDataEventQueue";

        //Enter CMO
        public const string EnterCmoRequestQueueName = "jms/foreign/EnterCmoInputQueue";
        public const string EnterCmoResponseQueueName = "jms/foreign/EnterCmoOutputQueue";
        public const string PublishCmoQueueName = "jms/foreign/AcquireCmoDataEventQueue";

        //Enter RRO
        public const string EnterRegisterReadingOrderRequestQueueName = "jms/foreign/EnterRROInputQueue";
        public const string EnterRegisterReadingOrderResponseQueueName = "jms/foreign/EnterRROOutputQueue";
        public const string PublishRegisterReadingOrderEventQueueName = "jms/foreign/AcquireRemoteReadingOrderDataEventQueue";

        //Daily Closures
        public const string PublishDCEventQueueName = "jms/foreign/PublishDCStandardOutputQueue";

        //Enter LVN
        public const string EnterLvnRequestQueueName = "jms/foreign/EnterLvnInputQueue";
        public const string EnterLvnResponseQueueName = "jms/foreign/EnterLvnOutputQueue";

        //Enter Viro
        public const string EnterViroRequestQueueName = "jms/foreign/EnterVoltageInterruptionInputQueue";
        public const string EnterViroResponseQueueName = "jms/foreign/EnterVoltageInterruptionOutputQueue";
        public const string PublishViroQueueName = "jms/foreign/PublishSpotViroDataExternalQueue";

        //Enter Vvro
        public const string EnterVvroRequestQueueName = "jms/foreign/EnterVoltageVariationReadingOrderInputQueue";
        public const string EnterVvroResponseQueueName = "jms/foreign/EnterVoltageVariationReadingOrderOutputQueue";
        public const string PublishVvroQueueName = "jms/foreign/PublishVvroDataExternalQueue";

        // WS WriteMeterRegisters
        public const string EndDeviceConfigurationWSQueueName = "WriteMeterRegisters";

        private static readonly Lazy<List<JMSEnelTwoBeatQueueInfo>> _queueInfos = new(BuildQueueInfos);

        public static List<JMSEnelTwoBeatQueueInfo> QueueInfos => _queueInfos.Value;

        private static List<JMSEnelTwoBeatQueueInfo> BuildQueueInfos()
        {
            List<JMSEnelTwoBeatQueueInfo> queueInfos = new List<JMSEnelTwoBeatQueueInfo>();

            //Load Profile
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterLpRequestQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.EnterLPRequest_1_0 }));
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterLpResponseQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.EnterLPResponse_1_0 }));
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(PublishLpEventQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.PublishLP_1_0, EnelTwoBeatQueueKind.PublishLP_1_1 }));

            //Enter Meter
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterMeterRequestQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.EnterMeterRequest_1_0, EnelTwoBeatQueueKind.EnterMeterRequest_1_3, EnelTwoBeatQueueKind.EnterMeterRequest_1_4 }));
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterMeterResponseQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.EnterMeterResponse_1_0, EnelTwoBeatQueueKind.EnterMeterResponse_1_3, EnelTwoBeatQueueKind.EnterMeterResponse_1_4 }));
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(PublishCommissioningEventQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.PublishCommissioning_1_0, EnelTwoBeatQueueKind.PublishCommissioning_1_1 }));

            //Enter CMO
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterCmoRequestQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequest2009_01_01, EnelTwoBeatQueueKind.EnterCmoRequest1_1 }));
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterCmoResponseQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequestReply2018_03_06, EnelTwoBeatQueueKind.EnterCmoResponse1_1 }));
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(PublishCmoQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.PublishCmo_1_0, EnelTwoBeatQueueKind.PublishCmo_1_1 }));

            // Enter RRO
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterRegisterReadingOrderRequestQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.EnterRRORequest_1_0 }));
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterRegisterReadingOrderResponseQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.EnterRROResponse_1_0 }));
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(PublishRegisterReadingOrderEventQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.PublishRRO_1_0 }));

            //Publish Meter Status Word Change
            //_queueInfos.Add(new JMSEnelTwoBeatQueueInfo(PublishMeterChangeStatusWordEventQueueName, new List<EnelTwoBeatQueueKind>() { "PublishMeterChangeStatusWordEvent.xsd" }));

            //Daily Closure
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(PublishDCEventQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.PublishDC_1_0 }));

            //Enter VLN
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterLvnRequestQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.EnterLVNRequest_1_1, EnelTwoBeatQueueKind.EnterLVNRequest_1_2 }));
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterLvnResponseQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.EnterLVNResponse_1_1, EnelTwoBeatQueueKind.EnterLVNResponse_1_2 }));

            //Enter Viro
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterViroRequestQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.EnterViroRequest_1_0 }));
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterViroResponseQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.EnterViroResponse_1_0 }));
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(PublishViroQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.PublishViro_1_0, EnelTwoBeatQueueKind.PublishViro_1_1 }));

            //Enter Vvro
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterVvroRequestQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.EnterVvroRequest_1_1, EnelTwoBeatQueueKind.EnterVvroRequest_1_0, EnelTwoBeatQueueKind.EnterVvroRequest_1_2 }));
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EnterVvroResponseQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.EnterVvroResponse_1_1, EnelTwoBeatQueueKind.EnterVvroResponse_1_0, EnelTwoBeatQueueKind.EnterVvroResponse_1_2 }));
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(PublishVvroQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.PublishVvro_1_0, EnelTwoBeatQueueKind.PublishVvro_1_1 }));

            //EndDeviceConfigurationWSQueueName
            queueInfos.Add(new JMSEnelTwoBeatQueueInfo(EndDeviceConfigurationWSQueueName, new List<EnelTwoBeatQueueKind>() { EnelTwoBeatQueueKind.WriteMeterRegisters_1_0 }));

            return queueInfos;
        }

        public static List<JMSEnelTwoBeatQueueInfo> GetDefaultSenderQueueInfo()
        {
            var queueItems = new List<JMSEnelTwoBeatQueueInfo>();

            foreach (JMSEnelTwoBeatQueueInfo queueItem in QueueInfos)
            {
                if (queueItem.QueueName.ToLower().Contains("inputqueue"))
                    queueItems.Add(queueItem);
            }

            return queueItems;
        }
    }
}
