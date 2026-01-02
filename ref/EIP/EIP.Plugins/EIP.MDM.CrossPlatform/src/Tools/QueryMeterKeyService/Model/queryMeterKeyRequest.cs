using System;
using System.ServiceModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace QueryMeterKey.Model
{
    [Serializable]
    [XmlType(AnonymousType = true, Namespace = "http://twobeat.enel.com/querymeterkey/types/1.0")]
    public partial class queryMeterKeyRequest
    {

        private string requestIdField;

        private string companyField;

        private string meterSerialNumberField;

        [XmlAttribute(Form = XmlSchemaForm.Qualified)]
        public string requestId
        {
            get
            {
                return this.requestIdField;
            }
            set
            {
                this.requestIdField = value;
            }
        }

        /// <remarks/>
        [XmlAttribute(Form = XmlSchemaForm.Qualified)]
        public string company
        {
            get
            {
                return this.companyField;
            }
            set
            {
                this.companyField = value;
            }
        }

        /// <remarks/>
        [XmlAttribute(Form = XmlSchemaForm.Qualified)]
        public string meterSerialNumber
        {
            get
            {
                return this.meterSerialNumberField;
            }
            set
            {
                this.meterSerialNumberField = value;
            }
        }
    }

    [MessageContract(IsWrapped = false)]
    public partial class queryMeterKeyRequest1
    {

        [System.ServiceModel.MessageBodyMemberAttribute(Namespace = "http://twobeat.enel.com/querymeterkey/types/1.0", Order = 0)]
        public queryMeterKeyRequest queryMeterKeyRequest;

        public queryMeterKeyRequest1()
        {
        }

        public queryMeterKeyRequest1(queryMeterKeyRequest queryMeterKeyRequest)
        {
            this.queryMeterKeyRequest = queryMeterKeyRequest;
        }
    }
}