using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Devices.Values.Historical;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Devices
{
    public class DeviceIdentity : TammDeviceValueStore, IDeviceIdentity
    {
        public DeviceIdentity(string id, string companyId, IDeviceModel model, ITrnLogger logger)
            : this(id, companyId, null, 0, 0, null, model, logger)
        {
        }

        public DeviceIdentity(string id, string companyId, string serialNumber, uint imFrameCounter, uint mgFrameCounter, string supplyPointCode, IDeviceModel model, ITrnLogger logger)
            : this(id, companyId, serialNumber, imFrameCounter, mgFrameCounter, supplyPointCode, model, null, null, null, null, null, logger)
        {
        }

        public DeviceIdentity(string id, string companyId, string serialNumber, uint imFrameCounter, uint mgFrameCounter, string supplyPointCode, IDeviceModel model, string deviceID, string manufacturerID, ITrnLogger logger)
            : this(id, companyId, serialNumber, imFrameCounter, mgFrameCounter, supplyPointCode, model, deviceID, manufacturerID, null, null, null, logger)
        {
        }

        public DeviceIdentity(string id, string companyId, string serialNumber, uint imFrameCounter, uint mgFrameCounter, string supplyPointCode,
                                IDeviceModel model, string deviceID, string manufacturerID,
                                string metrologicalFirmwareVersion, string nonMetrologicalFirmwareVersion, string firmwareVersion,
                                ITrnLogger logger)
        {
            Initialize(id, companyId, serialNumber, imFrameCounter, mgFrameCounter, supplyPointCode, model, deviceID, manufacturerID, metrologicalFirmwareVersion, nonMetrologicalFirmwareVersion, firmwareVersion, logger);
        }

        protected virtual void Initialize(string id, string companyId, string serialNumber, uint imFrameCounter, uint mgFrameCounter, string supplyPointCode,
                                            IDeviceModel model, string deviceID, string manufacturerID,
                                            string metrologicalFirmwareVersion, string nonMetrologicalFirmwareVersion, string firmwareVersion,
                                            ITrnLogger logger)
        {
            Id = id;
            CompanyId = companyId;
            Profile = ProfValue.Manutentore;

            SerialNumber = new TMDeviceValue<string>(SerialNumberArgs.PropertyName, false);
            SerialNumber.SetValue(serialNumber, !serialNumber.IsNullOrWhiteSpace() ? null : new TammMissingDeviceValueException());

            AssociatedMeterSerialNumber = new TMDeviceValue<string>(AssociatedMeterSerialNumberArgs.PropertyName, false);
            AssociatedMeterSerialNumber.SetValue(null, new TammMissingDeviceValueException());

            IMFrameCounter = new TMDeviceValue<uint>(nameof(IMFrameCounter), false);
            IMFrameCounter.SetValue(imFrameCounter, imFrameCounter > 0 ? null : new TammMissingDeviceValueException());

            MGFrameCounter = new TMDeviceValue<uint>(nameof(MGFrameCounter), false);
            MGFrameCounter.SetValue(mgFrameCounter, mgFrameCounter > 0 ? null : new TammMissingDeviceValueException());

            SupplyPointCode = new TMDeviceValue<string>(SupplyPointCodeArgs.PropertyName, false);
            SupplyPointCode.SetValue(supplyPointCode, !supplyPointCode.IsNullOrWhiteSpace() ? null : new TammMissingDeviceValueException());

            Model = new DeviceModel();
            Model.Acquire(model);

            Keys = DeviceSecurityKeys.Create(DeviceSecurityKeysSourceKind.NotApplicable);

            HistoricalScheme = new TMDeviceValue<DeviceHistoricalScheme>(nameof(HistoricalScheme), false);

            MetrologicalFirmwareVersion = new TMDeviceValue<string>(nameof(MetrologicalFirmwareVersion), false);
            MetrologicalFirmwareVersion.SetValue(metrologicalFirmwareVersion, !metrologicalFirmwareVersion.IsNullOrWhiteSpace() ? null : new TammMissingDeviceValueException());

            NonMetrologicalFirmwareVersion = new TMDeviceValue<string>(nameof(NonMetrologicalFirmwareVersion), false);
            NonMetrologicalFirmwareVersion.SetValue(nonMetrologicalFirmwareVersion, !nonMetrologicalFirmwareVersion.IsNullOrWhiteSpace() ? null : new TammMissingDeviceValueException());

            FirmwareVersionH = new TMDeviceValue<string>(nameof(FirmwareVersionH));
            FirmwareVersionHAsBytes = new TMDeviceValue<byte[]>(nameof(FirmwareVersionHAsBytes));
            FirmwareVersionL = new TMDeviceValue<string>(nameof(FirmwareVersionL));
            FirmwareVersionLAsBytes = new TMDeviceValue<byte[]>(nameof(FirmwareVersionLAsBytes));

            FirmwareVersion = new TMDeviceValue<string>(nameof(FirmwareVersion), false);
            FirmwareVersion.SetValue(firmwareVersion, !firmwareVersion.IsNullOrWhiteSpace() ? null : new TammMissingDeviceValueException());

            DeviceId = new TMDeviceValue<string>(nameof(DeviceId), false);
            DeviceId.SetValue(deviceID, !deviceID.IsNullOrWhiteSpace() ? null : new TammMissingDeviceValueException());

            ManufacturerID = new TMDeviceValue<string>(nameof(ManufacturerID), false);
            ManufacturerID.SetValue(manufacturerID, !manufacturerID.IsNullOrWhiteSpace() ? null : new TammMissingDeviceValueException());

            CanChangeDeviceModel = true;

            CommSessionData = new DeviceCommSessionData(this);

            Logger = logger;
        }

        public virtual IDeviceIdentity Clear()
        {
            Id = null;
            CompanyId = null;
            Profile = ProfValue.Manutentore;
            SerialNumber.Invalidate();
            AssociatedMeterSerialNumber.Invalidate();
            IMFrameCounter.Invalidate();
            MGFrameCounter.Invalidate();
            SupplyPointCode.Invalidate();
            Keys.Clear();
            Model.Clear();

            HistoricalScheme.Invalidate();

            MetrologicalFirmwareVersion.Invalidate();
            NonMetrologicalFirmwareVersion.Invalidate();
            FirmwareVersionH.Invalidate();
            FirmwareVersionHAsBytes.Invalidate();
            FirmwareVersionL.Invalidate();
            FirmwareVersionLAsBytes.Invalidate();
            FirmwareVersion.Invalidate();

            DeviceId.Invalidate();
            ManufacturerID.Invalidate();
            CanChangeDeviceModel = true;

            CommSessionData.Clear();

            return this;
        }

        public virtual IDeviceIdentity Acquire(IDeviceIdentity other)
        {
            if (other is not null && other != this)
            {
                Id = other.Id;
                CompanyId = other.CompanyId;
                Profile = other.Profile;
                SerialNumber.SetValue(other.SerialNumber.Value, other.SerialNumber.ValueException, other.SerialNumber.IsExpected);
                AssociatedMeterSerialNumber.SetValue(other.AssociatedMeterSerialNumber.Value, other.AssociatedMeterSerialNumber.ValueException, other.AssociatedMeterSerialNumber.IsExpected);
                IMFrameCounter.SetValue(other.IMFrameCounter.Value, other.IMFrameCounter.ValueException, other.IMFrameCounter.IsExpected);
                MGFrameCounter.SetValue(other.MGFrameCounter.Value, other.MGFrameCounter.ValueException, other.MGFrameCounter.IsExpected);
                SupplyPointCode.SetValue(other.SupplyPointCode.Value, other.SupplyPointCode.ValueException, other.SupplyPointCode.IsExpected);
                Model.Acquire(other.Model);
                Keys.Acquire(other.Keys);

                HistoricalScheme.Acquire(other.HistoricalScheme);

                MetrologicalFirmwareVersion.SetValue(other.MetrologicalFirmwareVersion.Value, other.MetrologicalFirmwareVersion.ValueException);
                NonMetrologicalFirmwareVersion.SetValue(other.NonMetrologicalFirmwareVersion.Value, other.NonMetrologicalFirmwareVersion.ValueException);
                FirmwareVersionH.SetValue(other.FirmwareVersionH.Value, other.FirmwareVersionH.ValueException);
                FirmwareVersionHAsBytes.SetValue(other.FirmwareVersionHAsBytes.Value, other.FirmwareVersionHAsBytes.ValueException);
                FirmwareVersionL.SetValue(other.FirmwareVersionL.Value, other.FirmwareVersionL.ValueException);
                FirmwareVersionLAsBytes.SetValue(other.FirmwareVersionLAsBytes.Value, other.FirmwareVersionLAsBytes.ValueException);
                FirmwareVersion.SetValue(other.FirmwareVersion.Value, other.FirmwareVersion.ValueException);

                DeviceId.SetValue(other.DeviceId.Value, other.DeviceId.ValueException);
                ManufacturerID.SetValue(other.ManufacturerID.Value, other.ManufacturerID.ValueException);

                CanChangeDeviceModel = other.CanChangeDeviceModel;

                CommSessionData.Acquire(other.CommSessionData);

                Logger = other.Logger;
            }

            return this;
        }

        public virtual string CompanyId { get; set; }

        public virtual ProfValue Profile { get; protected set; }

        public IDeviceSecurityKeys Keys { get; protected set; }
        public bool MustUseKeys { get; private set; }

        public static ValueInfoPropertyChangedEventArgs SerialNumberArgs = ValueInfoPropertyChangedEventArgs.Create<DeviceIdentity>(x => x.SerialNumber);
        public IDeviceValue<string> SerialNumber { get; protected set; }

        public static ValueInfoPropertyChangedEventArgs AssociatedMeterSerialNumberArgs = ValueInfoPropertyChangedEventArgs.Create<DeviceIdentity>(x => x.AssociatedMeterSerialNumber);
        public IDeviceValue<string> AssociatedMeterSerialNumber { get; protected set; }

        public IDeviceValue<uint> IMFrameCounter { get; protected set; }
        public IDeviceValue<uint> MGFrameCounter { get; protected set; }

        public static ValueInfoPropertyChangedEventArgs SupplyPointCodeArgs = ValueInfoPropertyChangedEventArgs.Create<DeviceIdentity>(x => x.SupplyPointCode);
        [SupplyPointCodeMaxLength(14, 20)]
        public IDeviceValue<string> SupplyPointCode { get; protected set; }

        public IDeviceValue<DeviceHistoricalScheme> HistoricalScheme { get; set; }

        public IDeviceValue<string> MetrologicalFirmwareVersion { get; protected set; }
        public IDeviceValue<string> NonMetrologicalFirmwareVersion { get; protected set; }

        public IDeviceValue<string> FirmwareVersionH { get; protected set; }
        public IDeviceValue<byte[]> FirmwareVersionHAsBytes { get; protected set; }
        public IDeviceValue<string> FirmwareVersionL { get; protected set; }
        public IDeviceValue<byte[]> FirmwareVersionLAsBytes { get; protected set; }

        public IDeviceValue<string> FirmwareVersion { get; protected set; }

        public IDeviceValue<string> DeviceId { get; protected set; }
        public IDeviceValue<string> ManufacturerID { get; protected set; }

        public IDeviceModel Model { get; protected set; }

        public IDeviceModel Calibro { get; protected set; }

        public bool CanChangeDeviceModel { get; set; }

        public DeviceCommSessionData CommSessionData { get; protected set; }

        public virtual bool IsWellFormed
        {
            get
            {
                bool isWellFormed = Model is not null
                                        && Model.IsDefined
                                        && (!Model.Supports(TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION)
                                            || (Keys?.HasKeyT ?? false)
                                            || (Keys?.HasKeyC ?? false)
                                            || (Keys?.HasUser0Password ?? false)
                                            )
                                        && !SerialNumber.Value.IsNullOrWhiteSpace() && SerialNumber.IsValid;

                return isWellFormed;
            }
        }

        public ITrnLogger Logger { get; protected set; }

        public string Id { get; private set; }

        public override string ToString()
        {
            return $"Id:{Id}, SN:{SerialNumber.Value}, SupplyPointCode:{SupplyPointCode.Value}, Model:{Model}, Keys:{Keys}";
        }
    }
}
