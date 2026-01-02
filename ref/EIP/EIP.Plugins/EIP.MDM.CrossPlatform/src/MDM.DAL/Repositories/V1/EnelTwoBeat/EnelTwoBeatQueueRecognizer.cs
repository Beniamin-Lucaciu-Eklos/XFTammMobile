using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public class EnelTwoBeatQueueRecognizer
    {
        private static readonly IReadOnlyList<EnelTwoBeatQueueInfo> _receivingQueuesInfo = new List<EnelTwoBeatQueueInfo>
        {
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.Unknown, string.Empty, string.Empty),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterLPResponse_1_0, "EnterLPResponse.xsd", "http://twobeat.enel.com/enterloadprofile/types/1.0"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.PublishLP_1_0, "PublishLP.xsd", "http://twobeat.enel.com/publishloadprofile/types/1.0"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.PublishLP_1_1, "PublishLP1.1.xsd", "http://twobeat.enel.com/publishloadprofile/types/1.1"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.PublishDC_1_0, "PublishDailyClosure.xsd", "http://twobeat.enel.com/publishdailyclosure/types/1.0"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterMeterResponse_1_0, "EnterMeterResponse.xsd", "http://twobeat.enel.com/entermeter/types/1.0"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterMeterResponse_1_3, "EnterMeterResponse1.3.xsd", "http://twobeat.enel.com/entermeter/types/1.3"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterMeterResponse_1_4, "EnterMeterResponse1.4.xsd", "http://twobeat.enel.com/entermeter/types/1.4"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.PublishCommissioning_1_0, "PublishCommissioning.xsd", "http://twobeat.enel.com/publishcommissioning/types/1.0"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.PublishCommissioning_1_1, "PublishCommissioning1.1.xsd", "http://twobeat.enel.com/publishcommissioning/types/1.1"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterCmoResponse1_1, "EnterCMOResponse.xsd", "http://twobeat.enel.com/entercmo/types/1.1"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequestReply2018_03_06, "WorkOrderActivityExecutionRequestReply.xsd", "http://xmlns.enel.com/schema/beat/2018/03/06/WorkOrderActivityExecutionRequestReply.xsd"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.PublishCmo_1_0, "PublishCMO.xsd", "http://twobeat.enel.com/publishcmo/types/1.0"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.PublishCmo_1_1, "PublishCMO1.1.xsd", "http://twobeat.enel.com/publishcmo/types/1.1"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterRROResponse_1_0, "EnterRROResponse.xsd", "http://twobeat.enel.com/enterrro/types/1.0"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.PublishRRO_1_0, "PublishRRO.xsd", "http://twobeat.enel.com/publishrro/types/1.0"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterLVNResponse_1_1, "EnterLVNResponse.xsd", "http://twobeat.enel.com/enterlvn/types/1.1"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterLVNResponse_1_2, "EnterLVNResponse1.2.xsd", "http://twobeat.enel.com/enterlvn/types/1.2"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterViroResponse_1_0, "EnterViroResponse.xsd", "http://twobeat.enel.com/enterviro/types/1.0"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.PublishViro_1_0, "PublishViro.xsd", "http://twobeat.enel.com/publishviro/types/1.0"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.PublishViro_1_1, "PublishViro1.1.xsd", "http://twobeat.enel.com/publishviro/types/1.1"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterVvroResponse_1_0, "EnterVvroResponse.xsd", "http://twobeat.enel.com/entervvro/types/1.0"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterVvroResponse_1_1, "EnterVvroResponse1.1.xsd", "http://twobeat.enel.com/entervvro/types/1.1"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterVvroResponse_1_2, "EnterVvroResponse1.2.xsd", "http://twobeat.enel.com/entervvro/types/1.2"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.PublishVvro_1_0, "PublishVvro.xsd", "http://twobeat.enel.com/publishvvro/types/1.0"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.PublishVvro_1_1, "PublishVvro1.1.xsd", "http://twobeat.enel.com/publishvvro/types/1.1"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.WorkOrderActivityCancellationRequestReply2018_03_06, "WorkOrderActivityCancellationRequestReply.xsd", "http://xmlns.enel.com/schema/beat/2018/03/06/WorkOrderActivityCancellationRequestReply.xsd"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.PublishMeterChangeStatusWordEvent_1_0, "PublishMeterChangeStatusWordEvent.xsd", "http://twobeat.enel.com/publishmeterchangestatusword/types/1.0"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.WriteMeterRegisters_1_0, "WriteMeterRegisters1.0.xsd", "http://twobeat.enel.com/writemeterregisters/types/1.0")
        };

        private static readonly IReadOnlyList<EnelTwoBeatQueueInfo> _sendingQueuesInfo = new List<EnelTwoBeatQueueInfo>
        {
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.Unknown, string.Empty, string.Empty),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterLPRequest_1_0, "EnterLPRequest.xsd", "http://twobeat.enel.com/enterloadprofile/types/1.0"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterMeterRequest_1_0, "EnterMeterRequest.xsd", "http://twobeat.enel.com/entermeter/types/1.0"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterMeterRequest_1_3, "EnterMeterRequest1.3.xsd", "http://twobeat.enel.com/entermeter/types/1.3"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterMeterRequest_1_4, "EnterMeterRequest1.4.xsd", "http://twobeat.enel.com/entermeter/types/1.4"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterCmoRequest1_1, "EnterCMORequest.xsd", "http://twobeat.enel.com/entercmo/types/1.1"),
            
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequest2009_01_01, "WorkOrderActivityExecutionRequest.xsd", "http://xmlns.enel.it/schema/2Beat/Elettrico/2009/01/01/WorkOrderActivityExecutionRequest.xsd"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.WorkOrderActivityCancellationRequest2009_01_01, "WorkOrderActivityCancellationRequest.xsd", "http://xmlns.enel.it/schema/2Beat/Elettrico/2009/01/01/WorkOrderActivityCancellationRequest.xsd"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterRRORequest_1_0, "EnterRRORequest.xsd", "http://twobeat.enel.com/enterrro/types/1.0"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterLVNRequest_1_1, "EnterLVNRequest.xsd", "http://twobeat.enel.com/enterlvn/types/1.1"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterLVNRequest_1_2, "EnterLVNRequest1.2.xsd", "http://twobeat.enel.com/enterlvn/types/1.2"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterViroRequest_1_0, "EnterViroRequest.xsd", "http://twobeat.enel.com/enterviro/types/1.0"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterVvroRequest_1_0, "EnterVvroRequest.xsd", "http://twobeat.enel.com/entervvro/types/1.0"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterVvroRequest_1_1, "EnterVvroRequest1.1.xsd", "http://twobeat.enel.com/entervvro/types/1.1"),
            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.EnterVvroRequest_1_2, "EnterVvroRequest1.2.xsd", "http://twobeat.enel.com/entervvro/types/1.2"),

            new EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind.WriteMeterRegisters_1_0, "WriteMeterRegisters1.0.xsd", "http://twobeat.enel.com/writemeterregisters/types/1.0")
        };

        private readonly Lazy<XElement> _xmlTree;
        private readonly Lazy<EnelTwoBeatQueueInfo> _receivingQueue;
        private readonly Lazy<EnelTwoBeatQueueInfo> _sendingQueue;

        public EnelTwoBeatQueueRecognizer(string xml)
        {
            _xmlTree = new Lazy<XElement>(() =>
            {
                try
                {
                    return XElement.Parse(xml);
                }
                catch
                {
                    return XElement.Parse("<dummy />");
                }
            });

            Func<IReadOnlyList<EnelTwoBeatQueueInfo>, EnelTwoBeatQueueInfo> findWithNamespaceOrDefault = items =>
            {
                EnelTwoBeatQueueInfo info;

                try
                {
                    info = items.FirstOrDefault(x => !x.Namespace.IsNullOrEmpty()
                                                        && _xmlTree.Value.HasElementsWithNamespace(x.Namespace));
                }
                catch
                {
                    info = items.First(x => x.Kind == EnelTwoBeatQueueKind.Unknown);
                }

                return info;
            };

            _receivingQueue = new Lazy<EnelTwoBeatQueueInfo>(() => findWithNamespaceOrDefault(_receivingQueuesInfo));

            _sendingQueue = new Lazy<EnelTwoBeatQueueInfo>(() => findWithNamespaceOrDefault(_sendingQueuesInfo));
        }

        public EnelTwoBeatQueueInfo ReceivingQueue => _receivingQueue.Value;
        public EnelTwoBeatQueueInfo SendingQueue => _sendingQueue.Value;
    }
}