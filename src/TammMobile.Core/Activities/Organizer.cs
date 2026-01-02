using DBEnum;
using System;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Activities
{
    public class Organizer : /*DeviceIdentity, */ITrnAcquireService<IDeviceIdentity, Organizer>
    {
        public Organizer(string id, ITrnLogger logger)
            //: base(id, null, KnownDeviceModels.Instance.GetUndefinedDeviceModel(), logger)
        {
        }

        //protected override void Initialize(string id, string companyId, string serialNumber, uint imFrameCounter, uint mgFrameCounter, string supplyPointCode, IDeviceModel model, string deviceID, string manufacturerID, string metrologicalFirmwareVersion, string nonMetrologicalFirmwareVersion, string firmwareVersion, ITrnLogger logger)
        //{
        //    //base.Initialize(id, companyId, serialNumber, imFrameCounter, mgFrameCounter, supplyPointCode, model, deviceID, manufacturerID, metrologicalFirmwareVersion, nonMetrologicalFirmwareVersion, firmwareVersion, logger);

        //    Disco = new ValueInfo<string>(null, nameof(Disco));
        //}

        public Organizer Acquire(IDeviceIdentity other)
        {
            return this;
        }

        public enum OriginValues
        {
            [DBValue("M")]
            ManuallyInserted,
            [DBValue("S")]
            SAC,
            [DBValue("I")]
            Imported
        }

        [IdentityColumn()]
        [Load(true)]
        public long IDT { get; set; }

        [Load(true)]
        public string IDN { get; set; }

        //public override string CompanyId
        //{
        //    get { return IDN; }
        //    set { IDN = value; }
        //}

        [Load(true)]
        public ProfValue PROF { get; set; }

        //public override ProfValue Profile
        //{
        //    get { return PROF; }
        //    protected set { PROF = value; }
        //}

        //[Load(true)]
        //[TrnMaxLength(100)]
        //public string CODRIF { get; set; }

        //[Load(true)]
        //[TrnMaxLength(4000)]
        //public string IDTLL { get { return SerialNumber.Value; } set { SerialNumber.SetValue(value); } }

        //[Load(true)]
        //[TrnMaxLength(4000)]
        //public string SNCONT { get { return AssociatedMeterSerialNumber.Value; } set { AssociatedMeterSerialNumber.SetValue(value); } }

        //[Load(true)]
        //[TrnMaxLength(20)]
        //protected string PDR { get { return SupplyPointCode.Value; } set { SupplyPointCode.SetValue(value); } } //TODO: rinominare la colonna del DB - PDR ->MPID

        //[Load(true)]
        //public string MOD { get { return Model.Code; } set { UpdateModel(value); } }

        //private void UpdateModel(string modelNameDBValue)
        //{
        //    IDeviceModel model = KnownDeviceModels.Instance.GetKnownDeviceModel(modelNameDBValue);
        //    Model.Acquire(model);
        //}

        //[Load(true)]
        //public TammMobileDeviceProtocolKind PROT { get { return Model.Protocol; } set { Model.Protocol = value; } }

        //[Load(true)]
        //public string KeyT { get { return Keys.KeyT; } set { Keys.KeyT = value; } }

        //public string KeyC { get { return Keys.KeyC; } set { Keys.KeyC = value; } }

        //[Load(true)]
        //public string User0 { get { return Keys.User0; } set { Keys.User0 = value; } }

        //[Load(true)]
        //public string User0Password { get { return Keys.User0Password; } set { Keys.User0Password = value; } }

        //[Load(true)]
        //public char User0PasswordTypeId { get { return Keys.User0PasswordTypeId; } set { Keys.User0PasswordTypeId = value; } }

        //[Load(true)]
        //public string User1 { get { return Keys.User1; } set { Keys.User1 = value; } }

        //[Load(true)]
        //public string User1Password { get { return Keys.User1Password; } set { Keys.User1Password = value; } }

        [Load(true)]
        [TrnMaxLength(4000)]
        protected string DISCO
        {
            get { return Disco.Value; }
            set { Disco.SetValue(value); }
        }

        public IValueInfo<string> Disco { get; private set; }

        [Load(true)]
        [StringDate(8)]
        public DateTime? RequestDate { get; set; }

        [Load(true)]
        [TrnMaxLength(4000)]
        public string RequestAddress { get; set; }

        [Load(true)]
        public RequestStatusValue? RequestStatus { get; set; }

        [Load(true)]
        [TrnMaxLength(100)]
        public string CODPRA { get; set; }

        [Load(true)]
        public string SENTDATE { get; set; }

        [Load(true)]
        public OriginValues Origin { get; set; }

        [Load(true)]
        [StringDate(12)]
        public DateTime? CompletionDate { get; set; }

        [Load(true)]
        public string KOP { get; set; }

        //public override string ToString()
        //{
        //    return $"{IDN}, {SerialNumber.Value}, {SupplyPointCode.Value}, {Model.Code}, {RequestStatus} ";
        //}
    }
}
