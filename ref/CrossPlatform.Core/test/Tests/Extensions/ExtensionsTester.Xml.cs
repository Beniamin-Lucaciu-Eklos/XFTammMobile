using Terranova.CrossPlatform.Core.Abstractions;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests
{
    public partial class ExtensionsTester
    {
        [Theory]
        [ClassData(typeof(XmlExtensionsTesterData))]
        public void TestXmlGetElementsByNamespace(XmlExtensionsTesterDataItem sampleDataItem)
        {
            Assert.True(sampleDataItem.Xml.HasElementsWithNamespace(sampleDataItem.InterestingNamespace));
        }
    }

    public class XmlExtensionsTesterDataItem
    {
        public string Xml { get; set; }
        public string InterestingNamespace { get; set; }
    }

    public class XmlExtensionsTesterData : TheoryData<XmlExtensionsTesterDataItem>
    {
        public XmlExtensionsTesterData()
        {
            Add(new XmlExtensionsTesterDataItem
            {
                Xml = @"<?xml version=""1.0"" encoding=""utf-8""?><enterCmoResponseListEnterCmoResponse xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" d1p1:replyId=""ba430a2f-ba06-44c2-aba5-e9f44be0d065"" d1p1:itemId=""0"" d1p1:result=""OK"" xmlns:d1p1=""http://twobeat.enel.com/entercmo/types/1.1"" />",
                InterestingNamespace = "http://twobeat.enel.com/entercmo/types/1.1"
            });

            Add(new XmlExtensionsTesterDataItem
            {
                Xml = @"<?xml version=""1.0"" encoding=""utf-8""?><WorkOrderActivityExecutionRequestReply xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema""><RequestId xmlns=""http://xmlns.enel.com/schema/beat/2018/03/06/WorkOrderActivityExecutionRequestReply.xsd"">TheRequestId</RequestId><WorkOrder xmlns=""http://xmlns.enel.com/schema/beat/2018/03/06/WorkOrderActivityExecutionRequestReply.xsd""><ActivityId>TheActivityId</ActivityId><ResultCode>TheResultCode</ResultCode><ResultDescription>TheResultDescription</ResultDescription></WorkOrder><Error xmlns=""http://xmlns.enel.com/schema/beat/2018/03/06/WorkOrderActivityExecutionRequestReply.xsd""><ErrorCode>TheErrorCode</ErrorCode><ErrorDescription>TheErrorDescription</ErrorDescription></Error></WorkOrderActivityExecutionRequestReply>",
                InterestingNamespace = "http://xmlns.enel.com/schema/beat/2018/03/06/WorkOrderActivityExecutionRequestReply.xsd"
            });
        }
    }
}