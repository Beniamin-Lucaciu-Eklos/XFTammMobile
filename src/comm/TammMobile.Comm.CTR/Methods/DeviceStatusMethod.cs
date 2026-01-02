using SACObjects.Communications.Protocols;
using System;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Methods
{
    public class DeviceStatusMethod : CtrDeviceField<ushort?>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CHANGE_UNITS_STATUS };

        public DeviceStatus ActualStatus { get; private set; }
        public DeviceStatus NewStatus { get; private set; }
        private CtrConfigurationChange _stato;

        public DeviceStatusMethod(ITMDevice device)
            : base(CtrObj.SetConfigurationStatus, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.ExecuteByPreparing;
            Value = 0;
            ActualStatus = DeviceStatus.InError;
            NewStatus = DeviceStatus.InError;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Status.SetValue(valuesForWriting.Status.Value, valuesForWriting.Status.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Status.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.Status.ValueToString(false);
            return descriptiveValue;
        }

        public override ushort? Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForReading.Status.Value, valuesForWriting.Status.Value);
        }

        private void SetValue(DeviceStatus actualStatus, DeviceStatus newStatus)
        {

            if (actualStatus == DeviceStatus.InError)
                throw new ArgumentException("Actual Value not specified");

            if (newStatus == DeviceStatus.InError)
                throw new ArgumentException("New Value not specified");

            ushort scriptID = 0;

            if (newStatus == DeviceStatus.Normal)
            {
                if (actualStatus == DeviceStatus.NotConfigured)
                {
                    scriptID = 1;
                    _stato = CtrConfigurationChange.ValidaPrimaConfigurazione;
                }
                else if (actualStatus == DeviceStatus.Maintenance)
                {
                    scriptID = 3;
                    _stato = CtrConfigurationChange.DaManutenzioneANormale;
                }
                else
                    throw new ArgumentException(String.Format("Invalid operation: Actual Value: {0} - New Value: {1}", actualStatus, newStatus));

            }
            else if (newStatus == DeviceStatus.Maintenance)
            {
                //if (Device.Model.Kind == DeviceModelKind.FastGenius) //Lo stato manutenzione non è supportato dal FAST GENIUS, lo blocca!
                //    throw new ArgumentException(String.Format("Invalid operation: Actual Value: {0} - New Value: {1}", actualStatus, newStatus));

                if (actualStatus == DeviceStatus.Normal)
                {
                    scriptID = 2;
                    _stato = CtrConfigurationChange.DaNormaleAManutenzione;
                }
                else
                    throw new ArgumentException(String.Format("Invalid operation: Actual Value: {0} - New Value: {1}", actualStatus, newStatus));
            }
            else if (newStatus == DeviceStatus.NotConfigured)
            {
                throw new ArgumentException(String.Format("Invalid operation: Actual Value: {0} - New Value: {1}", actualStatus, newStatus));
            }
            else
            {
                throw new ArgumentException(String.Format("Invalid operation: Actual Value: {0} - New Value: {1}", actualStatus, newStatus));
            }

            ActualStatus = actualStatus;
            NewStatus = newStatus;

            SetValue(scriptID);
        }

        public override object GetTypedValue(ICtrLayer layer)
        {
            return _stato;
        }
    }
}