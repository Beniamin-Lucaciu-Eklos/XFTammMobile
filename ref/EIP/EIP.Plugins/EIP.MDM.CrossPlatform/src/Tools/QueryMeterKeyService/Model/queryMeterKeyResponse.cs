using System;
using System.ServiceModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace QueryMeterKey.Model
{
    [MessageContract(IsWrapped = false)]
    public partial class queryMeterKeyResponse1
    {
        [MessageBodyMember(Namespace = "http://twobeat.enel.com/querymeterkey/types/1.0", Order = 0)]
        public queryMeterKeyResponse queryMeterKeyResponse;

        public queryMeterKeyResponse1()
        {
        }

        public queryMeterKeyResponse1(queryMeterKeyResponse queryMeterKeyResponse)
        {
            this.queryMeterKeyResponse = queryMeterKeyResponse;
        }
    }

    [Serializable]
    [XmlType(AnonymousType = true, Namespace = "http://twobeat.enel.com/querymeterkey/types/1.0")]
    public partial class queryMeterKeyResponse
    {

        private string replyIdField;

        private queryMeterKeyResponseResult resultField;

        private string errorCodeField;

        private string errorReasonField;

        private string companyField;

        private string encryptedMeterSerialNumberField;

        private string encryptedMeterSecurityKeyField;

        private string encryptedMeterSecurityKey2Field;

        private string meterSerialNumberField;

        [XmlAttribute(Form = XmlSchemaForm.Qualified)]
        public string replyId
        {
            get
            {
                return this.replyIdField;
            }
            set
            {
                this.replyIdField = value;
            }
        }

        /// <remarks/>
        [XmlAttribute(Form = XmlSchemaForm.Qualified)]
        public queryMeterKeyResponseResult result
        {
            get
            {
                return this.resultField;
            }
            set
            {
                this.resultField = value;
            }
        }

        /// <remarks/>
        [XmlAttribute(Form = XmlSchemaForm.Qualified)]
        public string errorCode
        {
            get
            {
                return this.errorCodeField;
            }
            set
            {
                this.errorCodeField = value;
            }
        }

        /// <remarks/>
        [XmlAttribute(Form = XmlSchemaForm.Qualified)]
        public string errorReason
        {
            get
            {
                return this.errorReasonField;
            }
            set
            {
                this.errorReasonField = value;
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
        public string encryptedMeterSerialNumber
        {
            get
            {
                return this.encryptedMeterSerialNumberField;
            }
            set
            {
                this.encryptedMeterSerialNumberField = value;
            }
        }

        /// <remarks/>
        [XmlAttribute(Form = XmlSchemaForm.Qualified)]
        public string encryptedMeterSecurityKey
        {
            get
            {
                return this.encryptedMeterSecurityKeyField;
            }
            set
            {
                this.encryptedMeterSecurityKeyField = value;
            }
        }

        /// <remarks/>
        [XmlAttribute(Form = XmlSchemaForm.Qualified)]
        public string encryptedMeterSecurityKey2
        {
            get
            {
                return this.encryptedMeterSecurityKey2Field;
            }
            set
            {
                this.encryptedMeterSecurityKey2Field = value;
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

    [Serializable]
    [XmlType(AnonymousType = true, Namespace = "http://twobeat.enel.com/querymeterkey/types/1.0")]
    public enum queryMeterKeyResponseResult
    {

        /// <remarks/>
        OK,

        /// <remarks/>
        FAILED,

        /// <remarks/>
        ERROR,
    }
}
