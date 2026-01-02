using QueryMeterKey.Model;
using System.ServiceModel;

namespace QueryMeterKey
{
    [ServiceContract(Namespace = "http://twobeat.enel.com/querymeterkey/types/1.0")]
    public interface IQueryMeterKeyPortTypeService
    {
        [OperationContract(Action = "urn:queryMeterKey", ReplyAction = "*")]
        [XmlSerializerFormat]
        queryMeterKeyResponse1 queryMeterKey(queryMeterKeyRequest1 request);
    }
}
