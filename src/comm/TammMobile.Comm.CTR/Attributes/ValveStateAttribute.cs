using SACObjects.Communications.Protocols;
using SharedDataStore;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using CommResources = TammMobile.Resources.Comm.ResourcesHelper;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class ValveStateAttribute : CtrDeviceField<ValveStatusGroup>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_STATE };

        public ValveStateAttribute(ITMDevice device)
            : base(CtrObj.StatoValvola, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveStateAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            var parsedValue = value.CurrentDeviceConfiguration.ValveStatus;
            SetValue(parsedValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            bool valveClosedDueToCommunicationAbsenceForFewDays = false;
            bool valveClosedDueToFewTamperingAttempts = false;
            bool valveClosedDueToBatteryLevelBelowDefinedValue = false;
            bool valveClosedDueToUnauthorizedBatteryChange = false;
            bool valveClosedDueToBatteryChangeTimeExceededMaximumLimit = false;
            bool valveClosedDueToMeasuringSystemFault = false;
            bool valveClosedDueToRemoteOrLocalCommand = false;
            bool valveClosedDueToExhaustedPasswordAttempts = false;
            bool valveClosedDueToExhaustedOpenAttempsDuringLeak = false;

            if ((Value.valveStatusValue >= 0) && (Value.valveStatusValue <= 19))
            {
                //Valvola aperta: utenza connessa
                valuesForReading.ValveState.SetValue(true, ValueException);
            }
            else if ((Value.valveStatusValue >= 20) && (Value.valveStatusValue <= 39))
            {
                //Valvola chiusa: utenza disconnessa
                valuesForReading.ValveState.SetValue(false, ValueException);
            }
            else if ((Value.valveStatusValue >= 40) && (Value.valveStatusValue <= 59))
            {
                //Valvola chiusa ed abilitata alla riapertura: utenza disconnessa
                valuesForReading.ValveState.SetValue(false, ValueException);
            }
            else if ((Value.valveStatusValue >= 80) && (Value.valveStatusValue <= 89))
            {
                //Valvola di intercettazione chiusa e abilitata all’apertura mediante password
                valuesForReading.ValveState.SetValue(false, ValueException);
            }
            else if ((Value.valveStatusValue >= 90) && (Value.valveStatusValue <= 95))
            {
                //Valvola di intercettazione chiusa, e si specifica la ragione della chiusura
                valuesForReading.ValveState.SetValue(false, ValueException);
                switch (Value.valveStatusValue)
                {
                    case 90:
                        valveClosedDueToExhaustedPasswordAttempts = true;
                        break;
                    case 91:
                        valveClosedDueToFewTamperingAttempts = true;
                        break;
                    case 92:
                        valveClosedDueToBatteryLevelBelowDefinedValue = true;
                        break;
                    case 93:
                        valveClosedDueToCommunicationAbsenceForFewDays = true;
                        break;
                    case 95:
                        valveClosedDueToExhaustedOpenAttempsDuringLeak = true;
                        break;
                }
            }
            else
                valuesForReading.ValveState.Invalidate(new TammCriticalDeviceValueException($"Unknown Valve Output State {Value.valveStatusValue}"));

            valuesForReading.ValveControlState.SetValue(GetControlState(), ValueException);

            valuesForReading.ValveClosedDueToCommunicationAbsenceForFewDays.SetValue(valveClosedDueToCommunicationAbsenceForFewDays, ValueException);
            valuesForReading.ValveClosedDueToFewTamperingAttempts.SetValue(valveClosedDueToFewTamperingAttempts, ValueException);
            valuesForReading.ValveClosedDueToBatteryLevelBelowDefinedValue.SetValue(valveClosedDueToBatteryLevelBelowDefinedValue, ValueException);
            valuesForReading.ValveClosedDueToUnauthorizedBatteryChange.SetValue(valveClosedDueToUnauthorizedBatteryChange, ValueException);
            valuesForReading.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.SetValue(valveClosedDueToBatteryChangeTimeExceededMaximumLimit, ValueException);
            valuesForReading.ValveClosedDueToMeasuringSystemFault.SetValue(valveClosedDueToMeasuringSystemFault, ValueException);
            valuesForReading.ValveClosedDueToRemoteOrLocalCommand.SetValue(valveClosedDueToRemoteOrLocalCommand, ValueException);
            valuesForReading.ValveClosedDueToExhaustedPasswordAttempts.SetValue(valveClosedDueToExhaustedPasswordAttempts, ValueException);
            valuesForReading.ValveClosedDueToExhaustedOpenAttempsDuringLeak.SetValue(valveClosedDueToExhaustedOpenAttempsDuringLeak, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveState.Invalidate(exInvalidate);
            valuesForReading.ValveControlState.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToCommunicationAbsenceForFewDays.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToFewTamperingAttempts.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToBatteryLevelBelowDefinedValue.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToUnauthorizedBatteryChange.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToMeasuringSystemFault.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToRemoteOrLocalCommand.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToExhaustedPasswordAttempts.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToExhaustedOpenAttempsDuringLeak.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return CommResources.GetValveOutputStateDescription(values.ValveState.Value);
        }

        private ValveControlStateValue GetControlState()
        {
            if (Value.controlState == ControlState.Disconnected)
                return ValveControlStateValue.Disconnected;
            else if (Value.controlState == ControlState.Connected)
                return ValveControlStateValue.Connected;
            else if (Value.controlState == ControlState.ReadyForReconnection)
                return ValveControlStateValue.ReadyForReconnection;
            else
                return ValveControlStateValue.Disconnected;
        }

        public override ValveStatusGroup Value { get; protected set; }
    }
}