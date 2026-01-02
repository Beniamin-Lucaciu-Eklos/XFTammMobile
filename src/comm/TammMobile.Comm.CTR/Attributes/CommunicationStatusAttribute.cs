using SACObjects.Communications.Protocols;
using System;
using System.Globalization;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class CommunicationStatusAttribute : CtrDeviceField<CallResult>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST };
        public CommunicationStatusAttribute(ITMDevice device)
            : base(CtrObj.StatoComunicazione, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CommunicationStatusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            SetValue(new CallResult
            {
                InCorso = value.InternalInfo.statoComunicazione.running,
                Esito = Convert.ToInt32(value.InternalInfo.statoComunicazione.esitoComunicazione, CultureInfo.InvariantCulture)
            });
        }

        public GsmStatus Status
        {
            get
            {
                GsmStatus status = GsmStatus.Undefined;

                if (Value != null)
                {
                    if (Value.InCorso)
                        status = GsmStatus.CallInProgress;
                    else
                    {
                        status = ConvertToGsmStatus();
                    }
                }

                return status;
            }
        }

        private GsmStatus ConvertToGsmStatus()
        {
            switch (Value.Esito)
            {
                case 0:
                    return GsmStatus.CallSuccessful;
                case 1:
                    return GsmStatus.ErrorOfAccessCommunicationModule;
                case 2:
                    return GsmStatus.ErrorCommunicationModuleConfiguration;
                case 3:
                    return GsmStatus.LowSignal;
                case 4:
                    return GsmStatus.EocFromClient;
                case 5:
                    return GsmStatus.NoNetworkConnection;
                case 6:
                    return GsmStatus.NoConnectionWithClient;
                case 7:
                    return GsmStatus.TimeoutNoEocFromClient;
                default:
                    return GsmStatus.Undefined;
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            try
            {
                GsmStatus status = Status;
                valuesForReading.GsmStatus.SetValue(status, this.ValueException);
            }
            catch (TammDeviceValueException ex)
            {
                InvalidateReading(ex, valuesForReading);
                throw ex;
            }
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.GsmStatus.Invalidate(exInvalidate);
        }

        //protected override string BuildDescriptiveValue(IDeviceValues values)
        //{
        //    string descriptiveValue = values.GsmStatus;
        //    return descriptiveValue;
        //}

        public override CallResult Value { get; protected set; }
    }
}