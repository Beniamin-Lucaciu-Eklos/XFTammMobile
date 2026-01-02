using DBEnum;
using System;
using System.Xml.Serialization;
using Terranova.CrossPlatform.Core.Abstractions;
using TUFramework.TerranovaORM;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Core.Activities
{
    public class DeviceOperation : IDeviceOperation
    {
        private string _description;

        public DeviceOperation()
        {
            IsPending = true;
            IsCritical = true;
        }

        public DeviceOperation(IDeviceSequence parent, DeviceOperationKind operationType)
            : this()
        {
            Initialize(parent, operationType);
        }

        private void Initialize(IDeviceSequence parent, DeviceOperationKind operationType)
        {
            OperationType = operationType;
            AttachParent(parent);
            BuildOperationTypeDescription();
        }

        public void AttachParent(IDeviceSequence parent)
        {
            Parent = parent;
            KID = Parent.Parent.Idt;
            OperationInfo = parent.Parent.Device.Model.OperationMap.GetOperationInfo(OperationType);
        }

        [XmlIgnore()]
        public IDeviceSequence Parent { get; protected set; }

        [XmlIgnore()]
        [Load(true)]
        [IdentityColumn()]
        public long IDT { get; set; }

        [XmlIgnore()]
        [Load(true)]
        public long KID { get; set; }

        [XmlIgnore()]
        [Column("COD")]
        public DeviceOperationKind OperationType { get; set; }

        [XmlIgnore()]
        public DeviceOperationActionKind OperationActionKind
        {
            get
            {
                if (OperationType.ToString().EndsWith("G"))
                    return DeviceOperationActionKind.Read;
                else if (OperationType.ToString().EndsWith("S"))
                    return DeviceOperationActionKind.Write;
                else if (OperationType.ToString().EndsWith("A"))
                    return DeviceOperationActionKind.Action;
                else if (OperationType.ToString().EndsWith("T"))
                    return DeviceOperationActionKind.ImageTransfer;
                else if (OperationType.ToString().EndsWith("P"))
                    return DeviceOperationActionKind.PreProtected;
                else if (OperationType.ToString().EndsWith("R"))
                    return DeviceOperationActionKind.ReadWithAccessParameters;
                else
                    throw new InvalidOperationException();
            }
        }

        [XmlElement("code")]
        public string OperationTypeDBValue { get { return DBEnum<DeviceOperationKind>.GetDBValue(OperationType); } set {; } }

        [XmlIgnore()]
        public TMDeviceOperationInfo OperationInfo { get; private set; }

        [XmlIgnore()]
        public string Description { get { return _description; } }

        public void AssignDescription(string description)
        {
            _description = description;
        }

        private void BuildOperationTypeDescription()
        {
            _description = ClientResources.GetLocalizedDBDescription(OperationType);
        }

        [XmlElement("message")]
        [Column("DES")]
        public string ResultDescription { get; set; }

        [XmlIgnore()]
        public string ResultShortDescription { get; set; }

        [XmlElement("result")]
        public string ResultDBValue { get { return DBEnum<DeviceOperationResult>.GetDBValue(Result); } set {; } }

        [XmlIgnore()]
        [Column("RES")]
        public DeviceOperationResult Result { get; set; }

        [XmlIgnore()]
        public bool IsPending { get; private set; }

        [XmlIgnore()]
        public bool IsExecuted { get; protected set; }

        [XmlIgnore()]
        public bool IsCritical { get; set; }

        [XmlIgnore()]
        public bool IsMandatory { get; set; }

        [XmlIgnore()]
        public bool IsSuccessfulOrUnapplicable { get { return Result == DeviceOperationResult.Successful || Result == DeviceOperationResult.Unapplicable; } }

        [XmlIgnore()]
        public bool Skipped { get; protected set; }

        [XmlIgnore()]
        public bool IsStartCommunicationTest { get; set; }

        [XmlIgnore()]
        public bool IsCommunicationTestResultDetail { get; set; }

        [Load(true)]
        [StringDate(14)]
        [XmlIgnore()]
        public DateTime? DATE { get; set; }

        [XmlElement("date")]
        public string DateDescription { get { return DATE.TryPackDateTimeyyyyMMddHHmmss(); } set {; } }

        public void SetResult(DeviceOperationResult result, bool isExecuted, string resultDescription)
        {
            SetResult(result, isExecuted, resultDescription, resultDescription);
        }

        public void SetResult(DeviceOperationResult result, bool isExecuted, string resultDescription, string resultShortDescription)
        {
            Result = result;
            IsPending = false;
            IsExecuted = isExecuted;
            ResultDescription = resultDescription;
            ResultShortDescription = resultShortDescription;
            DATE = DateTime.Now;
        }

        public void SetResultException(Exception ex)
        {
            if (ex is OperationCanceledException)
                SetResult(DeviceOperationResult.Unsuccessful, false, ClientResources.GetResourceString("OperationCanceled"));
            else
                SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
        }

        public void SetResultAsSkipped()
        {
            Skipped = true;
            SetResult(DeviceOperationResult.Successful, false, TammMobile.Resources.Client.Resources.DeviceOperationSkippedBecauseNotNecessary);
        }

        public void SetResultAsNotApplicable()
        {
            SetResult(DeviceOperationResult.Unapplicable, false, TammMobile.Resources.Client.Resources.DeviceOperationSkippedBecauseNotApplicable);
        }

        public void SetInPending(bool value)
        {
            IsPending = value;
        }

        public IDeviceOperation Acquire(IDeviceOperation other)
        {
            if (other is not null && other != this)
            {
                Parent = other.Parent;
                IDT = other.IDT;
                KID = other.KID;
                OperationType = other.OperationType;
                OperationTypeDBValue = other.OperationTypeDBValue;
                OperationInfo = other.OperationInfo;
                ResultDescription = other.ResultDescription;
                ResultShortDescription = other.ResultShortDescription;
                ResultDBValue = other.ResultDBValue;
                Result = other.Result;
                IsPending = other.IsPending;
                IsExecuted = other.IsExecuted;
                IsCritical = other.IsCritical;
                IsMandatory = other.IsMandatory;
                Skipped = other.Skipped;
                DATE = other.DATE;
                DateDescription = other.DateDescription;
            }

            return this;
        }

        public override string ToString()
        {
            string info = $"{OperationType}, {Description}, Pending:{IsPending}, Executed:{IsExecuted}, Result:{Result}";
            return info;
        }
    }
}
